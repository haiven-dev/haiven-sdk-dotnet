// What to do about an error, and where a game's URLs come from.
//
// Every error this SDK hands a caller carries its code and a guidance record:
// a stable id, the next step, a docs URL and the kind of action that resolves
// it. Guidance is looked up by surface and code, never by message, from the
// table compiled into this build (Guidance.g.cs), because a shipped game cannot
// fetch one. A code minted after this build keeps its value and gets the
// unknown-code guidance, so there is always something to show.
//
// The same table holds the environment presets: a game names its environment
// and integration, and HaivenConfig derives the REST, realtime, sign-in and
// exchange URLs. An explicit api base URL still overrides them for mirrors and
// proxies.

#nullable enable
using System;
using Haiven.Sdk.Json;
using Haiven.Wire;

namespace Haiven.Sdk
{
    /// <summary>The surfaces an error code is observed on, as <see cref="ErrorGuidance.For(string, string, string?)"/> takes them.</summary>
    public static class ErrorGuidanceSurface
    {
        /// <summary>A REST error body's <c>code</c>.</summary>
        public const string Rest = "rest";
        /// <summary>A REST status that came without an error body, such as a proxy's 503.</summary>
        public const string HttpStatus = "http-status";
        /// <summary>A realtime frame's <c>error</c>.</summary>
        public const string Ws = "ws";
        /// <summary>A realtime close, as <c>&lt;close code&gt;:&lt;reason&gt;</c>.</summary>
        public const string WsClose = "ws-close";
        /// <summary>A code the SDK raised itself (<see cref="SdkErrorCode"/>).</summary>
        public const string Sdk = "sdk";
    }

    /// <summary>The kinds of action that resolve an error, as <see cref="ErrorGuidance.Action"/> carries them.</summary>
    public static class ErrorGuidanceAction
    {
        /// <summary>Change the game's configuration or the integration in Studio.</summary>
        public const string FixConfig = "fix-config";
        /// <summary>The player signs in again.</summary>
        public const string SignInAgain = "sign-in-again";
        /// <summary>Retry, with backoff.</summary>
        public const string Retry = "retry";
        /// <summary>Report it to Haiven.</summary>
        public const string Report = "report";
        /// <summary>Wait for something outside the game, such as a review.</summary>
        public const string Wait = "wait";
    }

    /// <summary>
    /// What to do about one error. <see cref="Id"/> is stable and safe to branch
    /// on; <see cref="NextStep"/> is prose for a developer and free to change.
    /// </summary>
    public sealed class ErrorGuidance
    {
        private ErrorGuidance(string id, string nextStep, string docsPath, string action, string? environment)
        {
            Id = id;
            NextStep = nextStep;
            DocsUrl = DocsOrigin(environment) + docsPath;
            Action = action;
            this.docsPath = docsPath;
        }

        // The record's docs path, so the same guidance can link to another environment's docs.
        private readonly string docsPath;

        /// <summary>The stable guidance id, such as <c>credential.refused</c>.</summary>
        public string Id { get; }

        /// <summary>What to do next, for a developer. Never branch on it.</summary>
        public string NextStep { get; }

        /// <summary>An absolute https URL in the docs of the configured environment.</summary>
        public string DocsUrl { get; }

        /// <summary>One of the <see cref="ErrorGuidanceAction"/> values.</summary>
        public string Action { get; }

        /// <summary>
        /// The guidance for <paramref name="code"/> observed on <paramref name="surface"/>:
        /// the mapping for its <paramref name="reason"/>, then the one for the code,
        /// then <c>unknown-code</c>. Never throws, and the docs URL uses the default
        /// environment's docs.
        /// </summary>
        public static ErrorGuidance For(string surface, string code, string? reason = null) =>
            For(surface, code, reason, null);

        /// <summary>
        /// The guidance for a code, with the docs URL in <paramref name="environment"/>'s
        /// docs. An unknown or unavailable environment uses the default one.
        /// </summary>
        public static ErrorGuidance For(string surface, string code, string? reason, string? environment)
        {
            var id = GuidanceTable.LookupId(surface ?? "", code ?? "", reason);
            if (!GuidanceTable.Records.TryGetValue(id, out var record))
            {
                record = GuidanceTable.Records[GuidanceTable.Fallback];
            }
            return new ErrorGuidance(record.Id, record.NextStep, record.Docs, record.Action, environment);
        }

