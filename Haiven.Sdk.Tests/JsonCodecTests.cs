// The JSON seam: the configured codec's reader and writer, and the generated
// contract and REST codecs over them. Runs under whichever codec Program.cs
// selected, so every assertion here is one both backends must satisfy; the few
// places they are allowed to differ (the reflective fallback) branch on it.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using Haiven.Sdk;
using Haiven.Sdk.Contracts.V0;
using Haiven.Sdk.Json;
using Haiven.Sdk.Json.SystemTextJson;
using RestJson = Haiven.Sdk.Rest.RestJson;

static class JsonCodecTests
{
    public static List<string> Run()
    {
        var failures = new List<string>();
        void Check(string what, bool condition)
        {
            if (!condition) failures.Add($"[{HaivenJson.Default.Name}] {what}");
        }

        bool Throws<TException>(Action action)
            where TException : Exception
        {
            try
            {
                action();
                return false;
            }
            catch (TException)
            {
                return true;
            }
        }

        var codec = HaivenJson.Default;
        var reflective = codec is SystemTextJsonCodec;

        Check("Haiven.Sdk does not reference System.Text.Json",
            typeof(HaivenSessionCore).Assembly.GetReferencedAssemblies().All(name => name.Name != "System.Text.Json"));

        // --- The reader ---------------------------------------------------------
        var escaped = codec.Parse("""  {"s":"q\"b\\s\/ \b\f\n\r\t \u00e9 \ud83d\ude00","n":-0.5e-3,"a":[true,false,null],"o":{}}  """);
        Check("a string's escapes decode", escaped.TryGetProperty("s", out var text)
            && text.GetString() == "q\"b\\s/ \b\f\n\r\t \u00e9 \U0001F600");
        Check("a number keeps its source text", escaped.TryGetProperty("n", out var number)
            && number.GetNumberText() == "-0.5e-3");
        Check("an array keeps its kinds in order", escaped.TryGetProperty("a", out var array)
            && array.EnumerateArray().Select(item => item.Kind).SequenceEqual(
                new[] { HaivenJsonKind.True, HaivenJsonKind.False, HaivenJsonKind.Null }));
        Check("an empty object is an object", escaped.TryGetProperty("o", out var empty)
            && empty.Kind == HaivenJsonKind.Object && !empty.EnumerateObject().Any());

        var presence = codec.Parse("""{"present":null}""");
        Check("a member sent as null is present", presence.TryGetProperty("present", out var sentNull)
            && sentNull.Kind == HaivenJsonKind.Null);
        Check("a member not sent is absent", !presence.TryGetProperty("absent", out _));
        Check("a duplicate member resolves to the last", codec.Parse("""{"k":1,"k":2}""").TryGetProperty("k", out var duplicate)
            && duplicate.GetNumberText() == "2");

        var big = codec.Parse("""{"id":9007199254740993}""");
        Check("a 64-bit integer past 2^53 reads exactly", big.TryGetProperty("id", out var id)
            && HaivenJsonRead.Int64(id, "id") == 9007199254740993L);

        foreach (var malformed in new[]
        {
            "", "{", "{\"a\":1,}", "[1,]", "01", "1.", ".5", "+1", "-", "1e", "\"\\x\"", "\"unterminated",
            "\"tab\there\"", "tru", "nul", "{} {}", "NaN", "'single'", "{a:1}", "[1 2]", "\"\\u12\"",
        })
        {
            Check($"malformed JSON is refused: {malformed}", Throws<HaivenJsonException>(() => codec.Parse(malformed)));
        }

        Check("64 levels of nesting parse", Throws<HaivenJsonException>(() => codec.Parse(new string('[', 64) + new string(']', 64))) == false);
        Check("65 levels are refused", Throws<HaivenJsonException>(() => codec.Parse(new string('[', 65) + new string(']', 65))));

        // --- The writer ---------------------------------------------------------
        var awkward = "q\"b\\s\n\u0001\u2028 \U0001F600 <&>";
        var written = HaivenJson.Serialize(new Dictionary<string, object?>
        {
            ["text"] = awkward,
            ["max"] = long.MaxValue,
            ["tenth"] = 0.1,
            ["flag"] = true,
            ["nothing"] = null,
            ["list"] = new object?[] { 1, "two", null },
        });
        var reread = codec.Parse(written);
        Check("a written string reads back exactly", reread.TryGetProperty("text", out var back) && back.GetString() == awkward);
        Check("a written long is exact", reread.TryGetProperty("max", out var max) && HaivenJsonRead.Int64(max, "max") == long.MaxValue);
        Check("a written double round-trips", reread.TryGetProperty("tenth", out var tenth) && HaivenJsonRead.Double(tenth, "tenth") == 0.1);
        Check("an explicit null in a dictionary is written", reread.TryGetProperty("nothing", out var nothing) && nothing.Kind == HaivenJsonKind.Null);
        Check("a sequence is an array", reread.TryGetProperty("list", out var list) && list.EnumerateArray().Count() == 3);
        Check("JSON has no NaN", Throws<ArgumentException>(() => HaivenJson.Serialize(double.NaN)));

        object nested = "leaf";
        for (var depth = 0; depth < BuiltInJsonCodec.MaxDepth; depth++) nested = new object[] { nested };
        Check("the built-in writer accepts its maximum nesting depth",
            !Throws<HaivenJsonException>(() => HaivenJson.Serialize(nested, BuiltInJsonCodec.Instance)));
        nested = new object[] { nested };
        Check("the built-in writer rejects excessive nesting with a controlled error",
            Throws<HaivenJsonException>(() => HaivenJson.Serialize(nested, BuiltInJsonCodec.Instance)));

        var cycle = new Dictionary<string, object?>();
        cycle["self"] = cycle;
        Check("the built-in writer rejects cyclic containers with a controlled error",
            Throws<HaivenJsonException>(() => HaivenJson.Serialize(cycle, BuiltInJsonCodec.Instance)));

        var culture = Thread.CurrentThread.CurrentCulture;
        try
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo("de-DE");
            Check("numbers ignore the game's culture", HaivenJson.Serialize(1.5) == "1.5"
                && HaivenJsonRead.Double(codec.Parse("1.5"), "n") == 1.5);
        }
        finally
        {
            Thread.CurrentThread.CurrentCulture = culture;
        }

        Check("a node written by the other codec copies through",
            codec.Parse(HaivenJson.Serialize(BuiltInJsonCodec.Instance.Parse("""{"a":[1,{"b":"c"}]}"""))).ToJson().Replace(" ", "") == """{"a":[1,{"b":"c"}]}""");

        // --- Generated contract codecs ------------------------------------------
        void CheckSnapshotWireId<T>(string json) where T : class
        {
            var contract = typeof(T);
            var snapshot = HaivenJsonRead.Known(contract, codec.Parse(json), "snapshot", codec);
            var encoded = codec.Parse(HaivenJson.Serialize(snapshot, codec));
            Check($"{contract.Name} writes the exact 64-bit game ID",
                encoded.TryGetProperty("gameId", out var id) && id.GetNumberText() == "9007199254740993");
            Check($"{contract.Name} keeps appId absent on legacy snapshots",
                contract.GetProperty("AppId")!.GetValue(snapshot) is null && !encoded.TryGetProperty("appId", out _));
            Check($"{contract.Name} keeps the game ID off its public type",
                contract.GetProperty("GameId") is null && contract.GetField("GameId") is null);
            var missingId = json.Replace("\"gameId\":9007199254740993,", "", StringComparison.Ordinal);
            Check($"{contract.Name} requires the game ID on the wire",
                Catch(() => HaivenJsonRead.Known(contract, codec.Parse(missingId), "snapshot", codec))
                    is HaivenJsonException error && error.Message.Contains(".gameId", StringComparison.Ordinal));

            if (reflective)
            {
                SnapshotEnvelope<T>? DecodeNested(string input) => WsApi.Decode<SnapshotEnvelope<T>>(
                    ServerFrame.Parse("{\"type\":\"game.state\",\"payload\":{\"snapshot\":" + input + "}}"));

                var appIdOnly = json.Replace("\"gameId\":", "\"appId\":", StringComparison.Ordinal);
                var both = json.Replace("\"gameId\":9007199254740993", "\"appId\":9007199254740993,\"gameId\":9007199254740993", StringComparison.Ordinal);
                foreach (var input in new[] { json, appIdOnly, both })
                {
                    var nested = DecodeNested(input);
                    var wire = codec.Parse(HaivenJson.Serialize(nested, codec));
                    Check($"nested {contract.Name} preserves the exact wire ID",
                        wire.TryGetProperty("snapshot", out var nestedSnapshot)
                        && nestedSnapshot.TryGetProperty("gameId", out var nestedId)
                        && nestedId.GetNumberText() == "9007199254740993"
                        && (input == json
                            ? !nestedSnapshot.TryGetProperty("appId", out _)
                            : nestedSnapshot.TryGetProperty("appId", out var nestedAppId)
                              && nestedAppId.GetNumberText() == "9007199254740993"));
                }

                var conflict = both.Replace("\"appId\":9007199254740993", "\"appId\":9007199254740994", StringComparison.Ordinal);
                Check($"nested {contract.Name} rejects conflicting IDs",
                    Catch(() => DecodeNested(conflict)) is Exception conflictError
                    && Mentions(conflictError, ".appId: must match gameId"));
                var nullAppId = appIdOnly.Replace("\"appId\":9007199254740993", "\"appId\":null", StringComparison.Ordinal);
                Check($"nested {contract.Name} rejects a null appId",
                    Catch(() => DecodeNested(nullAppId)) is Exception nullError
                    && Mentions(nullError, ".appId"));
                Check($"nested {contract.Name} requires an ID",
                    Catch(() => DecodeNested(missingId)) is Exception missingError
                    && Mentions(missingError, ".gameId"));

                var legacy = missingId.Replace("legacy-environment", "100427-k3f9x2m7q4wd", StringComparison.Ordinal)
                    .Replace("\"validTo\":null,", "", StringComparison.Ordinal);
                var legacyNested = DecodeNested(legacy);
                var legacyWire = codec.Parse(HaivenJson.Serialize(legacyNested, codec));
                Check($"nested {contract.Name} recovers the previous payload's omitted ID",
                    legacyWire.TryGetProperty("snapshot", out var legacySnapshot)
                    && legacySnapshot.TryGetProperty("gameId", out var legacyGameId)
                    && legacyGameId.GetNumberText() == "100427"
                    && !legacySnapshot.TryGetProperty("appId", out _));
                if (contract == typeof(OfflineEntitlementsSnapshot))
                {
                    foreach (var (spelling, input) in new[]
                    {
                        ("omitted ID", legacy),
                        ("gameId", json.Replace("\"validTo\":null,", "", StringComparison.Ordinal)),
                        ("appId", appIdOnly.Replace("\"validTo\":null,", "", StringComparison.Ordinal)),
                    })
                    {
                        Check($"nested legacy entitlements with {spelling} restore a permanent expiry and keep a dated expiry",
                            DecodeNested(input)?.Snapshot is OfflineEntitlementsSnapshot entitlements
                            && entitlements.Entitlements.Length == 2
                            && entitlements.Entitlements[0].ValidTo == null
                            && entitlements.Entitlements[1].ValidTo == "2027-12-06T00:00:00Z");
                    }
                    var missingExpiry = json.Replace("\"validTo\":null,", "", StringComparison.Ordinal);
                    Check("root entitlements still require a wire expiry",
                        Catch(() => System.Text.Json.JsonSerializer.Deserialize(missingExpiry, contract, SystemTextJsonCodec.FallbackOptions))
                            is Exception expiryError && Mentions(expiryError, ".validTo"));
                    var conflictingLegacy = conflict.Replace("\"validTo\":null,", "", StringComparison.Ordinal);
                    Check("nested legacy entitlements with a missing expiry still reject conflicting IDs",
                        Catch(() => DecodeNested(conflictingLegacy)) is Exception legacyConflict
                            && Mentions(legacyConflict, ".appId: must match gameId"));
                }
                var rootWithoutId = missingId.Replace("legacy-environment", "100427-k3f9x2m7q4wd", StringComparison.Ordinal);
                Check($"root {contract.Name} with fallback options still requires a wire ID",
                    Catch(() => System.Text.Json.JsonSerializer.Deserialize(rootWithoutId, contract, SystemTextJsonCodec.FallbackOptions))
                        is Exception rootError && Mentions(rootError, ".gameId"));
                Check($"direct {contract.Name} still requires a wire ID even with a valid Environment ID",
                    Catch(() => HaivenJsonRead.Known(contract, codec.Parse(rootWithoutId), "snapshot", codec))
                        is HaivenJsonException directError && Mentions(directError, ".gameId"));
                var nullGameId = rootWithoutId.Replace("\"integrationId\":", "\"gameId\":null,\"integrationId\":", StringComparison.Ordinal);
                Check($"nested {contract.Name} refuses an explicit null wire ID",
                    Catch(() => DecodeNested(nullGameId)) is Exception nullGameError
                    && Mentions(nullGameError, ".gameId"));
            }
        }

