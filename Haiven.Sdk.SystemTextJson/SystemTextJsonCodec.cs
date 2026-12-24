using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Haiven.Sdk.Contracts.V0;

namespace Haiven.Sdk.Json.SystemTextJson
{
    /// <summary>
    /// Haiven.Sdk's JSON seam over System.Text.Json: <see cref="JsonDocument"/>
    /// to parse, <see cref="Utf8JsonWriter"/> to write.
    ///
    /// The generated readers and writers do the same work under this codec as
    /// under the built-in one. What this codec adds is a fallback for types the
    /// SDK did not generate: a game's own payload class is serialized
    /// reflectively, with the camelCase, omit-null options the SDK used before
    /// it had a codec. That fallback is the one part that is not trim- or
    /// AOT-safe, and it only runs for types the SDK cannot name.
    /// </summary>
    public sealed class SystemTextJsonCodec : IHaivenJsonCodec, IHaivenJsonObjectSink
    {
        public static readonly SystemTextJsonCodec Instance = new SystemTextJsonCodec();

        private SystemTextJsonCodec()
        {
        }

        /// <summary>The options the reflective fallback uses: the SDK's wire spelling.</summary>
        public static JsonSerializerOptions FallbackOptions { get; } = CreateFallbackOptions();

        private static JsonSerializerOptions CreateFallbackOptions()
        {
            // Preview 1 kept an object accessor beside the decoded string. Reflection
            // would bind the wire field to that object and also emit the string
            // property, so those types go through the generated codec instead.
            // ContentSafetyInput does too: reflection would write a boolean where
            // the generated writer requires an object.
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            };
            options.Converters.Add(new GeneratedContractConverter<SessionUpdated>(
                Haiven.Sdk.Json.V0.ContractsJson.ReadSessionUpdated,
                (writer, value) => Haiven.Sdk.Json.V0.ContractsJson.Write(writer, value, Instance),
                "joinCode"));
            options.Converters.Add(new GeneratedContractConverter<P2pIceServersReply>(
                Haiven.Sdk.Json.V0.ContractsJson.ReadP2pIceServersReply,
                (writer, value) => Haiven.Sdk.Json.V0.ContractsJson.Write(writer, value, Instance),
                "expiresAt",
                "refreshAfter"));
            options.Converters.Add(new GeneratedContractConverter<ContentSafetyInput>(
                Haiven.Sdk.Json.V0.ContractsJson.ReadContentSafetyInput,
                (writer, value) => Haiven.Sdk.Json.V0.ContractsJson.Write(writer, value, Instance),
                new Dictionary<string, string>
                {
                    ["signalType"] = "signal_type",
                    ["subjectRef"] = "subject_ref",
                    ["fusedSeverity"] = "fused_severity",
                    ["fusedConfidence"] = "fused_confidence",
                    ["policyRuntimeSummary"] = "policy_runtime_summary",
                },
                "fused_severity"));
            // Snapshot IDs are internal properties. The generated readers and writers
            // preserve the wire ID and check both spellings even in a game's payload.
            options.Converters.Add(new GeneratedContractConverter<OfflineEntitlementsSnapshot>(
                Haiven.Sdk.Json.V0.ContractsJson.ReadOfflineEntitlementsSnapshot,
                (writer, value) => Haiven.Sdk.Json.V0.ContractsJson.Write(writer, value, Instance),
                WithLegacyEntitlements));
            options.Converters.Add(new GeneratedContractConverter<OfflineInventorySnapshot>(
                Haiven.Sdk.Json.V0.ContractsJson.ReadOfflineInventorySnapshot,
                (writer, value) => Haiven.Sdk.Json.V0.ContractsJson.Write(writer, value, Instance),
                WithLegacySnapshotId));
            return options;
        }