        /// <summary>
        /// This guidance with its docs URL in <paramref name="environment"/>'s docs,
        /// for an error raised before the configured environment was known (by a
        /// transport, say). An unknown or unavailable environment uses the default one.
        /// </summary>
        internal ErrorGuidance InEnvironment(string? environment) =>
            new ErrorGuidance(Id, NextStep, docsPath, Action, environment);

        /// <summary>The one-line log form: <c>haiven[&lt;code&gt;]: &lt;message&gt; | next: &lt;next step&gt; | &lt;docs URL&gt;</c>.</summary>
        public static string Describe(string code, string message, ErrorGuidance guidance)
        {
            if (guidance is null) throw new ArgumentNullException(nameof(guidance));
            return "haiven[" + code + "]: " + message + " | next: " + guidance.NextStep + " | " + guidance.DocsUrl;
        }

        /// <summary>
        /// The one-line log form of a Haiven error that carries guidance
        /// (<see cref="HaivenRestException"/>, <see cref="HaivenWsRequestException"/>,
        /// <see cref="HandoffException"/> or <see cref="HaivenSdkException"/>);
        /// false for any other exception.
        /// </summary>
        public static bool TryDescribe(Exception error, out string line)
        {
            switch (error)
            {
                case HaivenSdkException sdk:
                    // Its message is already the log line.
                    line = sdk.Message;
                    return true;
                case HaivenRestException rest:
                    line = Describe(rest.Code ?? rest.StatusCode.ToString(System.Globalization.CultureInfo.InvariantCulture), rest.Message, rest.Guidance);
                    return true;
                case HandoffException handoff:
                    line = Describe(handoff.LogCode, handoff.Message, handoff.Guidance);
                    return true;
                case HaivenWsRequestException ws:
                    line = Describe(ws.Code ?? "", ws.Message, ws.Guidance);
                    return true;
                default:
                    line = "";
                    return false;
            }
        }

        /// <summary><c>next: &lt;next step&gt; | &lt;docs URL&gt;</c>.</summary>
        public override string ToString() => "next: " + NextStep + " | " + DocsUrl;

        internal static string DocsOrigin(string? environment)
        {
            var configured = Preset(environment);
            if (configured != null && configured.Available && configured.DocsOrigin.Length > 0) return configured.DocsOrigin;
            return Preset(GuidanceTable.DefaultEnvironment)?.DocsOrigin ?? "";
        }

        internal static EnvironmentPresetData? Preset(string? environment)
        {
            foreach (var candidate in GuidanceTable.Environments)
            {
                if (candidate.Id == environment) return candidate;
            }
            return null;
        }
    }

    /// <summary>
    /// An error the SDK raised itself, with its <see cref="SdkErrorCode"/>: a
    /// configuration refused at construction, or an SDK call made in the wrong
    /// place. Branch on <see cref="Code"/>. The message is the one-line log form,
    /// <c>haiven[&lt;code&gt;]: &lt;message&gt; | next: &lt;next step&gt; | &lt;docs URL&gt;</c>,
    /// so an engine console that prints only the message still shows the next step.
    /// </summary>
    public sealed class HaivenSdkException : InvalidOperationException
    {
        /// <summary>Raises <paramref name="code"/> with guidance in the default environment's docs.</summary>
        public HaivenSdkException(SdkErrorCode code, string message)
            : this(code, message, (string?)null)
        {
        }

        /// <summary>Raises <paramref name="code"/> with guidance in <paramref name="environment"/>'s docs.</summary>
        public HaivenSdkException(SdkErrorCode code, string message, string? environment)
            : this(ErrorGuidance.For(ErrorGuidanceSurface.Sdk, code.Value ?? "", null, environment), code, message)
        {
        }

        private HaivenSdkException(ErrorGuidance guidance, SdkErrorCode code, string message)
            : base(ErrorGuidance.Describe(code.Value ?? "", message, guidance))
        {
            Code = code;
            Guidance = guidance;
        }

        /// <summary>The SDK code. Branch on this, never on the message.</summary>
        public SdkErrorCode Code { get; }

        /// <summary>What to do about it.</summary>
        public ErrorGuidance Guidance { get; }
    }

    /// <summary>
    /// A game's configuration, in the canonical keys Studio's config download
    /// carries, validated at construction with no network call. A bad value
    /// throws <see cref="HaivenSdkException"/> with an SDK code. The environment
    /// preset derives every URL; <c>apiBaseUrl</c> overrides them for a mirror.
    /// </summary>
    public sealed class HaivenConfig
    {
        private const string ApiVersion = "/v0";