        CheckSnapshotWireId<OfflineEntitlementsSnapshot>(
            """{"iss":"haiven","aud":"game","sub":"u1","gameId":9007199254740993,"integrationId":"legacy-environment","credentialId":"c1","iat":1,"refreshAfterSeconds":60,"domain":"entitlements","schemaVersion":0,"revision":"a","offlineUse":"read_only","asOf":"2026-12-06T00:00:00Z","entitlements":[{"code":"permanent","kind":"item","source":"reward","state":"active","validTo":null,"validFrom":"2026-12-06T00:00:00Z"},{"code":"timed","kind":"item","source":"reward","state":"active","validTo":"2027-12-06T00:00:00Z","validFrom":"2026-12-06T00:00:00Z"}]}""");
        CheckSnapshotWireId<OfflineInventorySnapshot>(
            """{"iss":"haiven","aud":"game","sub":"u1","gameId":9007199254740993,"integrationId":"legacy-environment","credentialId":"c1","iat":1,"refreshAfterSeconds":60,"domain":"inventory","schemaVersion":0,"revision":"a","offlineUse":"read_only","consumableUseUntil":120,"items":[]}""");

        void CheckSnapshotAppId<T>(string json)
        {
            var contract = typeof(T);
            var snapshot = HaivenJsonRead.Known(contract, codec.Parse(json), "snapshot", codec);
            var appId = (long?)contract.GetProperty("AppId")!.GetValue(snapshot);
            Check($"{contract.Name} reads an app ID past 32 bits", appId == 2147483648L);
            var encoded = codec.Parse(HaivenJson.Serialize(snapshot, codec));
            Check($"{contract.Name} writes that app ID and its game ID alias in full",
                encoded.TryGetProperty("appId", out var writtenApp) && writtenApp.GetNumberText() == "2147483648"
                && encoded.TryGetProperty("gameId", out var writtenGame) && writtenGame.GetNumberText() == "2147483648");
            var conflictingId = json.Replace("\"appId\":2147483648", "\"appId\":2147483649", StringComparison.Ordinal);
            Check($"{contract.Name} rejects conflicting App IDs on the wire",
                Catch(() => HaivenJsonRead.Known(contract, codec.Parse(conflictingId), "snapshot", codec))
                    is HaivenJsonException conflict && conflict.Message.Contains(".appId: must match gameId", StringComparison.Ordinal));
            foreach (var invalidId in new[] { "null", "\"2147483648\"", "true", "2147483648.5", "9223372036854775808" })
            {
                var invalidJson = json.Replace("\"appId\":2147483648", $"\"appId\":{invalidId}", StringComparison.Ordinal);
                Check($"{contract.Name} rejects a present non-integer appId ({invalidId})",
                    Catch(() => HaivenJsonRead.Known(contract, codec.Parse(invalidJson), "snapshot", codec))
                        is HaivenJsonException invalid && invalid.Message.Contains(".appId", StringComparison.Ordinal));
            }
            var appIdOnly = json.Replace("\"gameId\":2147483648,", "", StringComparison.Ordinal);
            var fromAppIdOnly = HaivenJsonRead.Known(contract, codec.Parse(appIdOnly), "snapshot", codec);
            var appIdOnlyEcho = codec.Parse(HaivenJson.Serialize(fromAppIdOnly, codec));
            Check($"{contract.Name} reads appId alone and writes matching IDs",
                (long?)contract.GetProperty("AppId")!.GetValue(fromAppIdOnly) == 2147483648L
                && appIdOnlyEcho.TryGetProperty("appId", out var onlyApp) && onlyApp.GetNumberText() == "2147483648"
                && appIdOnlyEcho.TryGetProperty("gameId", out var onlyGame) && onlyGame.GetNumberText() == "2147483648");
            var nullGameId = json.Replace("\"gameId\":2147483648,", "\"gameId\":null,", StringComparison.Ordinal);
            Check($"{contract.Name} rejects a null gameId even with appId present",
                Catch(() => HaivenJsonRead.Known(contract, codec.Parse(nullGameId), "snapshot", codec))
                    is HaivenJsonException nullGameIdError && nullGameIdError.Message.Contains(".gameId", StringComparison.Ordinal));

            string WithAliases(string app, string game) => json
                .Replace("\"appId\":2147483648", $"\"appId\":{app}", StringComparison.Ordinal)
                .Replace("\"gameId\":2147483648", $"\"gameId\":{game}", StringComparison.Ordinal);
            foreach (var (nonInteger, integer) in new[]
            {
                ("9007199254740993.5", "9007199254740994"),
                ("100427.000000000001", "100427"),
                ("1e-999", "0"),
                ("1e-9999999999999999999999999", "0"),
                ("-9223372036854775808.5", "-9223372036854775808"),
                ("9.223372036854775808e18", "9223372036854775807"),
                ("-9.223372036854775809e18", "-9223372036854775808"),
            })
            {
                Check($"{contract.Name} rejects non-integer appId even when rounding agrees",
                    Catch(() => HaivenJsonRead.Known(contract, codec.Parse(WithAliases(nonInteger, integer)), "snapshot", codec))
                        is HaivenJsonException invalidApp && invalidApp.Message.Contains(".appId", StringComparison.Ordinal));
                Check($"{contract.Name} rejects non-integer gameId even when rounding agrees",
                    Catch(() => HaivenJsonRead.Known(contract, codec.Parse(WithAliases(integer, nonInteger)), "snapshot", codec))
                        is HaivenJsonException invalidGame && invalidGame.Message.Contains(".gameId", StringComparison.Ordinal));
            }
            foreach (var malformed in new[] { "+1", "01", "1.", ".0", "1e", "1e+", "1e99999999999999999999999" })
            {
                Check($"{contract.Name} rejects a malformed or overflowing appId",
                    Catch(() => HaivenJsonRead.Known(contract, codec.Parse(WithAliases(malformed, "1")), "snapshot", codec))
                        is HaivenJsonException);
                Check($"{contract.Name} rejects a malformed or overflowing gameId",
                    Catch(() => HaivenJsonRead.Known(contract, codec.Parse(WithAliases("1", malformed)), "snapshot", codec))
                        is HaivenJsonException);
            }
            foreach (var (form, integer) in new[]
            {
                ("100427.0", "100427"),
                ("1e3", "1000"),
                ("9007199254740993.0", "9007199254740993"),
                ("9.007199254740993E+15", "9007199254740993"),
                ("92233720368547758070e-1", "9223372036854775807"),
                ("-9.223372036854775808e18", "-9223372036854775808"),
                ("9007199254740993" + new string('0', 100) + "e-100", "9007199254740993"),
                ("1000e-3", "1"),
                ("0.001e3", "1"),
                ("0.000e9999999999999999999999999", "0"),
                ("-0.0e-9999999999999999999999999", "0"),
            })
            {
                foreach (var swap in new[] { false, true })
                {
                    var integral = HaivenJsonRead.Known(contract,
                        codec.Parse(WithAliases(swap ? integer : form, swap ? form : integer)), "snapshot", codec);
                    var echo = codec.Parse(HaivenJson.Serialize(integral, codec));
                    Check($"{contract.Name} round-trips mathematically integral decimal and exponent aliases",
                        echo.TryGetProperty("appId", out var integralApp) && integralApp.GetNumberText() == integer
                        && echo.TryGetProperty("gameId", out var integralGame) && integralGame.GetNumberText() == integer);
                }
                var legacyJson = json.Replace("\"appId\":2147483648,", "", StringComparison.Ordinal)
                    .Replace("\"gameId\":2147483648", $"\"gameId\":{form}", StringComparison.Ordinal);
                var legacy = HaivenJsonRead.Known(contract, codec.Parse(legacyJson), "snapshot", codec);
                var legacyEcho = codec.Parse(HaivenJson.Serialize(legacy, codec));
                Check($"{contract.Name} round-trips a legacy integral decimal or exponent gameId without appId",
                    !legacyEcho.TryGetProperty("appId", out _)
                    && legacyEcho.TryGetProperty("gameId", out var legacyGame) && legacyGame.GetNumberText() == integer);
            }
            Check($"{contract.Name} still rejects mismatched mathematically integral aliases",
                Catch(() => HaivenJsonRead.Known(contract, codec.Parse(WithAliases("100427.0", "100428")), "snapshot", codec))
                    is HaivenJsonException mismatch && mismatch.Message.Contains(".appId: must match gameId", StringComparison.Ordinal));
            foreach (var boundary in new[] { "-9223372036854775808", "9223372036854775807" })
            {
                var bounded = HaivenJsonRead.Known(contract, codec.Parse(WithAliases(boundary, boundary)), "snapshot", codec);
                var echo = codec.Parse(HaivenJson.Serialize(bounded, codec));
                Check($"{contract.Name} round-trips matching signed 64-bit bounds",
                    echo.TryGetProperty("appId", out var boundedApp) && boundedApp.GetNumberText() == boundary
                    && echo.TryGetProperty("gameId", out var boundedGame) && boundedGame.GetNumberText() == boundary);
            }
            contract.GetProperty("AppId")!.SetValue(snapshot, 2147483649L);
            Check($"{contract.Name} rejects an App ID that differs from the decoded wire ID",
                Catch(() => HaivenJson.Serialize(snapshot, codec))
                    is HaivenJsonException error && error.Message.Contains(".appId", StringComparison.Ordinal));
        }

