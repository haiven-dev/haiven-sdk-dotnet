// Runner #2 of the client corpus: HaivenSessionCore against a scripted server.
//
// The suite is gaming-client/v0 (conformance/gaming-client/v0 in this repository),
// the same file the TypeScript, C++ and GDScript runners execute.
// A scenario scripts exactly the frames the server sends; this drives the core
// through RecordingSocket and asserts what it wrote, what it handed up, and what
// it asked of the credential owner (SDK-CREDENTIAL).
//
// A `configure` step constructs a HaivenConfig from a game's configuration, and
// an `expect_guidance` step reads the guidance on the latest error the binding
// handed over for a surface and code: a HaivenRestException, a delivered frame,
// the session's close, or the HaivenSdkException construction threw (SDK-GUIDE).

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Haiven.Sdk;
using Haiven.Sdk.Json;

static class ClientConformance
{
    /// <summary>The names this runner answers to in a scenario's <c>waivers</c>.</summary>
    private static readonly string[] Names = { "dotnet", "gaming/unity" };

    /// <summary>Runs every scenario; returns the failures and how many ran.</summary>
    public static (List<string> Failures, int Ran) Run()
    {
        var failures = new List<string>();
        var path = Path.Combine(
            RepoRoot(), "conformance", "gaming-client", "v0", "generated", "suite.json");
        var suite = JsonNode.Parse(File.ReadAllText(path))!.AsObject();
        var claimed = Names.Append((string)suite["lifecycle"]!).ToArray();
        var ran = 0;

        foreach (var scenario in suite["scenarios"]!.AsArray().Select(node => node!.AsObject()))
        {
            var id = (string)scenario["id"]!;
            var waivers = scenario["waivers"]!.AsObject();
            if (claimed.FirstOrDefault(waivers.ContainsKey) is { } name)
            {
                Console.Error.WriteLine($"waived {id}: {(string)waivers[name]!}");
                continue;
            }

            ran++;
            var failure = RunScenario(scenario);
            if (failure is not null) failures.Add($"client conformance {id}: {failure}");
        }

        return (failures, ran);
    }

    /// <summary>
    /// The credentials a scenario names, by the token the runner gives the session:
    /// the one its first socket starts with, and the one a new handoff returns.
    /// </summary>
    private static readonly Dictionary<string, string> Credentials = new()
    {
        ["original"] = "scripted-token",
        ["handedOff"] = "handed-off-token",
    };