        /// <summary>The environment a configuration without one uses.</summary>
        public const string DefaultEnvironment = GuidanceTable.DefaultEnvironment;

        /// <summary>Constructs a configuration with the legacy integration id argument.</summary>
        public HaivenConfig(string? integrationId, string? environment, string? redirectUri, string? appId, string? apiBaseUrl)
            : this(integrationId, environment, redirectUri, appId, apiBaseUrl, null)
        {
        }

        /// <param name="integrationId">Alias of <paramref name="environmentId"/>. The same value. Not removed.</param>
        /// <param name="environment">Copied from the config you download in Studio at https://haiven.gg. It selects the default REST, realtime, sign-in, and exchange URLs. Do not change it.</param>
        /// <param name="redirectUri">The sign-in redirect registered on the integration, when this game signs in.</param>
        /// <param name="appId">The app id from Studio, for calls that name the app.</param>
        /// <param name="apiBaseUrl">An absolute https REST root ending in <c>/v0</c>, overriding the URLs from the Studio config.</param>
        /// <param name="environmentId">The public environment id from Studio. <paramref name="integrationId"/> is the same value. Set either. When both are set they must match.</param>
        /// <exception cref="HaivenSdkException">The configuration is refused; see its <c>Code</c>.</exception>
        /// <exception cref="ArgumentException"><paramref name="redirectUri"/> is not an absolute URI.</exception>
        public HaivenConfig(
            string? integrationId = null,
            string? environment = null,
            string? redirectUri = null,
            string? appId = null,
            string? apiBaseUrl = null,
            string? environmentId = null)
        {
            var name = environment ?? DefaultEnvironment;
            var selected = ErrorGuidance.Preset(name);
            if (selected is null)
            {
                throw new HaivenSdkException(
                    SdkErrorCode.ConfigEnvironmentUnknown,
                    "The config value \"" + name + "\" is not one this SDK accepts. Download the config again from Studio at https://haiven.gg and do not change it.");
            }
            if (!selected.Available)
            {
                throw new HaivenSdkException(
                    SdkErrorCode.EnvironmentNotAvailable,
                    "This Haiven site is not available to games yet. Use the config from Studio at https://haiven.gg.");
            }
            if (integrationId != null && environmentId != null && integrationId != environmentId)
            {
                throw new HaivenSdkException(SdkErrorCode.ConfigMissingIntegrationId, "environmentId and integrationId must match.", name);
            }
            var id = environmentId ?? integrationId;
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new HaivenSdkException(SdkErrorCode.ConfigMissingIntegrationId, "environmentId or integrationId is required.", name);
            }

            Uri? redirect = null;
            if (redirectUri != null)
            {
                if (!Uri.TryCreate(redirectUri, UriKind.Absolute, out redirect))
                {
                    throw new ArgumentException("redirectUri must be an absolute URI.", nameof(redirectUri));
                }
                // The handoff validates the rest of the redirect's shape when it starts.
                if (redirect.Scheme == Uri.UriSchemeHttp && string.Equals(redirect.Host, "localhost", StringComparison.OrdinalIgnoreCase))
                {
                    throw new HaivenSdkException(
                        SdkErrorCode.RedirectUriLocalhost,
                        "redirectUri must use the literal loopback address 127.0.0.1, not localhost.",
                        name);
                }
            }

            Environment = name;
            EnvironmentId = id!;
            RedirectUri = redirect;
            AppId = appId;
            if (apiBaseUrl is null)
            {
                RestUri = new Uri(selected.Rest);
                RealtimeUri = new Uri(selected.Realtime);
                SignInUri = new Uri(selected.SignIn);
                ExchangeUri = new Uri(selected.Exchange);
                return;
            }

            // Derived from the override the way the presets derive them from an origin.
            if (!Uri.TryCreate(apiBaseUrl, UriKind.Absolute, out var parsed))
            {
                throw new HaivenSdkException(SdkErrorCode.ConfigInvalidBaseUrl, "apiBaseUrl must be an absolute URL.", name);
            }
            var rest = apiBaseUrl.TrimEnd('/');
            if (parsed.Scheme != Uri.UriSchemeHttps
                || parsed.Query.Length > 0
                || parsed.Fragment.Length > 0
                || !rest.EndsWith(ApiVersion, StringComparison.Ordinal))
            {
                throw new HaivenSdkException(
                    SdkErrorCode.ConfigInvalidBaseUrl,
                    "apiBaseUrl must be an https URL ending in /v0, with no query or fragment.",
                    name);
            }
            var origin = rest.Substring(0, rest.Length - ApiVersion.Length);
            RestUri = new Uri(rest);
            RealtimeUri = new Uri("wss://" + origin.Substring("https://".Length) + ApiVersion + "/ws");
            SignInUri = new Uri(origin + "/connect/game");
            ExchangeUri = new Uri(rest + "/auth/handoff/exchange");
        }