        CheckSnapshotAppId<OfflineEntitlementsSnapshot>(
            """{"iss":"haiven","aud":"game","sub":"u1","appId":2147483648,"gameId":2147483648,"integrationId":"legacy-environment","credentialId":"c1","iat":1,"refreshAfterSeconds":60,"domain":"entitlements","schemaVersion":0,"revision":"a","offlineUse":"read_only","asOf":"2026-12-06T00:00:00Z","entitlements":[]}""");
        CheckSnapshotAppId<OfflineInventorySnapshot>(
            """{"iss":"haiven","aud":"game","sub":"u1","appId":2147483648,"gameId":2147483648,"integrationId":"legacy-environment","credentialId":"c1","iat":1,"refreshAfterSeconds":60,"domain":"inventory","schemaVersion":0,"revision":"a","offlineUse":"read_only","consumableUseUntil":120,"items":[]}""");

        void CheckNewSnapshotWireId<T>(T snapshot, Action<string?> setIntegrationId, Action<long?> setAppId) where T : class
        {
            setIntegrationId("100427-k3f9x2m7q4wd");
            var encoded = codec.Parse(HaivenJson.Serialize(snapshot, codec));
            Check($"{typeof(T).Name} derives the game ID for a new snapshot",
                encoded.TryGetProperty("gameId", out var id) && id.GetNumberText() == "100427");
            setAppId(100427L);
            encoded = codec.Parse(HaivenJson.Serialize(snapshot, codec));
            Check($"{typeof(T).Name} writes matching App ID aliases on a new snapshot",
                encoded.TryGetProperty("appId", out var app) && app.GetNumberText() == "100427"
                && encoded.TryGetProperty("gameId", out var game) && game.GetNumberText() == "100427");
            setAppId(100428L);
            Check($"{typeof(T).Name} rejects a new snapshot with conflicting App IDs",
                Catch(() => HaivenJson.Serialize(snapshot, codec))
                    is HaivenJsonException mismatch && mismatch.Message.Contains(".appId", StringComparison.Ordinal));
            setAppId(null);

            foreach (var invalidId in new[] { null, "", "100427-k3f9x2m7q4wd\n" })
            {
                setIntegrationId(invalidId);
                Check($"{typeof(T).Name} requires a valid environment ID for a new snapshot",
                    Catch(() => HaivenJson.Serialize(snapshot, codec))
                        is HaivenJsonException error && error.Message.Contains(".gameId", StringComparison.Ordinal));
            }
        }

        var newEntitlements = new OfflineEntitlementsSnapshot();
        CheckNewSnapshotWireId(newEntitlements, value => newEntitlements.IntegrationId = value!, value => newEntitlements.AppId = value);
        var newInventory = new OfflineInventorySnapshot();
        CheckNewSnapshotWireId(newInventory, value => newInventory.IntegrationId = value!, value => newInventory.AppId = value);

        var message = Haiven.Sdk.Json.V0.ContractsJson.ReadChatMessage(codec.Parse(
            """{"id":"m1","channelId":"c1","content":null,"author":{"id":"u1","username":"u","displayName":"U","profileImageUrl":"p","avatarFrame":""},"addedLater":{"x":1}}"""),
            "payload");
        Check("a contract reads its members", message.Id == "m1" && message.ChannelId == "c1" && message.Author?.Username == "u");
        Check("a nullable member sent as null is null", message.Content is null);
        Check("an absent optional member stays unset", message.ParentMessageId is null);

        var submission = Haiven.Sdk.Json.V0.ContractsJson.ReadChatMessageSubmission(codec.Parse(
            """{"message":{"id":"m2","channelId":"c1","author":{"id":"u2","username":"local","displayName":"Local Player","profileImageUrl":null}},"moderationState":"allowed"}"""),
            "payload");
        Check("a chat submission accepts the API's nullable author profile image",
            submission.Message?.Author?.ProfileImageUrl is null);
        Check("a chat submission accepts an omitted optional author avatar frame",
            submission.Message?.Author?.AvatarFrame is null);

        var standardEmoji = """{"id":null,"name":"🦄","imageUrl":null}""";
        var presenceEmoji = Haiven.Sdk.Json.V0.ContractsJson.ReadPresenceStatusEmoji(codec.Parse(standardEmoji), "status.emoji");
        Check("a standard presence emoji accepts null id and imageUrl",
            presenceEmoji.Id is null && presenceEmoji.Name == "🦄" && presenceEmoji.ImageUrl is null);
        var friendEmoji = Haiven.Sdk.Json.V0.ContractsJson.ReadFriendRelationshipPresenceStatusEmoji(codec.Parse(standardEmoji), "presence.status.emoji");
        Check("a standard friend presence emoji accepts null id and imageUrl",
            friendEmoji.Id is null && friendEmoji.Name == "🦄" && friendEmoji.ImageUrl is null);
        var customEmoji = Haiven.Sdk.Json.V0.ContractsJson.ReadPresenceStatusEmoji(codec.Parse(
            """{"id":"00000000-0000-4000-8000-000000000001","name":"legend","imageUrl":"https://cdn.example/e.png"}"""),
            "status.emoji");
        Check("a custom presence emoji still reads id and imageUrl",
            customEmoji.Id == "00000000-0000-4000-8000-000000000001" && customEmoji.ImageUrl == "https://cdn.example/e.png");
        var standardNode = codec.Parse(HaivenJson.Serialize(presenceEmoji));
        Check("a standard presence emoji writes required nulls",
            standardNode.TryGetProperty("id", out var writtenId) && writtenId.Kind == HaivenJsonKind.Null
            && standardNode.TryGetProperty("name", out var writtenName) && writtenName.GetString() == "🦄"
            && standardNode.TryGetProperty("imageUrl", out var writtenImage) && writtenImage.Kind == HaivenJsonKind.Null);
        var friendNode = codec.Parse(HaivenJson.Serialize(friendEmoji));
        Check("a standard friend presence emoji writes required nulls",
            friendNode.TryGetProperty("id", out var friendId) && friendId.Kind == HaivenJsonKind.Null
            && friendNode.TryGetProperty("imageUrl", out var friendImage) && friendImage.Kind == HaivenJsonKind.Null);
        var omittedId = Catch(() => Haiven.Sdk.Json.V0.ContractsJson.ReadPresenceStatusEmoji(codec.Parse("""{"name":"🦄","imageUrl":null}"""), "status.emoji"));
        Check("a presence emoji without id is an error naming it",
            omittedId is HaivenJsonException && omittedId.Message.Contains("PresenceStatusEmoji.id: missing", StringComparison.Ordinal));
        var omittedImage = Catch(() => Haiven.Sdk.Json.V0.ContractsJson.ReadFriendRelationshipPresenceStatusEmoji(codec.Parse("""{"id":null,"name":"🦄"}"""), "presence.status.emoji"));
        Check("a friend emoji without imageUrl is an error naming it",
            omittedImage is HaivenJsonException && omittedImage.Message.Contains("FriendRelationshipPresenceStatusEmoji.imageUrl: missing", StringComparison.Ordinal));

        // The three chat emoji. A reaction's emoji is the shared Emoji: a standard
        // emoji sends id and imageUrl as null, and a custom emoji sets both. A
        // customEmoji entry names a <:name:id> token, so it is always a custom emoji
        // with both set (and the contract requires it), and only set values
        // are tested for it.
        var customEmojiText = """{"id":"00000000-0000-4000-8000-000000000001","name":"legend","imageUrl":"https://cdn.example/e.png"}""";
        var chatEmoji = new (string Name, bool Standard, Func<string, (string? Id, string Name, string? ImageUrl, object Value)> Read)[]
        {
            ("ChatMessageCustomEmojiItem", false, text =>
            {
                var e = Haiven.Sdk.Json.V0.ContractsJson.ReadChatMessageCustomEmojiItem(codec.Parse(text), "customEmoji[0]");
                return (e.Id, e.Name, e.ImageUrl, e);
            }),
            ("ChatMessageSubmissionMessageCustomEmojiItem", false, text =>
            {
                var e = Haiven.Sdk.Json.V0.ContractsJson.ReadChatMessageSubmissionMessageCustomEmojiItem(codec.Parse(text), "message.customEmoji[0]");
                return (e.Id, e.Name, e.ImageUrl, e);
            }),
            ("ChatMessageReactionEmoji", true, text =>
            {
                var e = Haiven.Sdk.Json.V0.ContractsJson.ReadChatMessageReactionEmoji(codec.Parse(text), "emoji");
                return (e.Id, e.Name, e.ImageUrl, e);
            }),
        };
        foreach (var (name, allowsStandard, read) in chatEmoji)
        {
            if (allowsStandard)
            {
                var standard = read(standardEmoji);
                Check($"a standard {name} reads null id and imageUrl",
                    standard.Id is null && standard.Name == "🦄" && standard.ImageUrl is null);
                var standardWritten = codec.Parse(HaivenJson.Serialize(standard.Value));
                Check($"a standard {name} writes required nulls",
                    standardWritten.TryGetProperty("id", out var chatId) && chatId.Kind == HaivenJsonKind.Null
                    && standardWritten.TryGetProperty("imageUrl", out var chatImage) && chatImage.Kind == HaivenJsonKind.Null);
            }
            var custom = read(customEmojiText);
            Check($"a custom {name} reads id and imageUrl",
                custom.Id == "00000000-0000-4000-8000-000000000001" && custom.Name == "legend" && custom.ImageUrl == "https://cdn.example/e.png");
            var customNode = codec.Parse(HaivenJson.Serialize(custom.Value));
            Check($"a custom {name} writes id and imageUrl",
                customNode.TryGetProperty("id", out var customId) && customId.GetString() == "00000000-0000-4000-8000-000000000001"
                && customNode.TryGetProperty("imageUrl", out var customImage) && customImage.GetString() == "https://cdn.example/e.png");
            var noId = Catch(() => read("""{"name":"legend","imageUrl":"https://cdn.example/e.png"}"""));
            Check($"a {name} without id is an error naming it",
                noId is HaivenJsonException && noId.Message.Contains($"{name}.id: missing", StringComparison.Ordinal));
        }
        var emojiList = $$"""[{{customEmojiText}},{"id":"00000000-0000-4000-8000-000000000002","name":"gg","imageUrl":"https://cdn.example/gg.png"}]""";
        var withEmoji = Haiven.Sdk.Json.V0.ContractsJson.ReadChatMessage(codec.Parse(
            $$"""{"id":"m3","channelId":"c1","customEmoji":{{emojiList}}}"""), "payload");
        Check("a chat message reads every custom emoji in its list",
            withEmoji.CustomEmoji is { Length: 2 } messageEmoji
            && messageEmoji[0].Id == "00000000-0000-4000-8000-000000000001"
            && messageEmoji[1].Id == "00000000-0000-4000-8000-000000000002" && messageEmoji[1].ImageUrl == "https://cdn.example/gg.png");
        var submittedEmoji = Haiven.Sdk.Json.V0.ContractsJson.ReadChatMessageSubmission(codec.Parse(
            $$"""{"message":{"id":"m4","channelId":"c1","customEmoji":{{emojiList}}},"moderationState":"allowed"}"""), "payload");
        Check("a chat submission reads every custom emoji in its list",
            submittedEmoji.Message?.CustomEmoji is { Length: 2 } submissionEmoji
            && submissionEmoji[0].ImageUrl == "https://cdn.example/e.png"
            && submissionEmoji[1].Id == "00000000-0000-4000-8000-000000000002");
        var reaction = Haiven.Sdk.Json.V0.ContractsJson.ReadChatMessageReaction(codec.Parse(
            $$"""{"channelId":"c1","messageId":"m3","emoji":{{standardEmoji}},"user":{"id":"u1","displayName":"U"},"added":true}"""), "payload");
        Check("a reaction with a standard emoji reads null id and imageUrl",
            reaction.Emoji is { Id: null, Name: "🦄", ImageUrl: null });