        // A game's previous reflective payload omitted the internal wire ID.
        // Only that nested decoding path can recover it from the Environment ID.
        // A direct signed-snapshot read continues to require a wire ID.
        private static IHaivenJsonNode WithLegacySnapshotId(IHaivenJsonNode node)
        {
            if (node.Kind != HaivenJsonKind.Object || node.TryGetProperty("appId", out _)
                || node.TryGetProperty("gameId", out _) || !node.TryGetProperty("integrationId", out var id)
                || id.Kind != HaivenJsonKind.String) return node;
            var prefix = EnvironmentIds.AppIdPrefix(id.GetString());
            if (prefix == null) return node;
            var snapshot = JsonNode.Parse(node.ToJson()) as JsonObject;
            if (snapshot == null) return node;
            snapshot["gameId"] = long.Parse(prefix, CultureInfo.InvariantCulture);
            return Instance.Parse(snapshot.ToJsonString());
        }

        private static IHaivenJsonNode WithLegacyEntitlements(IHaivenJsonNode node)
        {
            node = WithLegacySnapshotId(node);
            if (node.Kind != HaivenJsonKind.Object
                || !node.TryGetProperty("entitlements", out var items)
                || items.Kind != HaivenJsonKind.Array) return node;

            // Older reflective writers omitted null expiry dates for permanent
            // entitlements even when the payload included a public wire ID.
            foreach (var item in items.EnumerateArray())
            {
                if (item.Kind != HaivenJsonKind.Object || item.TryGetProperty("validTo", out _))
                    continue;

                var snapshot = JsonNode.Parse(node.ToJson()) as JsonObject;
                if (snapshot == null || snapshot["entitlements"] is not JsonArray entitlements) return node;
                foreach (var entry in entitlements)
                {
                    if (entry is JsonObject entitlement && !entitlement.ContainsKey("validTo"))
                        entitlement["validTo"] = null;
                }
                return Instance.Parse(snapshot.ToJsonString());
            }
            return node;
        }

        public string Name => "system-text-json";

        /// <summary>Makes this codec <see cref="HaivenJson.Default"/>.</summary>
        public static void Install() => HaivenJson.Default = Instance;

        public IHaivenJsonNode Parse(string json)
        {
            if (json is null) throw new ArgumentNullException(nameof(json));
            try
            {
                using (var document = JsonDocument.Parse(json))
                {
                    return new SystemTextJsonNode(document.RootElement.Clone());
                }
            }
            catch (JsonException error)
            {
                throw new HaivenJsonException("haiven: malformed JSON: " + error.Message, error);
            }
        }

        public string Write(Action<IHaivenJsonWriter> write)
        {
            if (write is null) throw new ArgumentNullException(nameof(write));
            using (var stream = new MemoryStream())
            {
                using (var writer = new Utf8JsonWriter(stream))
                {
                    write(new SystemTextJsonWriter(writer));
                }

                return Encoding.UTF8.GetString(stream.ToArray());
            }
        }

        bool IHaivenJsonObjectSink.TryWriteObject(IHaivenJsonWriter writer, object value)
        {
            // A child JsonValue is not a string. Walking the pairs sends that
            // child through the reflective fallback, which a trimmed game disables.
            // A writer that is not this adapter's still receives the object, not an array.
            var obj = value as JsonObject;
            if (obj == null) return false;
            if (writer is SystemTextJsonWriter native)
            {
                native.WriteJsonObject(obj);
                return true;
            }

            writer.WriteNode(Parse(SystemTextJsonWriter.JsonObjectText(obj)));
            return true;
        }

        public bool TryWriteUnknown(IHaivenJsonWriter writer, object value)
        {
            if (writer is null) throw new ArgumentNullException(nameof(writer));
            if (value is null) throw new ArgumentNullException(nameof(value));
            writer.WriteNode(Parse(JsonSerializer.Serialize(value, value.GetType(), FallbackOptions)));
            return true;
        }