        /// <summary>The value from the Studio config. Its docs origin prefixes guidance URLs.</summary>
        public string Environment { get; }

        /// <summary>The public environment id. <see cref="IntegrationId"/> is the same value.</summary>
        public string EnvironmentId { get; }

        /// <summary>Alias of <see cref="EnvironmentId"/>. The same value. Not removed.</summary>
        public string IntegrationId => EnvironmentId;

        /// <summary>The sign-in redirect, or null when none was configured.</summary>
        public Uri? RedirectUri { get; }

        /// <summary>The config's <c>app_id</c>, or null: the app UUID that Studio routes take.</summary>
        public string? AppId { get; }

        /// <summary>The REST root, including <c>/v0</c>.</summary>
        public Uri RestUri { get; }

        /// <summary>The realtime socket URL.</summary>
        public Uri RealtimeUri { get; }

        /// <summary>The first-party sign-in page the handoff opens.</summary>
        public Uri SignInUri { get; }

        /// <summary>The handoff code-exchange URL.</summary>
        public Uri ExchangeUri { get; }

        /// <summary>
        /// Handoff options for this configuration's sign-in and exchange URLs,
        /// integration and redirect, with handoff errors' docs in its environment.
        /// </summary>
        /// <exception cref="InvalidOperationException">No redirect was configured.</exception>
        public HandoffOptions CreateHandoffOptions()
        {
            if (RedirectUri is null)
            {
                throw new InvalidOperationException("Configure a redirectUri before creating handoff options.");
            }
            return new HandoffOptions(SignInUri, ExchangeUri, IntegrationId, RedirectUri) { Environment = Environment };
        }

        /// <summary>The file a .NET game's configuration is read from by default: <c>haiven.json</c>.</summary>
        public const string DefaultConfigFile = "haiven.json";

        /// <summary>
        /// Reads and validates a configuration file in the form Studio's config
        /// download takes: a JSON object with <c>environment</c>, <c>integration_id</c>,
        /// <c>redirect_uri</c>, <c>app_id</c> and <c>api_base_url</c>. <c>environment_id</c>
        /// is the same value as <c>integration_id</c>. Either key supplies it. Both, when
        /// set, must match. <c>integration_id</c> is not removed.
        /// </summary>
        /// <exception cref="System.IO.FileNotFoundException">The file does not exist.</exception>
        /// <exception cref="HaivenJsonException">The file is not a JSON object of strings.</exception>
        /// <exception cref="HaivenSdkException">The configuration is refused; see its <c>Code</c>.</exception>
        public static HaivenConfig Load(string path = DefaultConfigFile)
        {
            if (path is null) throw new ArgumentNullException(nameof(path));
            return FromJson(System.IO.File.ReadAllText(path));
        }

        /// <summary>Validates a configuration from the JSON text of a config file (see <see cref="Load"/>).</summary>
        /// <exception cref="HaivenJsonException">The text is not a JSON object of strings.</exception>
        /// <exception cref="HaivenSdkException">The configuration is refused; see its <c>Code</c>.</exception>
        public static HaivenConfig FromJson(string json)
        {
            if (json is null) throw new ArgumentNullException(nameof(json));
            var root = HaivenJson.Parse(json);
            HaivenJsonRead.ExpectObject(root, "config");
            string? Key(string name) =>
                root.TryGetProperty(name, out var value) ? HaivenJsonRead.NullableString(value, "config." + name) : null;
            var integrationId = Key("integration_id");
            var environmentId = Key("environment_id");
            if (integrationId != null && environmentId != null && integrationId != environmentId)
            {
                throw new HaivenJsonException("config.environment_id and config.integration_id must match.");
            }
            return new HaivenConfig(
                integrationId ?? environmentId,
                Key("environment"),
                Key("redirect_uri"),
                Key("app_id"),
                Key("api_base_url"));
        }

    }
}