    private static string? RunScenario(JsonObject scenario)
    {
        var token = Credentials["original"];
        var counter = 0;
        var delivered = new List<ServerFrame>();
        // What the sessions asked of the credential owner, in order.
        var asked = new List<HaivenCredentialAction>();
        var answered = 0;
        RecordingSocket socket = null!;
        HaivenSessionCore session = null!;
        // The latest error handed over per surface, for expect_guidance.
        HaivenRestException? latestRest = null;
        HaivenSdkException? latestSdk = null;
        string? lastClose = null;
        void Connect()
        {
            socket = new RecordingSocket();
            session = new HaivenSessionCore(socket, () => token, () => $"rq-{++counter}");
            session.FrameReceived += received => delivered.Add(received.Frame);
            session.CredentialActionRequired += asked.Add;
            session.Closed += (code, reason) => lastClose = $"{code}:{reason}";
        }

        Connect();
        var bound = new Dictionary<string, string>();
        var read = 0;
        var seen = 0;
        var steps = scenario["steps"]!.AsArray();

        for (var index = 0; index < steps.Count; index++)
        {
            var step = steps[index]!.AsObject();
            var verb = (string)step["do"]!;
            var at = $"step {index + 1} ({verb})";
            switch (verb)
            {
                case "open":
                    session.Opened();
                    break;
                case "call":
                    session.Send(
                        (string)step["type"]!,
                        step["payload"] is { } payload ? HaivenJson.Parse(payload.ToJsonString()) : null);
                    break;
                case "serve":
                    socket.Receive(Resolve(step["frame"]!, bound)!.ToJsonString());
                    break;
                case "expectSent":
                {
                    if (read >= socket.Sent.Count) return $"{at}: expected a {(string)step["type"]!} and nothing was written";
                    var frame = JsonNode.Parse(socket.Sent[read++])!.AsObject();
                    if ((string)frame["type"]! != (string)step["type"]!) return $"{at}: wrote {(string)frame["type"]!}";
                    var requestId = (string)frame["requestId"]!;
                    if (step["bind"] is { } bind) bound[(string)bind!] = requestId;
                    if (step["same"] is { } same && bound.GetValueOrDefault((string)same!) != requestId)
                    {
                        return $"{at}: wrote {requestId}, not {(string)same!}";
                    }
                    if (step["credential"] is { } credential)
                    {
                        if (!Credentials.TryGetValue((string)credential!, out var expected))
                        {
                            return $"{at}: unknown credential {(string)credential!}";
                        }
                        var offered = frame["payload"] is JsonValue value && value.TryGetValue<string>(out var text)
                            ? text
                            : frame["payload"]?.ToJsonString() ?? "(none)";
                        if (offered != expected) return $"{at}: offered {offered}, not the {(string)credential!} credential";
                    }
                    break;
                }
                case "expectQuiet":
                    if (read < socket.Sent.Count) return $"{at}: also wrote {socket.Sent[read]}";
                    break;
                case "expectState":
                {
                    var state = session.State.ToString().ToLowerInvariant();
                    if (state != (string)step["state"]!) return $"{at}: is {state}";
                    break;
                }
                case "expectDelivered":
                {
                    var type = (string)step["type"]!;
                    var offset = delivered.Skip(seen).ToList().FindIndex(frame => frame.Type == type);
                    if (offset < 0) return $"{at}: no {type} was handed to the caller";
                    var frame = delivered[seen + offset];
                    seen += offset + 1;
                    if (step["error"] is { } error && frame.Error != (string)error!) return $"{at}: error {frame.Error}";
                    break;
                }
                case "close":
                    socket.Finish((int)step["code"]!, (string)step["reason"]!);
                    break;
                case "reconnect":
                    switch ((string)step["credential"]!)
                    {
                        case "kept":
                            break;
                        case "handedOff":
                            token = Credentials["handedOff"];
                            break;
                        default:
                            return $"{at}: unknown credential {(string)step["credential"]!}";
                    }

                    session.Close();
                    Connect();
                    read = 0;
                    break;
                case "rest":
                {
                    // A .NET REST transport reports a non-2xx response as
                    // HaivenRestException(status, body), and the exception reads the
                    // error body itself, so that is the binding's REST error handling.
                    // It asks the credential owner nothing: the suite waives the
                    // credential scenarios that expect it to.
                    var status = (int)step["status"]!;
                    if (status < 400) break;
                    var body = step["code"] is { } restCode
                        ? new JsonObject { ["code"] = (string)restCode!, ["message"] = "scripted" }.ToJsonString()
                        : null;
                    latestRest = new HaivenRestException(status, body);
                    if (latestRest.StatusCode != status) return $"{at}: failed with another status";
                    break;
                }
                case "configure":
                {
                    var config = step["config"]?.AsObject() ?? new JsonObject();
                    string? Key(string name) => config[name] is { } value ? (string)value! : null;
                    HaivenConfig? configured = null;
                    try
                    {
                        // HaivenConfig makes no network request: it has nothing to make one with.
                        configured = new HaivenConfig(
                            Key("integration_id"),
                            Key("environment"),
                            Key("redirect_uri"),
                            apiBaseUrl: Key("api_base_url"));
                    }
                    catch (HaivenSdkException error)
                    {
                        latestSdk = error;
                    }

                    if (step["error"] is { } expectedError)
                    {
                        if (configured is not null) return $"{at}: construction did not fail";
                        if (latestSdk!.Code.Value != (string)expectedError!) return $"{at}: failed with {latestSdk.Code.Value}";
                        break;
                    }

                    if (configured is null) return $"{at}: construction failed with {latestSdk?.Code.Value}";
                    if (step["urls"] is JsonObject urls)
                    {
                        var derived = new Dictionary<string, string>
                        {
                            ["rest"] = configured.RestUri.AbsoluteUri,
                            ["realtime"] = configured.RealtimeUri.AbsoluteUri,
                            ["sign_in"] = configured.SignInUri.AbsoluteUri,
                            ["exchange"] = configured.ExchangeUri.AbsoluteUri,
                        };
                        foreach (var (name, value) in urls)
                        {
                            if (derived.GetValueOrDefault(name) != (string)value!)
                            {
                                return $"{at}: derived {name} {derived.GetValueOrDefault(name)}, not {(string)value!}";
                            }
                        }
                    }
                    break;
                }
                case "expect_guidance":
                {
                    var code = (string)step["code"]!;
                    ErrorGuidance? guidance;
                    // Whether the code reports itself recognised, on the surfaces whose codes are open values.
                    bool? recognised = null;
                    switch ((string)step["surface"]!)
                    {
                        case "rest":
                            if (latestRest?.Code != code) return $"{at}: no REST error with that code";
                            guidance = latestRest.Guidance;
                            recognised = latestRest.IsCodeRecognised;
                            break;
                        case "http-status":
                            if (latestRest is null || latestRest.Code is not null) return $"{at}: no REST error without a body";
                            if (latestRest.StatusCode.ToString() != code) return $"{at}: no REST error with that status";
                            guidance = latestRest.Guidance;
                            break;
                        case "ws":
                        {
                            var frame = delivered.LastOrDefault(candidate => candidate.Error == code);
                            if (frame is null) return $"{at}: no frame with that error was handed to the caller";
                            guidance = frame.Guidance;
                            recognised = frame.IsErrorRecognised;
                            break;
                        }
                        case "ws-close":
                            if (lastClose != code) return $"{at}: the session did not close so";
                            guidance = session.CloseGuidance;
                            break;
                        case "sdk":
                            if (latestSdk?.Code.Value != code) return $"{at}: no SDK error with that code";
                            guidance = latestSdk.Guidance;
                            break;
                        default:
                            return $"{at}: unknown surface {(string)step["surface"]!}";
                    }

                    if (step["recognised"] is { } expected)
                    {
                        if (recognised is null) return $"{at}: a {(string)step["surface"]!} code reports no recognition";
                        if (recognised != (bool)expected) return $"{at}: recognised is {recognised}";
                    }
                    if (GuidanceFailure(guidance, step) is { } failure) return $"{at}: {failure}";
                    break;
                }
                case "expectCredential":
                {
                    var expected = (string)step["action"]!;
                    if (expected == "retain")
                    {
                        if (answered < asked.Count) return $"{at}: asked to {ActionName(asked[answered])}";
                        break;
                    }

                    if (answered >= asked.Count) return $"{at}: asked nothing";
                    var action = ActionName(asked[answered++]);
                    if (action != expected) return $"{at}: asked to {action}";
                    break;
                }
                default:
                    return $"{at}: unknown step";
            }
        }

        return null;
    }

