// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>One item in keys. The public half of every key that signs snapshots.</summary>
	public sealed class OfflineKeySetKeysItem
	{
		/// <summary>The key type, always EC.</summary>
		public string Kty { get; set; } = null!;

		/// <summary>The curve, always P-256.</summary>
		public string Crv { get; set; } = null!;

		/// <summary>The signing algorithm, always ES256.</summary>
		public string Alg { get; set; } = null!;

		/// <summary>The key use, always sig.</summary>
		public string Use { get; set; } = null!;

		/// <summary>The kid in the header of the snapshots this key signs.</summary>
		public string Kid { get; set; } = null!;

		/// <summary>The x coordinate in base64url.</summary>
		public string X { get; set; } = null!;

		/// <summary>The y coordinate in base64url.</summary>
		public string Y { get; set; } = null!;
	}

	/// <summary>The payload of the key set GET /public/offline/keys serves, signed by a root key the SDK ships with. It holds the public half of every key that signs snapshots.</summary>
	public sealed class OfflineKeySet
	{
		/// <summary>The deployment's game credential issuer. The SDK checks it against its environment.</summary>
		public string Iss { get; set; } = null!;

		/// <summary>Of two key sets signed by one root key the SDK keeps the higher version.</summary>
		public int Version { get; set; }

		/// <summary>The public half of every key that signs snapshots.</summary>
		public OfflineKeySetKeysItem[] Keys { get; set; } = null!;
	}
}
