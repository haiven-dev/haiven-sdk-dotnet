// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>One item in signatures. Signatures over the payload. A reader accepts the envelope when one of them is valid for a key it trusts.</summary>
	public sealed class SignedDepotBuildSignaturesItem
	{
		/// <summary>Identifier of the signing key, as the truncated SHA-256 digest of its DER-encoded SPKI public key.</summary>
		public string Keyid { get; set; } = null!;

		/// <summary>Ed25519 signature over the DSSE pre-authentication encoding of payloadType and payload, as standard base64.</summary>
		public string Sig { get; set; } = null!;
	}

	/// <summary>Haiven's signature that a depot of a game build passed its checks, as a DSSE envelope around a depot-build/v0 document.</summary>
	public sealed class SignedDepotBuild
	{
		/// <summary>Media type of the payload: a depot-build/v0 document as UTF-8 JSON.</summary>
		public object? PayloadType { get; set; } = null!;

		/// <summary>The depot-build/v0 document's bytes, as standard base64.</summary>
		public string Payload { get; set; } = null!;

		/// <summary>Signatures over the payload. A reader accepts the envelope when one of them is valid for a key it trusts.</summary>
		public SignedDepotBuildSignaturesItem[] Signatures { get; set; } = null!;
	}
}