        public bool TryReadUnknown(IHaivenJsonNode node, Type type, out object? value)
        {
            if (node is null) throw new ArgumentNullException(nameof(node));
            if (type is null) throw new ArgumentNullException(nameof(type));
            try
            {
                value = JsonSerializer.Deserialize(node.ToJson(), type, FallbackOptions);
            }
            catch (JsonException error)
            {
                throw new HaivenJsonException($"haiven: cannot read a {type.FullName}: {error.Message}", error);
            }

            return true;
        }
    }

    /// <summary>A parsed value from <see cref="SystemTextJsonCodec"/>, over a detached <see cref="JsonElement"/>.</summary>
    public sealed class SystemTextJsonNode : IHaivenJsonNode, IHaivenPreviewValue
    {
        public SystemTextJsonNode(JsonElement element)
        {
            if (element.ValueKind == JsonValueKind.Undefined) throw new ArgumentException("haiven: an undefined JsonElement", nameof(element));
            Element = element;
        }

        public JsonElement Element { get; }

        bool IHaivenPreviewValue.IsString => Kind == HaivenJsonKind.String;

        bool IHaivenPreviewValue.IsNull => Kind == HaivenJsonKind.Null;

        string IHaivenPreviewValue.Text => GetString();

        public HaivenJsonKind Kind
        {
            get
            {
                switch (Element.ValueKind)
                {
                    case JsonValueKind.Object: return HaivenJsonKind.Object;
                    case JsonValueKind.Array: return HaivenJsonKind.Array;
                    case JsonValueKind.String: return HaivenJsonKind.String;
                    case JsonValueKind.Number: return HaivenJsonKind.Number;
                    case JsonValueKind.True: return HaivenJsonKind.True;
                    case JsonValueKind.False: return HaivenJsonKind.False;
                    default: return HaivenJsonKind.Null;
                }
            }
        }

        public bool TryGetProperty(string name, out IHaivenJsonNode value)
        {
            if (Element.ValueKind == JsonValueKind.Object && Element.TryGetProperty(name, out var member))
            {
                value = new SystemTextJsonNode(member);
                return true;
            }

            value = HaivenJsonValue.Null;
            return false;
        }

        public IEnumerable<KeyValuePair<string, IHaivenJsonNode>> EnumerateObject()
        {
            if (Element.ValueKind != JsonValueKind.Object) yield break;
            foreach (var member in Element.EnumerateObject())
            {
                yield return new KeyValuePair<string, IHaivenJsonNode>(member.Name, new SystemTextJsonNode(member.Value));
            }
        }

        public IEnumerable<IHaivenJsonNode> EnumerateArray()
        {
            if (Element.ValueKind != JsonValueKind.Array) yield break;
            foreach (var item in Element.EnumerateArray()) yield return new SystemTextJsonNode(item);
        }

        public string GetString() =>
            Element.ValueKind == JsonValueKind.String
                ? Element.GetString()!
                : throw new HaivenJsonException($"haiven: expected a string, got {Kind}");

        public string GetNumberText() =>
            Element.ValueKind == JsonValueKind.Number
                ? Element.GetRawText()
                : throw new HaivenJsonException($"haiven: expected a number, got {Kind}");

        public string ToJson() => Element.GetRawText();

        public override string ToString() => ToJson();
    }

    /// <summary>The adapter's writer, over <see cref="Utf8JsonWriter"/>.</summary>
    public sealed class SystemTextJsonWriter : IHaivenJsonWriter
    {
        private readonly Utf8JsonWriter writer;
        private readonly List<JsonNode> nodeStack = new List<JsonNode>();

        public SystemTextJsonWriter(Utf8JsonWriter writer)
        {
            this.writer = writer ?? throw new ArgumentNullException(nameof(writer));
        }

        public void WriteStartObject() => writer.WriteStartObject();

        public void WriteEndObject() => writer.WriteEndObject();

        public void WriteStartArray() => writer.WriteStartArray();

        public void WriteEndArray() => writer.WriteEndArray();

        public void WritePropertyName(string name) => writer.WritePropertyName(name);

        public void WriteString(string value) => writer.WriteStringValue(value);

        public void WriteNumber(long value) => writer.WriteNumberValue(value);

        public void WriteNumber(double value) => writer.WriteNumberValue(value);

        public void WriteBoolean(bool value) => writer.WriteBooleanValue(value);

        public void WriteNull() => writer.WriteNullValue();

        // Serializer options would replace the JsonTypeInfo stored on a JsonValue.
        // A generated contract or REST model uses its writer, including one nested
        // in a collection or a JSON node. A game's own type keeps the type info it
        // was created with, including a caller's property names.
        internal void WriteJsonObject(JsonObject value)
        {
            writer.WriteStartObject();
            foreach (var entry in value)
            {
                writer.WritePropertyName(entry.Key);
                WriteJsonChild(entry.Value);
            }

            writer.WriteEndObject();
        }

        internal static string JsonObjectText(JsonObject value)
        {
            using (var stream = new MemoryStream())
            {
                using (var jsonWriter = new Utf8JsonWriter(stream))
                {
                    new SystemTextJsonWriter(jsonWriter).WriteJsonObject(value);
                }

                return Encoding.UTF8.GetString(stream.ToArray());
            }
        }

        private void WriteJsonChild(JsonNode? node)
        {
            switch (node)
            {
                case null:
                    writer.WriteNullValue();
                    return;
                case JsonObject child:
                    WriteJsonObject(child);
                    return;
                case JsonArray array:
                    writer.WriteStartArray();
                    foreach (var item in array) WriteJsonChild(item);
                    writer.WriteEndArray();
                    return;
                case JsonValue value when TryWriteStored(value):
                    return;
                default:
                    node.WriteTo(writer);
                    return;
            }
        }

        private enum StoredWalk
        {
            Reject,
            Neutral,
            Sdk,
        }

        // A contract or REST model uses its generated writer. So does a nested
        // collection or JSON node that holds one. A game's own type keeps the
        // JsonTypeInfo stored on the value.
        private bool TryWriteStored(JsonValue value)
        {
            if (!value.TryGetValue<object>(out var boxed) || boxed is null) return false;
            if (ContractsJson.TryWrite(this, boxed, SystemTextJsonCodec.Instance)) return true;
            if (Haiven.Sdk.Rest.RestJson.TryWrite(this, boxed)) return true;
            if (boxed is string || boxed is JsonNode || boxed is byte[]) return false;
            // A list or dictionary can also be the application's writer. Call that
            // before walking the collection, or the elements replace WriteJson.
            if (boxed is IHaivenJsonWritable writable)
            {
                writable.WriteJson(this);
                return true;
            }

            if (boxed is IHaivenJsonNode node)
            {
                WriteNode(node);
                return true;
            }

            var options = StoredOptions(value);
            if (boxed is System.Collections.IDictionary dictionary) return TryWriteSdkDictionary(dictionary, options);
            if (boxed is System.Collections.IEnumerable sequence) return TryWriteSdkSequence(sequence, options);
            return false;
        }

        private bool TryWriteSdkSequence(
            System.Collections.IEnumerable sequence,
            JsonSerializerOptions? options,
            bool requireSdk = true)
        {
            if (!TryCollectSequence(sequence, out var items, out var sdk)) return false;
            // The declared element type selects converters. Walking each value as
            // object would let a JsonConverter<object> replace an int.
            if (!sdk)
            {
                if (requireSdk || options == null) return false;
                writer.WriteRawValue(JsonSerializer.Serialize(sequence, sequence.GetType(), options));
                return true;
            }

            writer.WriteStartArray();
            foreach (var item in items)
                WriteWalked(item, options);
            writer.WriteEndArray();
            return true;
        }

        private bool TryWriteSdkDictionary(
            System.Collections.IDictionary dictionary,
            JsonSerializerOptions? options,
            bool requireSdk = true)
        {
            if (!TryCollectDictionary(dictionary, out var entries, out var sdk)) return false;
            // A null key policy still leaves converters on these options.
            // Serializing each value as object would let a JsonConverter<object>
            // replace an int that the declared value type would keep as a number.
            if (!sdk)
            {
                if (requireSdk || options == null) return false;
                writer.WriteRawValue(JsonSerializer.Serialize(dictionary, dictionary.GetType(), options));
                return true;
            }

            var policy = options?.DictionaryKeyPolicy;
            writer.WriteStartObject();
            foreach (var entry in entries)
            {
                writer.WritePropertyName(policy == null ? entry.Key : policy.ConvertName(entry.Key));
                WriteWalked(entry.Value, options);
            }

            writer.WriteEndObject();
            return true;
        }

        private void WriteWalked(object? item, JsonSerializerOptions? options = null)
        {
            if (item is JsonNode node)
            {
                WriteJsonChild(node);
                return;
            }

            // HaivenJsonWrite.Value calls WriteJson. A list that implements the
            // interface is also a sequence, so this has to run before that walk.
            if (item is IHaivenJsonNode || item is IHaivenJsonWritable)
            {
                HaivenJsonWrite.Value(this, item, SystemTextJsonCodec.Instance);
                return;
            }

            if (item is System.Collections.IDictionary dictionary)
            {
                if (TryWriteSdkDictionary(dictionary, options, requireSdk: false)) return;
                // Dictionary implements IEnumerable. An empty map has no entry
                // to reject, so the sequence writer would emit [] instead of {}.
                if (IsStringKeyed(dictionary))
                {
                    HaivenJsonWrite.Value(this, item, SystemTextJsonCodec.Instance);
                    return;
                }
            }

            if (item is System.Collections.IEnumerable sequence
                && !(item is string)
                && !(item is byte[])
                && TryWriteSdkSequence(sequence, options, requireSdk: false))
                return;
            // A sibling scalar keeps the converter stored on the collection.
            // FallbackOptions would turn a string enum into a number.
            if (options != null && item != null && IsJsonScalar(item))
            {
                writer.WriteRawValue(JsonSerializer.Serialize(item, options));
                return;
            }

            HaivenJsonWrite.Value(this, item, SystemTextJsonCodec.Instance);
        }

        private bool TryCollectSequence(System.Collections.IEnumerable sequence, out List<object?> items, out bool sdk)
        {
            items = new List<object?>();
            sdk = false;
            foreach (var item in sequence)
            {
                if (!AcceptElement(item, ref sdk)) return false;
                items.Add(item);
            }

            return true;
        }

        private static bool IsStringKeyed(System.Collections.IDictionary dictionary)
        {
            foreach (var key in dictionary.Keys)
            {
                if (!(key is string)) return false;
            }

            return true;
        }

        private bool TryCollectDictionary(
            System.Collections.IDictionary dictionary,
            out List<KeyValuePair<string, object?>> entries,
            out bool sdk)
        {
            entries = new List<KeyValuePair<string, object?>>();
            sdk = false;
            foreach (var key in dictionary.Keys)
            {
                if (!(key is string)) return false;
            }

            foreach (System.Collections.DictionaryEntry entry in dictionary)
            {
                if (!AcceptElement(entry.Value, ref sdk)) return false;
                entries.Add(new KeyValuePair<string, object?>((string)entry.Key, entry.Value));
            }

            return true;
        }

        private bool AcceptElement(object? item, ref bool sdk)
        {
            switch (Classify(item))
            {
                case StoredWalk.Reject:
                    return false;
                case StoredWalk.Sdk:
                    sdk = true;
                    return true;
                default:
                    return true;
            }
        }

        // A generated model, or a JSON node or nested collection that holds one,
        // has to use the SDK writer. A game type rejects the walk so the caller's
        // JsonTypeInfo stays on the stored value.
        private StoredWalk Classify(object? item)
        {
            switch (item)
            {
                case null:
                case string:
                case bool:
                case byte:
                case sbyte:
                case short:
                case ushort:
                case int:
                case uint:
                case long:
                case ulong:
                case float:
                case double:
                case decimal:
                case char:
                case DateTime:
                case DateTimeOffset:
                case Guid:
                case TimeSpan:
                case Uri:
                case Enum:
                    return StoredWalk.Neutral;
                case IHaivenJsonNode:
                case IHaivenJsonWritable:
                    // System.Text.Json reflects these. The SDK walker calls WriteNode or WriteJson.
                    return StoredWalk.Sdk;
                case JsonNode node:
                    return ClassifyNode(node);
                case byte[]:
                    // A byte array is a sequence of numbers. Reject keeps the base64
                    // text from the stored serializer instead of a JSON array.
                    return StoredWalk.Reject;
            }

            if (IsNamedScalar(item)) return StoredWalk.Neutral;
            if (IsGeneratedValue(item)) return StoredWalk.Sdk;
            if (item is System.Collections.IDictionary dictionary) return ClassifyDictionary(dictionary);
            if (item is System.Collections.IEnumerable sequence) return ClassifySequence(sequence);
            return StoredWalk.Reject;
        }

        private StoredWalk ClassifySequence(System.Collections.IEnumerable sequence)
        {
            var sdk = false;
            foreach (var item in sequence)
            {
                switch (Classify(item))
                {
                    case StoredWalk.Reject:
                        return StoredWalk.Reject;
                    case StoredWalk.Sdk:
                        sdk = true;
                        break;
                }
            }

            return sdk ? StoredWalk.Sdk : StoredWalk.Neutral;
        }

        private StoredWalk ClassifyDictionary(System.Collections.IDictionary dictionary)
        {
            foreach (var key in dictionary.Keys)
            {
                if (!(key is string)) return StoredWalk.Reject;
            }

            var sdk = false;
            foreach (System.Collections.DictionaryEntry entry in dictionary)
            {
                switch (Classify(entry.Value))
                {
                    case StoredWalk.Reject:
                        return StoredWalk.Reject;
                    case StoredWalk.Sdk:
                        sdk = true;
                        break;
                }
            }

            return sdk ? StoredWalk.Sdk : StoredWalk.Neutral;
        }

        // A number, or a node with no generated model, keeps the JsonTypeInfo stored
        // on its value, including a dictionary key policy. A generated model nested
        // in the node still uses that model's writer.
        private StoredWalk ClassifyNode(JsonNode node)
        {
            for (var i = 0; i < nodeStack.Count; i++)
            {
                if (ReferenceEquals(nodeStack[i], node)) return StoredWalk.Neutral;
            }

            nodeStack.Add(node);
            try
            {
                switch (node)
                {
                    case JsonArray array:
                        return FoldNodes(array);
                    case JsonObject obj:
                        var sdk = false;
                        foreach (var entry in obj)
                        {
                            if (!FoldChild(entry.Value, ref sdk)) return StoredWalk.Reject;
                        }

                        return sdk ? StoredWalk.Sdk : StoredWalk.Neutral;
                    case JsonValue value:
                        return ClassifyJsonValue(value);
                    default:
                        return StoredWalk.Neutral;
                }
            }
            finally
            {
                nodeStack.RemoveAt(nodeStack.Count - 1);
            }
        }

        private StoredWalk FoldNodes(JsonArray array)
        {
            var sdk = false;
            foreach (var item in array)
            {
                if (!FoldChild(item, ref sdk)) return StoredWalk.Reject;
            }

            return sdk ? StoredWalk.Sdk : StoredWalk.Neutral;
        }

        private bool FoldChild(JsonNode? node, ref bool sdk)
        {
            switch (node is null ? StoredWalk.Neutral : ClassifyNode(node))
            {
                case StoredWalk.Reject:
                    return false;
                case StoredWalk.Sdk:
                    sdk = true;
                    return true;
                default:
                    return true;
            }
        }

        private StoredWalk ClassifyJsonValue(JsonValue value)
        {
            if (!value.TryGetValue<object>(out var boxed) || boxed is null) return StoredWalk.Neutral;
            if (boxed is JsonNode inner) return ClassifyNode(inner);
            // A plain scalar stays on the stored serializer, including one whose
            // JsonValue is the private customized type with the built-in converter.
            // A caller converter changes the text, so that node is visited.
            if (IsJsonScalar(boxed) && !ScalarConverterChangesText(value, boxed)) return StoredWalk.Neutral;
            // JsonValue.Create(value, typeInfo) is a JsonValueCustomized<T>. The parent
            // serializer drops that converter or dictionary key policy, so the node is visited.
            if (HasStoredTypeInfo(value)) return StoredWalk.Sdk;
            if (IsGeneratedValue(boxed)) return StoredWalk.Sdk;
            if (boxed is System.Collections.IDictionary dictionary)
                return VisitBoxed(ClassifyDictionary(dictionary));
            if (boxed is System.Collections.IEnumerable sequence)
                return VisitBoxed(ClassifySequence(sequence));
            // A boxed game value carries its own JsonTypeInfo. Walking the parent
            // would drop that name, so this node has to be visited.
            return StoredWalk.Sdk;
        }

        // System.Text.Json keeps a caller JsonTypeInfo on this private type. A built-in
        // primitive, including a DateTime with no caller converter, is JsonValuePrimitive<T>.
        // Generic Create of an enum or a byte array is still JsonValueCustomized<T>.
        private static bool HasStoredTypeInfo(JsonValue value) =>
            value.GetType().Name.StartsWith("JsonValueCustomized", StringComparison.Ordinal);

        // JsonValue.Create(value, typeInfo) keeps the caller's options on this
        // private field. System.Text.Json does not expose it. No field means the
        // walk cannot see a key policy or converter and leaves the value as it was.
        private static JsonSerializerOptions? StoredOptions(JsonValue value)
        {
            var field = value.GetType().GetField("_jsonTypeInfo", BindingFlags.Instance | BindingFlags.NonPublic);
            if (field == null) return null;
            return (field.GetValue(value) as JsonTypeInfo)?.Options;
        }

        // The default serializer and the node agree when the converter is built in.
        // A caller converter writes different text, which the parent walk would drop.
        private static bool ScalarConverterChangesText(JsonValue value, object boxed)
        {
            if (!HasStoredTypeInfo(value)) return false;
            try
            {
                return !string.Equals(value.ToJsonString(), JsonSerializer.Serialize(boxed), StringComparison.Ordinal);
            }
            catch (JsonException)
            {
                return true;
            }
            catch (NotSupportedException)
            {
                return true;
            }
            catch (InvalidOperationException)
            {
                return true;
            }
        }

        // DateOnly and TimeOnly are not in the netstandard2.1 surface this file compiles as.
        private static bool IsNamedScalar(object value)
        {
            var name = value.GetType().FullName;
            return name == "System.DateOnly" || name == "System.TimeOnly";
        }

        // A plain collection can stay on the stored serializer. A generated model
        // uses the SDK writer. Any other boxed value is visited so WriteTo runs on
        // this node rather than on an ancestor.
        private static StoredWalk VisitBoxed(StoredWalk kind) =>
            kind == StoredWalk.Neutral ? StoredWalk.Neutral : StoredWalk.Sdk;

        private static bool IsJsonScalar(object value)
        {
            switch (value)
            {
                case string:
                case bool:
                case byte:
                case sbyte:
                case short:
                case ushort:
                case int:
                case uint:
                case long:
                case ulong:
                case float:
                case double:
                case decimal:
                case byte[]:
                case char:
                case DateTime:
                case DateTimeOffset:
                case Guid:
                case TimeSpan:
                case Uri:
                case Enum:
                    return true;
                case JsonElement element:
                    return element.ValueKind != JsonValueKind.Object
                        && element.ValueKind != JsonValueKind.Array;
                default:
                    return IsNamedScalar(value);
            }
        }

        private static bool IsGeneratedValue(object value)
        {
            using (var stream = new MemoryStream())
            using (var jsonWriter = new Utf8JsonWriter(stream))
            {
                var probe = new SystemTextJsonWriter(jsonWriter);
                if (ContractsJson.TryWrite(probe, value, SystemTextJsonCodec.Instance)) return true;
                return Haiven.Sdk.Rest.RestJson.TryWrite(probe, value);
            }
        }

        public void WriteNode(IHaivenJsonNode value)
        {
            if (value is null) throw new ArgumentNullException(nameof(value));
            if (value is SystemTextJsonNode native)
            {
                native.Element.WriteTo(writer);
                return;
            }

            switch (value.Kind)
            {
                case HaivenJsonKind.Null: writer.WriteNullValue(); break;
                case HaivenJsonKind.True: writer.WriteBooleanValue(true); break;
                case HaivenJsonKind.False: writer.WriteBooleanValue(false); break;
                case HaivenJsonKind.String: writer.WriteStringValue(value.GetString()); break;
                case HaivenJsonKind.Number: writer.WriteRawValue(value.GetNumberText()); break;
                case HaivenJsonKind.Array:
                    writer.WriteStartArray();
                    foreach (var item in value.EnumerateArray()) WriteNode(item);
                    writer.WriteEndArray();
                    break;
                default:
                    writer.WriteStartObject();
                    foreach (var member in value.EnumerateObject())
                    {
                        writer.WritePropertyName(member.Key);
                        WriteNode(member.Value);
                    }

                    writer.WriteEndObject();
                    break;
            }
        }
    }

    /// <summary>Bridges for code that still wants System.Text.Json types.</summary>
    public static class SystemTextJsonExtensions
    {
        /// <summary>The node as a <see cref="JsonElement"/>, without a reparse when this codec produced it.</summary>
        public static JsonElement ToJsonElement(this IHaivenJsonNode node)
        {
            if (node is null) throw new ArgumentNullException(nameof(node));
            if (node is SystemTextJsonNode native) return native.Element;
            using (var document = JsonDocument.Parse(node.ToJson()))
            {
                return document.RootElement.Clone();
            }
        }
    }

    /// <summary>
    /// Reads and writes one generated contract through the SDK codec, so a game
    /// payload that nests it does not reflect over the Preview 1 object accessor.
    /// </summary>
    internal sealed class GeneratedContractConverter<T> : JsonConverter<T>
    {
        private readonly Func<IHaivenJsonNode, string, T> read;
        private readonly Action<IHaivenJsonWriter, T> write;
        private readonly string[] omittedNullable;
        private readonly IReadOnlyDictionary<string, string>? legacyNames;
        private readonly Func<IHaivenJsonNode, IHaivenJsonNode>? normalizeNested;

        public GeneratedContractConverter(
            Func<IHaivenJsonNode, string, T> read,
            Action<IHaivenJsonWriter, T> write,
            Func<IHaivenJsonNode, IHaivenJsonNode> normalizeNested)
            : this(read, write)
        {
            this.normalizeNested = normalizeNested;
        }

        public GeneratedContractConverter(
            Func<IHaivenJsonNode, string, T> read,
            Action<IHaivenJsonWriter, T> write,
            params string[] omittedNullable)
            : this(read, write, null, omittedNullable)
        {
        }

        public GeneratedContractConverter(
            Func<IHaivenJsonNode, string, T> read,
            Action<IHaivenJsonWriter, T> write,
            IReadOnlyDictionary<string, string>? legacyNames,
            params string[] omittedNullable)
        {
            this.read = read ?? throw new ArgumentNullException(nameof(read));
            this.write = write ?? throw new ArgumentNullException(nameof(write));
            this.omittedNullable = omittedNullable ?? Array.Empty<string>();
            this.legacyNames = legacyNames;
        }

        public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var nested = reader.CurrentDepth > 0;
            using (var document = JsonDocument.ParseValue(ref reader))
            {
                var element = document.RootElement;
                JsonDocument? rewritten = null;
                if (element.ValueKind == JsonValueKind.Object
                    && (omittedNullable.Length > 0 || legacyNames != null))
                {
                    // Preview 1 omitted a null join code, expiry, or refresh time from a
                    // nested game payload. A direct protocol read still requires the key.
                    // Nested content safety used camelCase names and omitted a null
                    // fused severity. A canonical object keeps that required key.
                    var editable = JsonNode.Parse(element.GetRawText()) as JsonObject;
                    if (editable != null)
                    {
                        var previewCamelCase = false;
                        if (legacyNames != null)
                        {
                            foreach (var pair in legacyNames)
                            {
                                if (!editable.ContainsKey(pair.Key)) continue;
                                previewCamelCase = true;
                                if (editable.ContainsKey(pair.Value)) continue;
                                var moved = editable[pair.Key];
                                editable.Remove(pair.Key);
                                editable[pair.Value] = moved;
                            }
                        }

                        foreach (var name in omittedNullable)
                        {
                            if (legacyNames != null && !previewCamelCase) continue;
                            if (!editable.ContainsKey(name)) editable[name] = null;
                        }

                        rewritten = JsonDocument.Parse(editable.ToJsonString());
                        element = rewritten.RootElement;
                    }
                }

                try
                {
                    IHaivenJsonNode node = new SystemTextJsonNode(element.Clone());
                    if (nested && normalizeNested != null) node = normalizeNested(node);
                    return read(node, typeToConvert.Name);
                }
                finally
                {
                    if (rewritten != null) rewritten.Dispose();
                }
            }
        }

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
        {
            var json = SystemTextJsonCodec.Instance.Write(target => write(target, value));
            using (var document = JsonDocument.Parse(json))
            {
                document.RootElement.WriteTo(writer);
            }
        }
    }
}