        var missing = Catch(() => Haiven.Sdk.Json.V0.ContractsJson.ReadChatMessage(codec.Parse("""{"id":"m1"}"""), "payload"));
        Check("a missing required member is an error naming it",
            missing is HaivenJsonException && missing.Message.Contains("ChatMessage.channelId: missing", StringComparison.Ordinal));
        Check("a wrong kind is an error naming the member",
            Catch(() => Haiven.Sdk.Json.V0.ContractsJson.ReadChatMessage(codec.Parse("""{"id":7,"channelId":"c1"}"""), "payload")) is HaivenJsonException wrong
            && wrong.Message.Contains("ChatMessage.id", StringComparison.Ordinal));
        Check("null where the property cannot hold it is an error",
            Throws<HaivenJsonException>(() => Haiven.Sdk.Json.V0.ContractsJson.ReadChatMessage(codec.Parse("""{"id":null,"channelId":"c1"}"""), "payload")));
        Check("an int member refuses a fraction",
            Throws<HaivenJsonException>(() => Haiven.Sdk.Json.V0.ContractsJson.ReadEntitlementsUpdated(codec.Parse("""{"projectionVersion":1.5}"""), "payload")));
        Check("and a value past 32 bits",
            Throws<HaivenJsonException>(() => Haiven.Sdk.Json.V0.ContractsJson.ReadEntitlementsUpdated(codec.Parse("""{"projectionVersion":4294967296}"""), "payload")));

        var session = Haiven.Sdk.Json.V0.ContractsJson.ReadSessionUpdated(codec.Parse(
            """{"sessionId":"00000000-0000-4000-8000-000000000001","state":"open","visibility":"private","maxMembers":4,"joinCode":"ABC123","metadata":{}}"""),
            "payload");
        Check("a join code string decodes", session.JoinCodeString == "ABC123");
        Check("the Preview 1 join code getter returns the parsed node",
            session.JoinCode is IHaivenJsonNode joinNode && joinNode.GetString() == "ABC123");
        var sessionJson = HaivenJson.Serialize(session, codec);
        Check("a join code is written as one string", sessionJson.Contains("\"joinCode\":\"ABC123\"", StringComparison.Ordinal));
        Check("the join code string property is not a wire field", !sessionJson.Contains("joinCodeString", StringComparison.Ordinal));
        var nullJoin = Haiven.Sdk.Json.V0.ContractsJson.ReadSessionUpdated(codec.Parse(
            """{"sessionId":"00000000-0000-4000-8000-000000000001","state":"open","visibility":"public","maxMembers":4,"joinCode":null,"metadata":{}}"""),
            "payload");
        Check("a null join code stays null on both accessors", nullJoin.JoinCode is null && nullJoin.JoinCodeString is null);
        Check("a null join code is written as JSON null",
            HaivenJson.Serialize(nullJoin, codec).Contains("\"joinCode\":null", StringComparison.Ordinal));
        var ice = Haiven.Sdk.Json.V0.ContractsJson.ReadP2pIceServersReply(codec.Parse(
            """{"relayPolicy":"auto","expiresAt":null,"refreshAfter":"2024-01-01T00:00:00Z","iceServers":[]}"""),
            "payload");
        Check("a refresh timestamp string decodes", ice.RefreshAfterString == "2024-01-01T00:00:00Z");
        Check("the Preview 1 refresh getter returns the parsed node",
            ice.RefreshAfter is IHaivenJsonNode refreshNode && refreshNode.GetString() == "2024-01-01T00:00:00Z");
        Check("the refresh string property is not a wire field",
            !HaivenJson.Serialize(ice, codec).Contains("refreshAfterString", StringComparison.Ordinal));
        var copied = Haiven.Sdk.Json.V0.ContractsJson.ReadSessionUpdated(codec.Parse(
            """{"sessionId":"00000000-0000-4000-8000-000000000001","state":"open","visibility":"public","maxMembers":4,"joinCode":null,"metadata":{}}"""),
            "payload");
        copied.JoinCode = session.JoinCode;
        Check("copying a join code node keeps its text", copied.JoinCodeString == "ABC123");
        Check("copying a join code node writes that text",
            HaivenJson.Serialize(copied, codec).Contains("\"joinCode\":\"ABC123\"", StringComparison.Ordinal));
        var copiedIce = Haiven.Sdk.Json.V0.ContractsJson.ReadP2pIceServersReply(codec.Parse(
            """{"relayPolicy":"auto","expiresAt":null,"refreshAfter":null,"iceServers":[]}"""),
            "payload");
        copiedIce.RefreshAfter = ice.RefreshAfter;
        Check("copying a refresh node keeps its text", copiedIce.RefreshAfterString == "2024-01-01T00:00:00Z");
        Check("copying a refresh node writes that text",
            HaivenJson.Serialize(copiedIce, codec).Contains("\"refreshAfter\":\"2024-01-01T00:00:00Z\"", StringComparison.Ordinal));
        Check("a direct session read still requires joinCode",
            Catch(() => Haiven.Sdk.Json.V0.ContractsJson.ReadSessionUpdated(codec.Parse(
                """{"sessionId":"00000000-0000-4000-8000-000000000001","state":"open","visibility":"public","maxMembers":4,"metadata":{}}"""),
                "payload")) is HaivenJsonException missingJoin
            && missingJoin.Message.Contains("SessionUpdated.joinCode: missing", StringComparison.Ordinal));

        var request = new ChatSendRequest { ChannelId = "c1", Content = "hi", ClientMessageId = null };
        var requestJson = HaivenJson.Serialize(request);
        var requestBack = Haiven.Sdk.Json.V0.ContractsJson.ReadChatSendRequest(codec.Parse(requestJson), "payload");
        Check("a contract round-trips", requestBack.ChannelId == "c1" && requestBack.Content == "hi");
        Check("a null member is omitted, not written as null", !requestJson.Contains("clientMessageId", StringComparison.Ordinal));

        var engine = new SetupManifestEnginesItem
        {
            Id = "unreal",
            Title = "Unreal",
            SdkTarget = "unreal",
            DefaultRedirect = null,
            ConfigFile = new SetupManifestEnginesItemConfigFile
            {
                Path = "Config/Haiven.ini",
                Format = "ini",
                Section = "Haiven",
            },
            Install = new SetupManifestEnginesItemInstall { Recommended = "plugin" },
            Steps = Array.Empty<SetupManifestEnginesItemStepsItem>(),
        };
        var engineJson = HaivenJson.Serialize(engine, codec);
        Check("a required null redirect is written",
            engineJson.Contains("\"default_redirect\":null", StringComparison.Ordinal));
        var engineBack = Haiven.Sdk.Json.V0.ContractsJson.ReadSetupManifestEnginesItem(codec.Parse(engineJson), "payload");
        Check("a required null redirect reads back", engineBack.DefaultRedirect is null);
        var unsetMetadata = new SessionUpdated
        {
            SessionId = "00000000-0000-4000-8000-000000000001",
            State = "open",
            Visibility = "public",
            MaxMembers = 4,
        };
        Check("an unset metadata is not written as null",
            Catch(() => HaivenJson.Serialize(unsetMetadata, codec)) is HaivenJsonException unsetMetadataError
            && unsetMetadataError.Message.Contains("SessionUpdated.metadata: expected an object", StringComparison.Ordinal));
        Check("a null metadata payload is an error",
            Catch(() => Haiven.Sdk.Json.V0.ContractsJson.ReadSessionUpdated(codec.Parse(
                """{"sessionId":"00000000-0000-4000-8000-000000000001","state":"open","visibility":"public","maxMembers":4,"joinCode":null,"metadata":null}"""),
                "payload")) is HaivenJsonException nullMetadata
            && nullMetadata.Message.Contains("SessionUpdated.metadata: expected an object", StringComparison.Ordinal));
        var falseMetadata = new SessionUpdated
        {
            SessionId = "00000000-0000-4000-8000-000000000001",
            State = "open",
            Visibility = "public",
            MaxMembers = 4,
            Metadata = false,
        };
        Check("a boolean metadata is not written",
            Catch(() => HaivenJson.Serialize(falseMetadata, codec)) is HaivenJsonException falseMetadataError
            && falseMetadataError.Message.Contains("SessionUpdated.metadata: expected an object", StringComparison.Ordinal));
        var dictionaryMetadata = new SessionUpdated
        {
            SessionId = "00000000-0000-4000-8000-000000000001",
            State = "open",
            Visibility = "public",
            MaxMembers = 4,
            Metadata = new Dictionary<string, string> { ["name"] = "Room" },
        };
        Check("a dictionary metadata is written as an object",
            HaivenJson.Serialize(dictionaryMetadata, codec).Contains("\"metadata\":{\"name\":\"Room\"}", StringComparison.Ordinal));
        var falseSummary = new ContentSafetyInput
        {
            SignalType = "chat-message",
            SubjectRef = "message:1",
            FusedSeverity = "high",
            FusedConfidence = 0.5,
            PolicyRuntimeSummary = false,
        };
        Check("a boolean policy summary is not written",
            Catch(() => HaivenJson.Serialize(falseSummary, codec)) is HaivenJsonException falseSummaryError
            && falseSummaryError.Message.Contains(
                "ContentSafetyInput.policy_runtime_summary: expected an object", StringComparison.Ordinal));
        Check("a direct content-safety read still requires fused severity",
            Catch(() => Haiven.Sdk.Json.V0.ContractsJson.ReadContentSafetyInput(codec.Parse(
                """{"signal_type":"chat-message","subject_ref":"message:1","fused_confidence":0.5,"policy_runtime_summary":{}}"""),
                "payload")) is HaivenJsonException missingSeverity
            && missingSeverity.Message.Contains("ContentSafetyInput.fused_severity: missing", StringComparison.Ordinal));

        var reply = Haiven.Sdk.Json.V0.ContractsJson.ReadWsServerReply(codec.Parse("""{"type":"pong","requestId":"r"}"""), "reply");
        Check("an absent presence discriminant stays absent", reply.Success is null);

        // --- WsApi.Decode<T>: named at run time --------------------------------
        var frame = ServerFrame.Parse("""{"type":"notifications.list","requestId":"r","success":true,"payload":[{"id":"n1","userId":"u","kind":"k","variety":"v","title":"t","body":"b","data":"{}","isRead":false,"createdAt":"c","updatedAt":"u"}]}""");
        Check("an array-rooted contract decodes by type", WsApi.Decode<List<NotificationListItem>>(frame)?.Single().Id == "n1");
        Check("and through its generated reader", WsApi.DecodeNotificationsListReply(frame)?.Single().IsRead == false);
        Check("a scalar decodes by type", WsApi.Decode<string>(ServerFrame.Parse("""{"type":"x","payload":"c1"}""")) == "c1");
        Check("the node itself decodes by type", WsApi.Decode<IHaivenJsonNode>(frame)?.Kind == HaivenJsonKind.Array);
        Check("a frame without a payload decodes to default", WsApi.Decode<ChatMessage>(ServerFrame.Parse("""{"type":"x"}""")) is null);