    /// <summary>
    /// Why <paramref name="guidance"/> does not meet an expect_guidance step: the
    /// id and action it names, a next step, and an https docs URL ending in the
    /// registry record's path, with no credential in either. Never the wording.
    /// </summary>
    private static string? GuidanceFailure(ErrorGuidance? guidance, JsonObject step)
    {
        if (guidance is null) return "the error carries no guidance";
        if (guidance.Id != (string)step["id"]!) return $"guidance id {guidance.Id}";
        if (step["action"] is { } action && guidance.Action != (string)action!) return $"guidance action {guidance.Action}";
        if (string.IsNullOrWhiteSpace(guidance.NextStep)) return "empty next step";
        if (!Uri.TryCreate(guidance.DocsUrl, UriKind.Absolute, out var docs) || docs.Scheme != Uri.UriSchemeHttps)
        {
            return $"docs URL {guidance.DocsUrl} is not absolute https";
        }
        if (!GuidanceTable.Records.TryGetValue(guidance.Id, out var record)) return $"guidance {guidance.Id} is not in the registry";
        if (!guidance.DocsUrl.EndsWith(record.Docs, StringComparison.Ordinal)) return $"docs URL does not end in {record.Docs}";
        foreach (var credential in Credentials.Values)
        {
            if (guidance.NextStep.Contains(credential) || guidance.DocsUrl.Contains(credential))
            {
                return "guidance carries a credential";
            }
        }
        return null;
    }

    /// <summary>The corpus name of a credential action.</summary>
    private static string ActionName(HaivenCredentialAction action) => action switch
    {
        HaivenCredentialAction.Clear => "clear",
        HaivenCredentialAction.RetryFreshSocket => "retryFreshSocket",
        _ => "retain",
    };

    /// <summary>Replaces every <c>{"ref": alias}</c> with the request id bound to that alias.</summary>
    private static JsonNode? Resolve(JsonNode? node, IReadOnlyDictionary<string, string> bound)
    {
        switch (node)
        {
            case JsonObject obj when obj.Count == 1 && obj["ref"] is JsonValue alias:
                return JsonValue.Create(bound[(string)alias!]);
            case JsonObject obj:
            {
                var copy = new JsonObject();
                foreach (var (key, value) in obj) copy[key] = Resolve(value, bound);
                return copy;
            }
            case JsonArray array:
                return new JsonArray(array.Select(item => Resolve(item, bound)).ToArray());
            default:
                return node?.DeepClone();
        }
    }

    private static string RepoRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        // The directory that holds the suite: the monorepo root, or the root of
        // the promoted haiven-sdk-dotnet repository, which carries the same path.
        while (directory is not null && !File.Exists(
            Path.Combine(directory.FullName, "conformance", "gaming-client", "v0", "generated", "suite.json")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? Directory.GetCurrentDirectory();
    }
}
