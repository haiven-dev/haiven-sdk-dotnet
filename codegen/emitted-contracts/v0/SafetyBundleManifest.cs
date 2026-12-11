// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>The signed manifest a client verifies before accepting a rotatable embedded policy bundle.</summary>
	public sealed class SafetyBundleManifest
	{
		/// <summary>Shared contract schema name.</summary>
		public object? SchemaName { get; set; } = null!;

		/// <summary>Shared contract schema version.</summary>
		public object? SchemaVersion { get; set; } = null!;

		/// <summary>SHA-256 digest of the exact bundle bytes this manifest signs, as sha256: followed by lowercase hex.</summary>
		public string BundleSha256 { get; set; } = null!;

		/// <summary>Size of the bundle in bytes.</summary>
		public int BundleBytes { get; set; }

		/// <summary>Kind of artifact the bundle contains.</summary>
		public object? BundleKind { get; set; } = null!;

		/// <summary>Embedded engine ABI version this bundle is built for.</summary>
		public int AbiVersion { get; set; }

		/// <summary>Engine version the bundle was produced with.</summary>
		public string EngineVersion { get; set; } = null!;

		/// <summary>Half-open engine version range this bundle may be evaluated by, as &gt;=lower &lt;upper.</summary>
		public string CompatibleEngineVersions { get; set; } = null!;

		/// <summary>When this manifest was signed.</summary>
		public string IssuedAt { get; set; } = null!;

		/// <summary>When this bundle stops being acceptable; a client refuses the bundle from this instant.</summary>
		public string ExpiresAt { get; set; } = null!;

		/// <summary>Identifier of the signing key, as the truncated SHA-256 digest of its DER-encoded SPKI public key.</summary>
		public string KeyId { get; set; } = null!;

		/// <summary>Ed25519 signature over the canonical manifest without this property, as base64.</summary>
		public string Signature { get; set; } = null!;
	}
}