        var gamePayload = ServerFrame.Parse("""{"type":"game.state","payload":{"score":3,"name":"p"}}""");
        if (reflective)
        {
            Check("the System.Text.Json codec reads a game's own type reflectively",
                WsApi.Decode<GameState>(gamePayload) is { Score: 3, Name: "p" });
            var nestedUpdate = WsApi.Decode<SessionEnvelope>(ServerFrame.Parse(
                """{"type":"game.state","payload":{"update":{"sessionId":"00000000-0000-4000-8000-000000000001","state":"open","visibility":"private","maxMembers":4,"joinCode":"ABC123","metadata":{}}}}"""));
            Check("a nested session update keeps its join code", nestedUpdate?.Update?.JoinCodeString == "ABC123");
            Check("a nested session update keeps the Preview 1 node", nestedUpdate?.Update?.JoinCode is IHaivenJsonNode);
            var sentNested = Send(new SessionEnvelope { Update = session });
            Check("a nested session update is sent without the string property",
                sentNested is string nestedJson
                && nestedJson.Contains("\"joinCode\":\"ABC123\"", StringComparison.Ordinal)
                && !nestedJson.Contains("joinCodeString", StringComparison.Ordinal));
            var nestedIce = WsApi.Decode<IceEnvelope>(ServerFrame.Parse(
                """{"type":"game.state","payload":{"reply":{"relayPolicy":"auto","expiresAt":null,"refreshAfter":"2024-01-01T00:00:00Z","iceServers":[]}}}"""));
            Check("a nested ice reply keeps its refresh timestamp", nestedIce?.Reply?.RefreshAfterString == "2024-01-01T00:00:00Z");
            Check("a nested ice reply keeps the Preview 1 node", nestedIce?.Reply?.RefreshAfter is IHaivenJsonNode);
            var sentIce = Send(new IceEnvelope { Reply = ice });
            Check("a nested ice reply is sent without the string property",
                sentIce is string iceJson
                && iceJson.Contains("\"refreshAfter\":\"2024-01-01T00:00:00Z\"", StringComparison.Ordinal)
                && !iceJson.Contains("refreshAfterString", StringComparison.Ordinal));
            var omittedJoin = WsApi.Decode<SessionEnvelope>(ServerFrame.Parse(
                """{"type":"game.state","payload":{"update":{"sessionId":"00000000-0000-4000-8000-000000000001","state":"open","visibility":"public","maxMembers":4,"metadata":{}}}}"""));
            Check("a nested public session may omit joinCode",
                omittedJoin?.Update is { } omittedSession && omittedSession.JoinCode is null && omittedSession.JoinCodeString is null);
            var omittedIce = WsApi.Decode<IceEnvelope>(ServerFrame.Parse(
                """{"type":"game.state","payload":{"reply":{"relayPolicy":"auto","iceServers":[]}}}"""));
            Check("a nested STUN reply may omit expiresAt and refreshAfter",
                omittedIce?.Reply is { } omittedReply
                && omittedReply.ExpiresAt is null
                && omittedReply.RefreshAfter is null
                && omittedReply.RefreshAfterString is null);
            var nestedSafety = new SafetyEnvelope
            {
                Input = new ContentSafetyInput
                {
                    SignalType = "chat-message",
                    SubjectRef = "message:1",
                    FusedSeverity = "high",
                    FusedConfidence = 0.5,
                    PolicyRuntimeSummary = false,
                },
            };
            Check("a nested boolean policy summary is not written",
                Catch(() => HaivenJson.Serialize(nestedSafety, SystemTextJsonCodec.Instance)) is Exception nestedSafetyError
                && Mentions(nestedSafetyError, "ContentSafetyInput.policy_runtime_summary: expected an object"));
            nestedSafety.Input!.PolicyRuntimeSummary = new Dictionary<string, string> { ["level"] = "low" };
            var nestedSafetyJson = HaivenJson.Serialize(nestedSafety, SystemTextJsonCodec.Instance);
            Check("a nested policy summary is written by the generated writer",
                nestedSafetyJson.Contains("\"policy_runtime_summary\":{\"level\":\"low\"}", StringComparison.Ordinal)
                && !nestedSafetyJson.Contains("policyRuntimeSummary", StringComparison.Ordinal));
            var legacySafety = WsApi.Decode<SafetyEnvelope>(ServerFrame.Parse(
                """{"type":"game.state","payload":{"input":{"signalType":"chat-message","subjectRef":"message:1","fusedSeverity":"high","fusedConfidence":0.5,"policyRuntimeSummary":{}}}}"""));
            Check("a nested Preview 1 content-safety input keeps its signal type",
                legacySafety?.Input?.SignalType == "chat-message"
                && legacySafety.Input.SubjectRef == "message:1"
                && legacySafety.Input.FusedConfidence == 0.5
                && legacySafety.Input.PolicyRuntimeSummary is IHaivenJsonNode summaryNode
                && summaryNode.Kind == HaivenJsonKind.Object);
            var omittedSeverity = WsApi.Decode<SafetyEnvelope>(ServerFrame.Parse(
                """{"type":"game.state","payload":{"input":{"signalType":"chat-message","subjectRef":"message:1","fusedConfidence":0.5,"policyRuntimeSummary":{}}}}"""));
            Check("a nested Preview 1 content-safety input restores an omitted fused severity",
                omittedSeverity?.Input is { } omittedInput && omittedInput.FusedSeverity is null);
            var emptySummary = new SafetyEnvelope
            {
                Input = new ContentSafetyInput
                {
                    SignalType = "chat-message",
                    SubjectRef = "message:1",
                    FusedSeverity = "high",
                    FusedConfidence = 0.5,
                    PolicyRuntimeSummary = new JsonObject(),
                },
            };
            var emptySummaryJson = HaivenJson.Serialize(emptySummary, SystemTextJsonCodec.Instance);
            Check("a nested empty JsonObject policy summary is written as an object",
                emptySummaryJson.Contains("\"policy_runtime_summary\":{}", StringComparison.Ordinal));
            var canonicalSeverity = Catch(() => WsApi.Decode<SafetyEnvelope>(ServerFrame.Parse(
                """{"type":"game.state","payload":{"input":{"signal_type":"chat-message","subject_ref":"message:1","fused_confidence":0.5,"policy_runtime_summary":{}}}}""")));
            Check("a nested canonical content-safety input still requires fused severity",
                canonicalSeverity is HaivenJsonException
                && Mentions(canonicalSeverity, "ContentSafetyInput.fused_severity: missing"));
            var storedInput = new ContentSafetyInput
            {
                SignalType = "chat-message",
                SubjectRef = "message:1",
                FusedSeverity = "high",
                FusedConfidence = 0.5,
                PolicyRuntimeSummary = new JsonObject(),
            };
            var stored = new JsonObject { ["input"] = JsonValue.Create(storedInput) };
            var storedJson = HaivenJson.Serialize(stored, SystemTextJsonCodec.Instance);
            Check("a contract stored in a JsonObject keeps the generated names",
                storedJson.Contains("\"signal_type\":\"chat-message\"", StringComparison.Ordinal)
                && !storedJson.Contains("SignalType", StringComparison.Ordinal));
            Check("and that output reads back",
                SystemTextJsonCodec.Instance.Parse(storedJson).TryGetProperty("input", out var storedNode)
                && Haiven.Sdk.Json.V0.ContractsJson.ReadContentSafetyInput(storedNode, "input").SubjectRef == "message:1");
            var copiedEmpty = BuiltInJsonCodec.Instance.Write(writer =>
                HaivenJsonWrite.Value(writer, new JsonObject(), SystemTextJsonCodec.Instance));
            Check("an empty JsonObject copied to the built-in writer stays an object", copiedEmpty == "{}");
            var copiedSummary = BuiltInJsonCodec.Instance.Write(writer =>
                HaivenJsonWrite.Value(writer, new JsonObject { ["level"] = "low" }, SystemTextJsonCodec.Instance));
            Check("a populated JsonObject copied to the built-in writer stays an object",
                copiedSummary == "{\"level\":\"low\"}");
            var resolver = new DefaultJsonTypeInfoResolver();
            resolver.Modifiers.Add(static info =>
            {
                if (info.Type != typeof(GameState)) return;
                foreach (var property in info.Properties)
                {
                    if (property.Name == "Score") property.Name = "points";
                }
            });
            var namedOptions = new JsonSerializerOptions { TypeInfoResolver = resolver };
            var namedInfo = (JsonTypeInfo<GameState>)namedOptions.GetTypeInfo(typeof(GameState));
            var namedObject = new JsonObject
            {
                ["payload"] = JsonValue.Create(new GameState { Score = 4, Name = "q" }, namedInfo),
            };
            var namedJson = HaivenJson.Serialize(namedObject, SystemTextJsonCodec.Instance);
            Check("a JsonObject keeps a caller-supplied property name",
                namedJson.Contains("\"points\":4", StringComparison.Ordinal)
                && !namedJson.Contains("\"score\"", StringComparison.Ordinal)
                && !namedJson.Contains("\"Score\"", StringComparison.Ordinal));
            var namedCopy = BuiltInJsonCodec.Instance.Write(writer =>
                HaivenJsonWrite.Value(writer, namedObject, SystemTextJsonCodec.Instance));
            Check("a caller-supplied property name survives a copy to another writer",
                namedCopy.Contains("\"points\":4", StringComparison.Ordinal)
                && !namedCopy.Contains("\"score\"", StringComparison.Ordinal));
            var namedListInfo = (JsonTypeInfo<GameState[]>)namedOptions.GetTypeInfo(typeof(GameState[]));
            var namedList = new JsonObject
            {
                ["items"] = JsonValue.Create(new[] { new GameState { Score = 4, Name = "q" } }, namedListInfo),
            };
            var namedListJson = HaivenJson.Serialize(namedList, SystemTextJsonCodec.Instance);
            Check("a caller-supplied property name survives inside a collection",
                namedListJson.Contains("\"points\":4", StringComparison.Ordinal)
                && !namedListJson.Contains("\"score\"", StringComparison.Ordinal)
                && !namedListJson.Contains("\"Score\"", StringComparison.Ordinal));
            var keyOptions = new JsonSerializerOptions
            {
                DictionaryKeyPolicy = JsonNamingPolicy.CamelCase,
                TypeInfoResolver = new DefaultJsonTypeInfoResolver(),
            };
            var scoreInfo = (JsonTypeInfo<Dictionary<string, JsonNode>>)keyOptions.GetTypeInfo(typeof(Dictionary<string, JsonNode>));
            var scoreMap = new Dictionary<string, JsonNode> { ["PlayerScore"] = JsonValue.Create(4) };
            var scoreJson = HaivenJson.Serialize(
                new JsonObject { ["rows"] = JsonValue.Create(scoreMap, scoreInfo) },
                SystemTextJsonCodec.Instance);
            Check("a dictionary of JSON numbers keeps the caller's key policy",
                scoreJson.Contains("\"playerScore\":4", StringComparison.Ordinal)
                && !scoreJson.Contains("PlayerScore", StringComparison.Ordinal));
            var plainInfo = (JsonTypeInfo<Dictionary<string, JsonObject>>)keyOptions.GetTypeInfo(typeof(Dictionary<string, JsonObject>));
            var plainMap = new Dictionary<string, JsonObject>
            {
                ["PlayerScore"] = new JsonObject(),
                ["Level"] = new JsonObject { ["value"] = 4 },
            };
            var plainJson = HaivenJson.Serialize(
                new JsonObject { ["rows"] = JsonValue.Create(plainMap, plainInfo) },
                SystemTextJsonCodec.Instance);
            Check("a dictionary of plain JSON objects keeps the caller's key policy",
                plainJson.Contains("\"playerScore\":{}", StringComparison.Ordinal)
                && plainJson.Contains("\"level\":{\"value\":4}", StringComparison.Ordinal)
                && !plainJson.Contains("PlayerScore", StringComparison.Ordinal)
                && !plainJson.Contains("Level", StringComparison.Ordinal));
            var when = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);
            var datedMap = new Dictionary<string, JsonNode> { ["PlayerScore"] = JsonValue.Create(when) };
            var datedJson = HaivenJson.Serialize(
                new JsonObject { ["rows"] = JsonValue.Create(datedMap, scoreInfo) },
                SystemTextJsonCodec.Instance);
            Check("a dictionary of timestamps keeps the caller's key policy",
                datedJson.Contains("\"playerScore\":", StringComparison.Ordinal)
                && !datedJson.Contains("PlayerScore", StringComparison.Ordinal));
            var idMap = new Dictionary<string, JsonNode>
            {
                ["PlayerScore"] = JsonValue.Create(Guid.Parse("11111111-1111-1111-1111-111111111111")),
            };
            var idJson = HaivenJson.Serialize(
                new JsonObject { ["rows"] = JsonValue.Create(idMap, scoreInfo) },
                SystemTextJsonCodec.Instance);
            Check("a dictionary of ids keeps the caller's key policy",
                idJson.Contains("\"playerScore\":", StringComparison.Ordinal)
                && !idJson.Contains("PlayerScore", StringComparison.Ordinal));
            var stampedMap = new Dictionary<string, JsonObject>
            {
                ["PlayerScore"] = new JsonObject { ["updatedAt"] = JsonValue.Create(when) },
            };
            var stampedJson = HaivenJson.Serialize(
                new JsonObject { ["rows"] = JsonValue.Create(stampedMap, plainInfo) },
                SystemTextJsonCodec.Instance);
            Check("a plain object with a timestamp keeps the caller's key policy",
                stampedJson.Contains("\"playerScore\":", StringComparison.Ordinal)
                && stampedJson.Contains("updatedAt", StringComparison.Ordinal)
                && !stampedJson.Contains("PlayerScore", StringComparison.Ordinal));
            var nestedScore = new JsonObject
            {
                ["items"] = JsonValue.Create(new JsonNode[]
                {
                    JsonValue.Create(new Dictionary<string, JsonNode> { ["PlayerScore"] = JsonValue.Create(4) }, scoreInfo)!,
                }),
            };
            var nestedScoreJson = HaivenJson.Serialize(nestedScore, SystemTextJsonCodec.Instance);
            Check("a stored array keeps a child dictionary key policy",
                nestedScoreJson.Contains("\"playerScore\":4", StringComparison.Ordinal)
                && !nestedScoreJson.Contains("PlayerScore", StringComparison.Ordinal));
            var fourOptions = new JsonSerializerOptions
            {
                TypeInfoResolver = new DefaultJsonTypeInfoResolver(),
                Converters = { new WordNumberConverter() },
            };
            var fourInfo = (JsonTypeInfo<int>)fourOptions.GetTypeInfo(typeof(int));
            var fourJson = HaivenJson.Serialize(
                new JsonObject { ["items"] = JsonValue.Create(new JsonNode[] { JsonValue.Create(4, fourInfo)! }) },
                SystemTextJsonCodec.Instance);
            Check("a stored array keeps a scalar converter",
                fourJson.Contains("\"four\"", StringComparison.Ordinal)
                && !fourJson.Contains("[4]", StringComparison.Ordinal));
            var dateOptions = new JsonSerializerOptions
            {
                TypeInfoResolver = new DefaultJsonTypeInfoResolver(),
                Converters = { new FixedDateConverter() },
            };
            var dateInfo = (JsonTypeInfo<DateTime>)dateOptions.GetTypeInfo(typeof(DateTime));
            var customDateJson = HaivenJson.Serialize(
                new JsonObject { ["items"] = JsonValue.Create(new JsonNode[] { JsonValue.Create(when, dateInfo)! }) },
                SystemTextJsonCodec.Instance);
            Check("a stored array keeps a timestamp converter",
                customDateJson.Contains("custom-date", StringComparison.Ordinal));
            var writableJson = HaivenJson.Serialize(
                new JsonObject { ["items"] = JsonValue.Create(new object[] { JsonValue.Create(4), new SelfWriting() }) },
                SystemTextJsonCodec.Instance);
            Check("a stored array writes an IHaivenJsonWritable",
                writableJson.Contains("\"self\":true", StringComparison.Ordinal)
                && !writableJson.Contains("{}", StringComparison.Ordinal));
            var parsedItems = HaivenJson.Serialize(
                new JsonObject { ["items"] = JsonValue.Create(new object[] { codec.Parse("{\"k\":1}") }) },
                SystemTextJsonCodec.Instance);
            Check("a stored array writes a parsed node as JSON",
                parsedItems.Contains("\"k\":1", StringComparison.Ordinal)
                && !parsedItems.Contains("Element", StringComparison.Ordinal)
                && !parsedItems.Contains("Kind", StringComparison.Ordinal));
            var intInfo = (JsonTypeInfo<Dictionary<string, int>>)keyOptions.GetTypeInfo(typeof(Dictionary<string, int>));
            var intMap = new Dictionary<string, int> { ["PlayerScore"] = 4 };
            var intJson = HaivenJson.Serialize(
                new JsonObject { ["rows"] = JsonValue.Create(intMap, intInfo) },
                SystemTextJsonCodec.Instance);
            Check("a dictionary of ints keeps the caller's key policy",
                intJson.Contains("\"playerScore\":4", StringComparison.Ordinal)
                && !intJson.Contains("PlayerScore", StringComparison.Ordinal));
            var stringInfo = (JsonTypeInfo<Dictionary<string, string>>)keyOptions.GetTypeInfo(typeof(Dictionary<string, string>));
            var stringMap = new Dictionary<string, string> { ["PlayerScore"] = "four" };
            var stringJson = HaivenJson.Serialize(
                new JsonObject { ["rows"] = JsonValue.Create(stringMap, stringInfo) },
                SystemTextJsonCodec.Instance);
            Check("a dictionary of strings keeps the caller's key policy",
                stringJson.Contains("\"playerScore\":\"four\"", StringComparison.Ordinal)
                && !stringJson.Contains("PlayerScore", StringComparison.Ordinal));
            var enumMap = new Dictionary<string, JsonNode> { ["PlayerScore"] = JsonValue.Create(DayOfWeek.Monday)! };
            var enumJson = HaivenJson.Serialize(
                new JsonObject { ["rows"] = JsonValue.Create(enumMap, scoreInfo) },
                SystemTextJsonCodec.Instance);
            Check("a dictionary of enums keeps the caller's key policy",
                enumJson.Contains("\"playerScore\":1", StringComparison.Ordinal)
                && !enumJson.Contains("PlayerScore", StringComparison.Ordinal));
            var byteMap = new Dictionary<string, JsonNode> { ["PlayerScore"] = JsonValue.Create(new byte[] { 1, 2 })! };
            var byteJson = HaivenJson.Serialize(
                new JsonObject { ["rows"] = JsonValue.Create(byteMap, scoreInfo) },
                SystemTextJsonCodec.Instance);
            Check("a dictionary of byte arrays keeps the caller's key policy",
                byteJson.Contains("\"playerScore\":\"AQI=\"", StringComparison.Ordinal)
                && !byteJson.Contains("PlayerScore", StringComparison.Ordinal));
            var dateOnlyMap = new Dictionary<string, JsonNode>
            {
                ["PlayerScore"] = JsonValue.Create(new DateOnly(2026, 12, 1))!,
            };
            var dateOnlyJson = HaivenJson.Serialize(
                new JsonObject { ["rows"] = JsonValue.Create(dateOnlyMap, scoreInfo) },
                SystemTextJsonCodec.Instance);
            Check("a dictionary of dates keeps the caller's key policy",
                dateOnlyJson.Contains("\"playerScore\":\"2026-12-01\"", StringComparison.Ordinal)
                && !dateOnlyJson.Contains("PlayerScore", StringComparison.Ordinal));
            var timeOnlyMap = new Dictionary<string, JsonNode>
            {
                ["PlayerScore"] = JsonValue.Create(new TimeOnly(12, 0))!,
            };
            var timeOnlyJson = HaivenJson.Serialize(
                new JsonObject { ["rows"] = JsonValue.Create(timeOnlyMap, scoreInfo) },
                SystemTextJsonCodec.Instance);
            Check("a dictionary of times keeps the caller's key policy",
                timeOnlyJson.Contains("\"playerScore\":\"12:00:00\"", StringComparison.Ordinal)
                && !timeOnlyJson.Contains("PlayerScore", StringComparison.Ordinal));
            var enumOptions = new JsonSerializerOptions
            {
                TypeInfoResolver = new DefaultJsonTypeInfoResolver(),
                Converters = { new WordEnumConverter() },
            };
            var enumWordInfo = (JsonTypeInfo<DayOfWeek>)enumOptions.GetTypeInfo(typeof(DayOfWeek));
            var enumWordJson = HaivenJson.Serialize(
                new JsonObject { ["items"] = JsonValue.Create(new JsonNode[] { JsonValue.Create(DayOfWeek.Monday, enumWordInfo)! }) },
                SystemTextJsonCodec.Instance);
            Check("a stored array keeps an enum converter",
                enumWordJson.Contains("monday-word", StringComparison.Ordinal));
            var selfListJson = HaivenJson.Serialize(
                new JsonObject { ["items"] = JsonValue.Create(new object[] { new SelfList { 1 } }) },
                SystemTextJsonCodec.Instance);
            Check("a stored array calls WriteJson on a list",
                selfListJson.Contains("\"self\":true", StringComparison.Ordinal)
                && !selfListJson.Contains("[1]", StringComparison.Ordinal));
            var selfMapJson = HaivenJson.Serialize(
                new JsonObject { ["items"] = JsonValue.Create(new object[] { new SelfMap { ["a"] = 1 } }) },
                SystemTextJsonCodec.Instance);
            Check("a stored array calls WriteJson on a dictionary",
                selfMapJson.Contains("\"self\":true", StringComparison.Ordinal)
                && !selfMapJson.Contains("\"a\"", StringComparison.Ordinal));
            var directWriterJson = HaivenJson.Serialize(
                new JsonObject { ["item"] = JsonValue.Create(new SelfWriting()) },
                SystemTextJsonCodec.Instance);
            Check("a stored writer is not reflected",
                directWriterJson.Contains("\"self\":true", StringComparison.Ordinal)
                && !directWriterJson.Contains("{}", StringComparison.Ordinal));
            var directParsedJson = HaivenJson.Serialize(
                new JsonObject { ["item"] = JsonValue.Create(codec.Parse("{\"k\":1}")) },
                SystemTextJsonCodec.Instance);
            Check("a stored parsed node is not reflected",
                directParsedJson.Contains("\"k\":1", StringComparison.Ordinal)
                && !directParsedJson.Contains("Element", StringComparison.Ordinal));
            var decimalWriterJson = HaivenJson.Serialize(
                new JsonObject { ["items"] = JsonValue.Create(new object[] { 1.5m, new SelfWriting() }) },
                SystemTextJsonCodec.Instance);
            Check("a stored array of a decimal keeps a writer",
                decimalWriterJson.Contains("\"self\":true", StringComparison.Ordinal)
                && !decimalWriterJson.Contains("{}", StringComparison.Ordinal));
            var dateWriterJson = HaivenJson.Serialize(
                new JsonObject { ["items"] = JsonValue.Create(new object[] { when, new SelfWriting() }) },
                SystemTextJsonCodec.Instance);
            Check("a stored array of a timestamp keeps a writer",
                dateWriterJson.Contains("\"self\":true", StringComparison.Ordinal)
                && !dateWriterJson.Contains("{}", StringComparison.Ordinal));
            var guidParsedJson = HaivenJson.Serialize(
                new JsonObject { ["items"] = JsonValue.Create(new object[] { Guid.Empty, codec.Parse("{\"k\":1}") }) },
                SystemTextJsonCodec.Instance);
            Check("a stored array of an id keeps a parsed node",
                guidParsedJson.Contains("\"k\":1", StringComparison.Ordinal)
                && !guidParsedJson.Contains("Element", StringComparison.Ordinal));
            var mixedInfo = (JsonTypeInfo<Dictionary<string, object>>)keyOptions.GetTypeInfo(typeof(Dictionary<string, object>));
            var mixedMap = new Dictionary<string, object>
            {
                ["PlayerScore"] = 1.5m,
                ["Payload"] = new SelfWriting(),
            };
            var mixedJson = HaivenJson.Serialize(
                new JsonObject { ["rows"] = JsonValue.Create(mixedMap, mixedInfo) },
                SystemTextJsonCodec.Instance);
            Check("a writable value keeps the dictionary key policy",
                mixedJson.Contains("\"playerScore\":1.5", StringComparison.Ordinal)
                && mixedJson.Contains("\"payload\":{\"self\":true}", StringComparison.Ordinal)
                && !mixedJson.Contains("PlayerScore", StringComparison.Ordinal)
                && !mixedJson.Contains("Payload", StringComparison.Ordinal));
            var enumArrayOptions = new JsonSerializerOptions
            {
                TypeInfoResolver = new DefaultJsonTypeInfoResolver(),
                Converters = { new JsonStringEnumConverter() },
            };
            var enumArrayInfo = (JsonTypeInfo<object[]>)enumArrayOptions.GetTypeInfo(typeof(object[]));
            var enumArrayJson = HaivenJson.Serialize(
                new JsonObject
                {
                    ["items"] = JsonValue.Create(new object[] { DayOfWeek.Monday, new SelfWriting() }, enumArrayInfo),
                },
                SystemTextJsonCodec.Instance);
            Check("a writable element keeps a sibling enum converter",
                enumArrayJson.Contains("\"Monday\"", StringComparison.Ordinal)
                && enumArrayJson.Contains("\"self\":true", StringComparison.Ordinal)
                && !enumArrayJson.Contains("[1,", StringComparison.Ordinal)
                && !enumArrayJson.Contains(",1]", StringComparison.Ordinal));
            var emptyMapJson = HaivenJson.Serialize(
                new JsonObject
                {
                    ["items"] = JsonValue.Create(
                        new object[] { new Dictionary<string, int>(), new SelfWriting() },
                        enumArrayInfo),
                },
                SystemTextJsonCodec.Instance);
            Check("an empty dictionary beside a writer stays an object",
                emptyMapJson.Contains("[{}", StringComparison.Ordinal)
                && emptyMapJson.Contains("{\"self\":true}", StringComparison.Ordinal)
                && !emptyMapJson.Contains("[]", StringComparison.Ordinal));
            var nestedEnumJson = HaivenJson.Serialize(
                new JsonObject
                {
                    ["items"] = JsonValue.Create(new object[]
                    {
                        new Dictionary<string, DayOfWeek> { ["Day"] = DayOfWeek.Monday },
                        new SelfWriting(),
                    }, enumArrayInfo),
                },
                SystemTextJsonCodec.Instance);
            Check("a nested dictionary keeps the collection enum converter",
                nestedEnumJson.Contains("\"Day\":\"Monday\"", StringComparison.Ordinal)
                && nestedEnumJson.Contains("{\"self\":true}", StringComparison.Ordinal)
                && !nestedEnumJson.Contains("\"Day\":1", StringComparison.Ordinal));
            var wordOptions = new JsonSerializerOptions
            {
                TypeInfoResolver = new DefaultJsonTypeInfoResolver(),
                Converters = { new WordNumberConverter() },
            };
            var wordArrayInfo = (JsonTypeInfo<object[]>)wordOptions.GetTypeInfo(typeof(object[]));
            var nestedCountJson = HaivenJson.Serialize(
                new JsonObject
                {
                    ["items"] = JsonValue.Create(new object[]
                    {
                        new Dictionary<string, int> { ["Count"] = 4 },
                        new SelfWriting(),
                    }, wordArrayInfo),
                },
                SystemTextJsonCodec.Instance);
            Check("a nested dictionary keeps the collection number converter",
                nestedCountJson.Contains("\"Count\":\"four\"", StringComparison.Ordinal)
                && nestedCountJson.Contains("{\"self\":true}", StringComparison.Ordinal)
                && !nestedCountJson.Contains("\"Count\":4", StringComparison.Ordinal));
            var objectOptions = new JsonSerializerOptions
            {
                TypeInfoResolver = new DefaultJsonTypeInfoResolver(),
                Converters = { new BoxedIntAsObjectConverter() },
            };
            var mapArrayInfo = (JsonTypeInfo<Dictionary<string, int>[]>)objectOptions.GetTypeInfo(typeof(Dictionary<string, int>[]));
            var storedMaps = new Dictionary<string, int>[]
            {
                new Dictionary<string, int> { ["Count"] = 4 },
                new SelfMap { ["a"] = 1 },
            };
            var objectMapJson = HaivenJson.Serialize(
                new JsonObject { ["items"] = JsonValue.Create(storedMaps, mapArrayInfo) },
                SystemTextJsonCodec.Instance);
            Check("a nested int dictionary ignores an object converter",
                objectMapJson.Contains("\"Count\":4", StringComparison.Ordinal)
                && objectMapJson.Contains("{\"self\":true}", StringComparison.Ordinal)
                && !objectMapJson.Contains("boxed", StringComparison.Ordinal)
                && !objectMapJson.Contains("\"a\":1", StringComparison.Ordinal));
            var listInfo = (JsonTypeInfo<object[]>)objectOptions.GetTypeInfo(typeof(object[]));
            var objectListJson = HaivenJson.Serialize(
                new JsonObject
                {
                    ["items"] = JsonValue.Create(new object[] { new List<int> { 4 }, new SelfWriting() }, listInfo),
                },
                SystemTextJsonCodec.Instance);
            Check("a nested int list ignores an object converter",
                objectListJson.Contains("[4]", StringComparison.Ordinal)
                && objectListJson.Contains("{\"self\":true}", StringComparison.Ordinal)
                && !objectListJson.Contains("boxed", StringComparison.Ordinal));
            var nestedEnumListJson = HaivenJson.Serialize(
                new JsonObject
                {
                    ["items"] = JsonValue.Create(
                        new object[] { new DayOfWeek[] { DayOfWeek.Monday }, new SelfWriting() },
                        enumArrayInfo),
                },
                SystemTextJsonCodec.Instance);
            Check("a nested enum array keeps its converter beside a writer",
                nestedEnumListJson.Contains("\"Monday\"", StringComparison.Ordinal)
                && nestedEnumListJson.Contains("{\"self\":true}", StringComparison.Ordinal)
                && !nestedEnumListJson.Contains("[1]", StringComparison.Ordinal));
            var nestedBodyMap = new Dictionary<string, JsonObject>
            {
                ["LegalBody"] = new JsonObject
                {
                    ["body"] = JsonValue.Create(new Haiven.Sdk.Rest.AcceptRequest { Type = "terms" }),
                },
            };
            var nestedBodyJson = HaivenJson.Serialize(
                new JsonObject { ["rows"] = JsonValue.Create(nestedBodyMap, plainInfo) },
                SystemTextJsonCodec.Instance);
            Check("a generated model inside a stored JSON object keeps its names",
                nestedBodyJson.Contains("\"type\":\"terms\"", StringComparison.Ordinal)
                && !nestedBodyJson.Contains("\"Type\"", StringComparison.Ordinal)
                && !nestedBodyJson.Contains("Version", StringComparison.Ordinal));
            var nestedNamed = new JsonObject
            {
                ["items"] = JsonValue.Create(new[]
                {
                    new JsonObject
                    {
                        ["payload"] = JsonValue.Create(new GameState { Score = 4, Name = "q" }, namedInfo),
                    },
                }),
            };
            var nestedNamedJson = HaivenJson.Serialize(nestedNamed, SystemTextJsonCodec.Instance);
            Check("a caller-supplied property name survives inside a stored JSON object",
                nestedNamedJson.Contains("\"points\":4", StringComparison.Ordinal)
                && !nestedNamedJson.Contains("\"Score\"", StringComparison.Ordinal)
                && !nestedNamedJson.Contains("\"score\"", StringComparison.Ordinal));
            var storedItems = new JsonObject { ["items"] = JsonValue.Create(new[] { storedInput }) };
            var storedItemsJson = HaivenJson.Serialize(storedItems, SystemTextJsonCodec.Instance);
            Check("a contract array stored in a JsonObject keeps the generated names",
                storedItemsJson.Contains("\"signal_type\":\"chat-message\"", StringComparison.Ordinal)
                && !storedItemsJson.Contains("SignalType", StringComparison.Ordinal));
            var badItems = new JsonObject
            {
                ["items"] = JsonValue.Create(new[]
                {
                    new ContentSafetyInput
                    {
                        SignalType = "chat-message",
                        SubjectRef = "message:1",
                        FusedSeverity = "high",
                        FusedConfidence = 0.5,
                        PolicyRuntimeSummary = false,
                    },
                }),
            };
            Check("a content-safety array stored in a JsonObject still requires an object summary",
                Catch(() => HaivenJson.Serialize(badItems, SystemTextJsonCodec.Instance)) is Exception badItemsError
                && Mentions(badItemsError, "ContentSafetyInput.policy_runtime_summary: expected an object"));
            var requestObject = new JsonObject
            {
                ["body"] = JsonValue.Create(new Haiven.Sdk.Rest.AcceptRequest { Type = "terms" }),
            };
            var acceptJson = HaivenJson.Serialize(requestObject, SystemTextJsonCodec.Instance);
            Check("a REST model stored in a JsonObject keeps the generated names",
                acceptJson.Contains("\"type\":\"terms\"", StringComparison.Ordinal)
                && !acceptJson.Contains("\"Type\"", StringComparison.Ordinal)
                && !acceptJson.Contains("Version", StringComparison.Ordinal));
            Check("and that REST model reads back",
                SystemTextJsonCodec.Instance.Parse(acceptJson).TryGetProperty("body", out var requestNode)
                && RestJson.ReadAcceptRequest(requestNode, "body").Type == "terms");
            var requestMap = new JsonObject
            {
                ["bodies"] = JsonValue.Create(new Dictionary<string, Haiven.Sdk.Rest.AcceptRequest>
                {
                    ["a"] = new Haiven.Sdk.Rest.AcceptRequest { Type = "terms" },
                }),
            };
            var requestMapJson = HaivenJson.Serialize(requestMap, SystemTextJsonCodec.Instance);
            Check("a REST model inside a dictionary stored in a JsonObject keeps its type",
                requestMapJson.Contains("\"type\":\"terms\"", StringComparison.Ordinal)
                && !requestMapJson.Contains("\"Type\"", StringComparison.Ordinal));
            var nestedRequests = new JsonObject
            {
                ["bodies"] = JsonValue.Create(new Dictionary<string, List<Haiven.Sdk.Rest.AcceptRequest>>
                {
                    ["a"] = new List<Haiven.Sdk.Rest.AcceptRequest>
                    {
                        new Haiven.Sdk.Rest.AcceptRequest { Type = "terms" },
                    },
                }),
            };
            var nestedRequestsJson = HaivenJson.Serialize(nestedRequests, SystemTextJsonCodec.Instance);
            Check("a REST model inside a nested list keeps the generated names",
                nestedRequestsJson.Contains("\"type\":\"terms\"", StringComparison.Ordinal)
                && !nestedRequestsJson.Contains("\"Type\"", StringComparison.Ordinal)
                && !nestedRequestsJson.Contains("Version", StringComparison.Ordinal));
            var nestedNodes = new JsonObject
            {
                ["items"] = JsonValue.Create(new[]
                {
                    new JsonObject
                    {
                        ["body"] = JsonValue.Create(new Haiven.Sdk.Rest.AcceptRequest { Type = "terms" }),
                    },
                }),
            };
            var nestedNodesJson = HaivenJson.Serialize(nestedNodes, SystemTextJsonCodec.Instance);
            Check("a REST model inside a stored JsonObject keeps the generated names",
                nestedNodesJson.Contains("\"type\":\"terms\"", StringComparison.Ordinal)
                && !nestedNodesJson.Contains("\"Type\"", StringComparison.Ordinal)
                && !nestedNodesJson.Contains("Version", StringComparison.Ordinal));
            var nestedBad = new JsonObject
            {
                ["items"] = JsonValue.Create(new[]
                {
                    new[]
                    {
                        new ContentSafetyInput
                        {
                            SignalType = "chat-message",
                            SubjectRef = "message:1",
                            FusedSeverity = "high",
                            FusedConfidence = 0.5,
                            PolicyRuntimeSummary = false,
                        },
                    },
                }),
            };
            Check("a nested content-safety array still requires an object summary",
                Catch(() => HaivenJson.Serialize(nestedBad, SystemTextJsonCodec.Instance)) is Exception nestedBadError
                && Mentions(nestedBadError, "ContentSafetyInput.policy_runtime_summary: expected an object"));
        }
        else
        {
            Check("the built-in codec refuses a type it would have to reflect over",
                Catch(() => WsApi.Decode<GameState>(gamePayload)) is NotSupportedException refusal
                && refusal.Message.Contains("Haiven.Sdk.SystemTextJson", StringComparison.Ordinal));
        }

        // --- What a session can send --------------------------------------------
        var sent = Send(new GameState { Score = 4, Name = "q" });
        if (reflective)
        {
            Check("the System.Text.Json codec sends a game's own type in camelCase",
                sent is string json && codec.Parse(json).TryGetProperty("payload", out var p) && p.TryGetProperty("score", out _));
        }
        else
        {
            Check("the built-in codec refuses to reflect over a game's own type", sent is NotSupportedException);
        }

        Check("a type that writes itself is sent under either codec",
            Send(new SelfWriting()) is string selfJson && selfJson.Contains("\"self\":true", StringComparison.Ordinal));
        Check("a parsed node is sent as it was parsed",
            Send(codec.Parse("""{"k":[1,2]}""")) is string nodeJson && nodeJson.Replace(" ", "").Contains("\"payload\":{\"k\":[1,2]}", StringComparison.Ordinal));

        var previousDefault = HaivenJson.Default;
        try
        {
            HaivenJson.Default = BuiltInJsonCodec.Instance;
            var explicitSocket = new RecordingSocket();
            var explicitSession = new HaivenSessionCore(
                explicitSocket, () => "t", () => "r", SystemTextJsonCodec.Instance);
            explicitSession.Opened();
            explicitSocket.Receive("""{"type":"auth.success","requestId":"r","success":true}""");
            new WsApi(explicitSession).NotificationsUpdate(new NotificationUpdateRequest
            {
                Id = "00000000-0000-4000-8000-000000000001",
                Title = "t",
                Body = "b",
                Data = new GameState { Score = 7, Name = "raw" },
            });
            Check("a generated raw member uses the session's explicit codec",
                SystemTextJsonCodec.Instance.Parse(explicitSocket.Sent.Last())
                    .TryGetProperty("payload", out var explicitPayload)
                && explicitPayload.TryGetProperty("data", out var explicitData)
                && explicitData.TryGetProperty("score", out var explicitScore)
                && HaivenJsonRead.Int32(explicitScore, "payload.data.score") == 7);

            GameState? decoded = null;
            explicitSession.EventReceived += received => decoded = WsApi.Decode<GameState>(received.Frame);
            explicitSocket.Receive("""{"type":"game.state","payload":{"score":9,"name":"received"}}""");
            Check("a received generic payload uses the session's explicit codec",
                decoded is { Score: 9, Name: "received" });
        }
        finally
        {
            HaivenJson.Default = previousDefault;
        }

        // --- Generated REST codecs ----------------------------------------------
        var challenge = RestJson.ReadChallengeInfo(codec.Parse("""{"name":"n","parameters":{"a":"1","b":"2"}}"""), "response");
        Check("a REST map reads", challenge.Parameters?["b"] == "2" && challenge.Session is null);
        var challengeJson = HaivenJson.Serialize(challenge);
        Check("and writes back", RestJson.ReadChallengeInfo(codec.Parse(challengeJson), "response").Parameters?.Count == 2);
        var restMessage = RestJson.ReadMessageResponse(codec.Parse("""{"id":"m","lastReplyTime":{"seconds":5}}"""), "response");
        Check("an unconstrained REST member stays a node", restMessage.LastReplyTime?.Kind == HaivenJsonKind.Object);
        Check("a REST long refuses a string",
            Throws<HaivenJsonException>(() => RestJson.ReadAccountEntitlementsResponse(codec.Parse("""{"projectionVersion":"9"}"""), "response")));
        Check("and reads a number",
            RestJson.ReadAccountEntitlementsResponse(codec.Parse("""{"projectionVersion":9}"""), "response").ProjectionVersion == 9);

        return failures;
    }

    /// <summary>
    /// A populated <see cref="JsonObject"/> policy summary, with reflection-based
    /// serialization already disabled for this process.
    /// </summary>
    public static List<string> RunPopulatedPolicySummaryWithoutReflection()
    {
        var failures = new List<string>();
        if (JsonSerializer.IsReflectionEnabledByDefault)
        {
            failures.Add("reflection-based serialization is still enabled");
            return failures;
        }

        Exception? error = null;
        var json = "";
        try
        {
            json = HaivenJson.Serialize(new ContentSafetyInput
            {
                SignalType = "chat-message",
                SubjectRef = "message:1",
                FusedSeverity = "high",
                FusedConfidence = 0.5,
                PolicyRuntimeSummary = new JsonObject { ["level"] = "low" },
            }, SystemTextJsonCodec.Instance);
        }
        catch (Exception caught)
        {
            error = caught;
        }

        if (error != null || !json.Contains("\"policy_runtime_summary\":{\"level\":\"low\"}", StringComparison.Ordinal))
        {
            failures.Add(
                "a populated JsonObject policy summary is written without reflection"
                + (error is null ? "" : ": " + error.GetType().Name + ": " + error.Message));
        }

        return failures;
    }

    private static bool Mentions(Exception error, string text)
    {
        for (var current = error; current != null; current = current.InnerException)
        {
            if (current.Message.Contains(text, StringComparison.Ordinal)) return true;
        }

        return false;
    }

    private static Exception? Catch(Action action)
    {
        try
        {
            action();
            return null;
        }
        catch (Exception error)
        {
            return error;
        }
    }

    /// <summary>What a session wrote for one payload: the frame text, or the exception.</summary>
    private static object Send(object payload)
    {
        var socket = new RecordingSocket();
        var session = new HaivenSessionCore(socket, () => "t", () => "r");
        session.Opened();
        socket.Receive("""{"type":"auth.success","requestId":"r","success":true}""");
        try
        {
            session.Send("game.state", payload);
            return socket.Sent.Last();
        }
        catch (Exception error)
        {
            return error;
        }
    }

    public sealed class GameState
    {
        public int Score { get; set; }
        public string? Name { get; set; }
    }

    public sealed class SessionEnvelope
    {
        public SessionUpdated? Update { get; set; }
    }

    public sealed class IceEnvelope
    {
        public P2pIceServersReply? Reply { get; set; }
    }

    public sealed class SafetyEnvelope
    {
        public ContentSafetyInput? Input { get; set; }
    }

    public sealed class SnapshotEnvelope<T> where T : class
    {
        public T? Snapshot { get; set; }
    }

    private sealed class BoxedIntAsObjectConverter : JsonConverter<object>
    {
        public override object Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            throw new NotSupportedException();

        public override void Write(Utf8JsonWriter writer, object value, JsonSerializerOptions options)
        {
            if (value is int) writer.WriteStringValue("boxed");
            else writer.WriteStringValue("boxed-other");
        }
    }

    private sealed class WordNumberConverter : JsonConverter<int>
    {
        public override int Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => 4;

        public override void Write(Utf8JsonWriter writer, int value, JsonSerializerOptions options) =>
            writer.WriteStringValue("four");
    }

    private sealed class FixedDateConverter : JsonConverter<DateTime>
    {
        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            DateTime.UnixEpoch;

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options) =>
            writer.WriteStringValue("custom-date");
    }

    private sealed class WordEnumConverter : JsonConverter<DayOfWeek>
    {
        public override DayOfWeek Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            DayOfWeek.Monday;

        public override void Write(Utf8JsonWriter writer, DayOfWeek value, JsonSerializerOptions options) =>
            writer.WriteStringValue("monday-word");
    }

    private sealed class SelfList : List<int>, IHaivenJsonWritable
    {
        public void WriteJson(IHaivenJsonWriter writer)
        {
            writer.WriteStartObject();
            writer.WritePropertyName("self");
            writer.WriteBoolean(true);
            writer.WriteEndObject();
        }
    }

    private sealed class SelfMap : Dictionary<string, int>, IHaivenJsonWritable
    {
        public void WriteJson(IHaivenJsonWriter writer)
        {
            writer.WriteStartObject();
            writer.WritePropertyName("self");
            writer.WriteBoolean(true);
            writer.WriteEndObject();
        }
    }

    private sealed class SelfWriting : IHaivenJsonWritable
    {
        public void WriteJson(IHaivenJsonWriter writer)
        {
            writer.WriteStartObject();
            writer.WritePropertyName("self");
            writer.WriteBoolean(true);
            writer.WriteEndObject();
        }
    }
}
