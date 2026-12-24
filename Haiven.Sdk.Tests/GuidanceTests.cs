// The C# error-guidance surface beyond what the client corpus drives: the
// public lookup, the exceptions that carry guidance, the config file, and the
// Unity socket's own SDK codes.

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Haiven.Sdk;
using Haiven.Sdk.Json;
using Haiven.Wire;

static class GuidanceTests
{
    public static void Run(Action<string, bool> check)
    {
        // Lookup order: (surface, code, reason), then (surface, code), then unknown-code.
        var reasoned = ErrorGuidance.For(ErrorGuidanceSurface.Rest, "invalid_handoff_request", "redirect_not_allowed");
        check("a refusal's reason selects its own guidance", reasoned.Id == "sign-in.redirect-not-registered");
        var bare = ErrorGuidance.For(ErrorGuidanceSurface.Rest, "invalid_handoff_request", "a_reason_minted_later");
        check("an unknown reason falls back to the code's guidance", bare.Id == "sign-in.handoff-request-invalid");
        var unknown = ErrorGuidance.For(ErrorGuidanceSurface.Ws, "minted_after_this_build");
        check("an unknown code gets unknown-code guidance", unknown.Id == "unknown-code" && unknown.Action == ErrorGuidanceAction.Report);
        check("docs follow the environment",
            ErrorGuidance.For(ErrorGuidanceSurface.Sdk, "login_cancelled", null, "staging").DocsUrl.StartsWith("https://docs.haiven.gg/", StringComparison.Ordinal)
            && ErrorGuidance.For(ErrorGuidanceSurface.Sdk, "login_cancelled").DocsUrl.StartsWith("https://docs.sbx.haiven.gg/", StringComparison.Ordinal));
        check("the default log line",
            ErrorGuidance.Describe("rate_limited", "slow down", ErrorGuidance.For(ErrorGuidanceSurface.Ws, "rate_limited"))
                .StartsWith("haiven[rate_limited]: slow down | next: ", StringComparison.Ordinal));

        // HaivenRestException keeps its old constructor and gains reason and guidance.
        var rest = new HaivenRestException(400, "{\"code\":\"invalid_handoff_request\",\"message\":\"no\",\"reason\":\"redirect_not_allowed\"}");
        check("a REST refusal keeps its code and reads its reason",
            rest.Code == "invalid_handoff_request" && rest.Reason == "redirect_not_allowed" && rest.Guidance.Id == "sign-in.redirect-not-registered");
        var proxy = new HaivenRestException(503, null);
        check("a bodiless REST failure gets the status guidance", proxy.Code is null && proxy.Guidance.Id == "server.unavailable");
        check("HaivenRestException.ToString appends the next step", proxy.ToString().Contains("next: " + proxy.Guidance.NextStep));
        check("the REST log line names the code",
            ErrorGuidance.TryDescribe(rest, out var restLine) && restLine.StartsWith("haiven[invalid_handoff_request]: ", StringComparison.Ordinal));

        // HandoffException: the old constructors leave the code null; the new ones set it.
        var legacy = new HandoffException("old");
        check("a handoff error without a code gets unknown-code", legacy.Code is null && legacy.Guidance.Id == "unknown-code");
        var coded = new HandoffException("cancelled", SdkErrorCode.LoginCancelled);
        check("a coded handoff error carries its guidance", coded.Code == SdkErrorCode.LoginCancelled && coded.Guidance.Id == "sign-in.cancelled");
        // Recognition is reported apart from the code's value (SDK-CODES-2, SDK-GUIDE-2).
        check("a known REST code is recognised", rest.IsCodeRecognised);
        var minted = new HaivenRestException(400, "{\"code\":\"minted_after_this_build\",\"message\":\"no\"}");
        check("an unknown REST code keeps its value and is not recognised",
            minted.Code == "minted_after_this_build" && !minted.IsCodeRecognised && minted.Guidance.Id == "unknown-code");
        check("a bodiless REST failure has no recognised code", !proxy.IsCodeRecognised);
        var knownFrame = ServerFrame.Parse("{\"type\":\"pong\",\"requestId\":\"rq-1\",\"success\":false,\"error\":\"not_channel_member\"}");
        var mintedFrame = ServerFrame.Parse("{\"type\":\"pong\",\"requestId\":\"rq-1\",\"success\":false,\"error\":\"minted_after_this_build\"}");
        var cleanFrame = ServerFrame.Parse("{\"type\":\"pong\",\"requestId\":\"rq-1\",\"success\":true}");
        check("a known realtime code is recognised", knownFrame.IsErrorRecognised);
        check("an unknown realtime code keeps its value and is not recognised",
            mintedFrame.Error == "minted_after_this_build" && !mintedFrame.IsErrorRecognised);
        check("a frame without an error has no recognised code", !cleanFrame.IsErrorRecognised);

        var refused = new HandoffException("exchange refused", rest);
        check("a refused exchange carries the REST guidance", refused.Code is null && refused.Guidance.Id == "sign-in.redirect-not-registered");
        check("HandoffException.ToString appends the next step", coded.ToString().Contains("next: " + coded.Guidance.NextStep));

        // The config file Studio's download gives a .NET game.
        var path = Path.Combine(Path.GetTempPath(), "haiven-config-" + Guid.NewGuid().ToString("N") + ".json");
        try
        {
            File.WriteAllText(path, "{\"environment\":\"staging\",\"integration_id\":\"int_1\",\"redirect_uri\":\"http://127.0.0.1:47615/haiven/callback\"}");
            var loaded = HaivenConfig.Load(path);
            check("a config file loads with its preset URLs",
                loaded.Environment == "staging"
                && loaded.IntegrationId == "int_1"
                && loaded.RestUri.AbsoluteUri == "https://haiven.gg/v0"
                && loaded.CreateHandoffOptions().Environment == "staging");
            File.WriteAllText(path, "{\"environment\":\"sandbox\"}");
            try
            {
                HaivenConfig.Load(path);
                check("a config file without an integration id is refused", false);
            }
            catch (HaivenSdkException error)
            {
                check("a config file without an integration id is refused", error.Code == SdkErrorCode.ConfigMissingIntegrationId);
            }
            var aliased = HaivenConfig.FromJson("{\"environment\":\"sandbox\",\"environment_id\":\"int_1\"}");
            check("environment_id loads as the integration id",
                aliased.EnvironmentId == "int_1" && aliased.IntegrationId == "int_1" && aliased.Environment == "sandbox");
            var named = new HaivenConfig(environmentId: "int_1");
            check("environmentId is the integration id",
                named.EnvironmentId == "int_1" && named.IntegrationId == "int_1");
            try
            {
                _ = new HaivenConfig("a", environmentId: "b");
                check("disagreeing id properties are refused", false);
            }
            catch (HaivenSdkException error)
            {
                check("disagreeing id properties are refused", error.Code == SdkErrorCode.ConfigMissingIntegrationId);
            }
            var handoff = new HandoffOptions(
                entryUri: new Uri("https://haiven.gg/connect/game"),
                exchangeUri: new Uri("https://haiven.gg/v0/auth/handoff/exchange"),
                redirectUri: new Uri("mygame://callback"),
                environmentId: "int_1");
            check("handoff accepts only a named environment id", handoff.EnvironmentId == "int_1" && handoff.IntegrationId == "int_1");
            var matched = HaivenConfig.FromJson("{\"integration_id\":\"int_1\",\"environment_id\":\"int_1\"}");
            check("matching id keys load", matched.IntegrationId == "int_1");
            try
            {
                HaivenConfig.FromJson("{\"integration_id\":\"a\",\"environment_id\":\"b\"}");
                check("disagreeing id keys are refused", false);
            }
            catch (HaivenJsonException)
            {
                check("disagreeing id keys are refused", true);
            }
        }
        finally
        {
            File.Delete(path);
        }

        // The Unity socket's own codes, which no session-core scenario reaches.
        var previous = SynchronizationContext.Current;
        SynchronizationContext.SetSynchronizationContext(null);
        try
        {
            using var socket = new UnitySocket();
            check("the Unity socket refuses off the main thread with main_thread_required", false);
        }
        catch (HaivenSdkException error)
        {
            check("the Unity socket refuses off the main thread with main_thread_required",
                error.Code == SdkErrorCode.MainThreadRequired && error.Guidance.Id == "config.main-thread-required"
                && error.Message.StartsWith("haiven[main_thread_required]: ", StringComparison.Ordinal));
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(previous);
        }

        using (var direct = new UnitySocket(HaivenDispatch.Direct))
        using (var session = new HaivenSessionCore(direct, () => "scripted-token"))
        {
            try
            {
                session.Opened();
                check("opening a session before connect raises realtime_opened_before_connect", false);
            }
            catch (HaivenSdkException error)
            {
                check("opening a session before connect raises realtime_opened_before_connect",
                    error.Code == SdkErrorCode.RealtimeOpenedBeforeConnect
                    && error.Guidance.Id == "realtime.opened-before-connect"
                    && !error.Message.Contains("scripted-token"));
            }
            check("a refused handshake leaves the session pending", session.State == HaivenSessionState.Pending);
        }
    }
    /// <summary>
    /// A handoff failure an exchange transport raises links to the configured
    /// environment's docs, though the transport never saw the configuration.
    /// </summary>
    public static async Task RunEnvironmentAsync(Action<string, bool> check)
    {
        const string StagingDocs = "https://docs.haiven.gg/";
        var refusal = new HaivenRestException(400, "{\"code\":\"invalid_handoff_request\",\"message\":\"no\",\"reason\":\"redirect_not_allowed\"}");
        var cases = new (string Name, Func<Exception> Raise, string Id)[]
        {
            ("an unreachable exchange", () => new HandoffException("unreachable", SdkErrorCode.TransportUnreachable), "network.unreachable"),
            ("a refused exchange", () => new HandoffException("refused", new HaivenRestException(400, "{\"code\":\"invalid_handoff_request\",\"message\":\"no\",\"reason\":\"redirect_not_allowed\"}")), refusal.Guidance.Id),
            ("an invalid credential", () => SafeParse("{\"refresh_token\":\"r\"}"), ErrorGuidance.For(ErrorGuidanceSurface.Sdk, "invalid_credential").Id),
            ("a bare REST refusal", () => new HaivenRestException(503, null), "server.unavailable"),
        };
        foreach (var (name, raise, id) in cases)
        {
            var options = new HandoffOptions(
                new Uri("https://haiven.gg/connect/game"),
                new Uri("https://haiven.gg/v0/auth/handoff/exchange"),
                "int_1",
                new Uri("haiven-example://auth/callback"))
            {
                Environment = "staging",
            };
            var coordinator = new HandoffCoordinator(
                options, new RecordingBrowser(), new RecordingTransactions(), new StoreOnlyTokens(),
                new ThrowingExchange(raise), new RecordingDispatcher());
            var start = coordinator.BeginLogin();
            Exception? caught = null;
            try
            {
                await coordinator.CompleteAsync(new Uri("haiven-example://auth/callback?code=c&state=" + start.State));
            }
            catch (Exception error)
            {
                caught = error;
            }
            var guidance = caught switch
            {
                HandoffException handoff => handoff.Guidance,
                HaivenRestException rest => rest.Guidance,
                _ => null,
            };
            check(name + " keeps its guidance", guidance?.Id == id);
            check(name + " links to the configured environment's docs",
                guidance is not null && guidance.DocsUrl.StartsWith(StagingDocs, StringComparison.Ordinal));
            if (caught is HandoffException { InnerException: HaivenRestException inner })
            {
                check(name + "'s REST cause links there too", inner.Guidance.DocsUrl.StartsWith(StagingDocs, StringComparison.Ordinal));
            }
        }

        // A refusal built for an environment keeps it.
        var sandboxRefusal = new HaivenRestException(503, null, null, "sandbox");
        var keeps = new HandoffCoordinator(
            new HandoffOptions(
                new Uri("https://haiven.gg/connect/game"),
                new Uri("https://haiven.gg/v0/auth/handoff/exchange"),
                "int_1",
                new Uri("haiven-example://auth/callback"))
            {
                Environment = "staging",
            },
            new RecordingBrowser(), new RecordingTransactions(), new StoreOnlyTokens(),
            new ThrowingExchange(() => sandboxRefusal), new RecordingDispatcher());
        var keepsStart = keeps.BeginLogin();
        try
        {
            await keeps.CompleteAsync(new Uri("haiven-example://auth/callback?code=c&state=" + keepsStart.State));
        }
        catch (HaivenRestException)
        {
        }
        check("a refusal built for an environment keeps its docs",
            sandboxRefusal.Guidance.DocsUrl.StartsWith("https://docs.sbx.haiven.gg/", StringComparison.Ordinal));
    }

    private static Exception SafeParse(string json)
    {
        try
        {
            HandoffExchangeResponse.ParseJson(json);
            return new InvalidOperationException("the exchange response parsed");
        }
        catch (HandoffException error)
        {
            return error;
        }
    }

    private sealed class ThrowingExchange : IHandoffHttpTransport
    {
        private readonly Func<Exception> raise;
        public ThrowingExchange(Func<Exception> raise) => this.raise = raise;
        public Task<HandoffExchangeResponse> ExchangeAsync(Uri exchangeUri, HandoffExchangeRequest request, CancellationToken cancellationToken) =>
            throw raise();
    }
}
