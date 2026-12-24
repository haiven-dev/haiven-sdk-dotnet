// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>One item in items. The item records of the answer in its order.</summary>
	public sealed class OfflineInventorySnapshotItemsItem
	{
		/// <summary>The item reference, such as game_item/zr_neon_skin.</summary>
		public string Ref { get; set; } = null!;

		/// <summary>The item kind. Absent in a snapshot: only a web bearer's answer carries it.</summary>
		public string? Kind { get; set; }

		/// <summary>haiven for what Haiven gave the player, game for an item this game defined or lists for access.</summary>
		public string Source { get; set; } = null!;

		/// <summary>Whether quantity is a balance the game spends. A durable item has quantity 1.</summary>
		public bool Consumable { get; set; }

		/// <summary>How many units the player holds.</summary>
		public int Quantity { get; set; }

		/// <summary>Who may spend the consumable: client or server. The SDK spends offline only when it is client.</summary>
		public string? ConsumeAccess { get; set; }
	}

	/// <summary>The payload of the signed inventory snapshot a game credential reads from GET /users/me/inventory. The SDK may spend consumables from it only until consumableUseUntil.</summary>
	public sealed class OfflineInventorySnapshot
	{
		/// <summary>The deployment's game credential issuer.</summary>
		public string Iss { get; set; } = null!;

		/// <summary>Always haiven-offline. A game credential carries the API's audience instead.</summary>
		public string Aud { get; set; } = null!;

		/// <summary>The player's account id.</summary>
		public string Sub { get; set; } = null!;

		/// <summary>The public App ID of the game the snapshot is for. Absent on a snapshot signed before this name was added.</summary>
		public long? AppId { get; set; }

		/// <summary>The integration of the game credential the snapshot was signed for.</summary>
		public string IntegrationId { get; set; } = null!;

		/// <summary>The id (jti) of that game credential.</summary>
		public string CredentialId { get; set; } = null!;

		/// <summary>When the snapshot was signed in seconds since the Unix epoch.</summary>
		public int Iat { get; set; }

		/// <summary>How old the snapshot gets before the SDK reads a fresh one.</summary>
		public int RefreshAfterSeconds { get; set; }

		/// <summary>Which records the snapshot holds. The SDK does not use a snapshot whose domain it does not know.</summary>
		public string Domain { get; set; } = null!;

		/// <summary>The payload version. The SDK does not use a snapshot whose version is higher than it knows.</summary>
		public int SchemaVersion { get; set; }

		/// <summary>The revision of the records: the ETag of the answer the snapshot came in.</summary>
		public string Revision { get; set; } = null!;

		/// <summary>The rule for durable records offline: none and display unlock nothing and provisional_use unlocks content until the next read. The SDK reads an unknown rule as none.</summary>
		public string OfflineUse { get; set; } = null!;

		/// <summary>Until when in seconds since the Unix epoch the game may spend consumables from this snapshot.</summary>
		public int ConsumableUseUntil { get; set; }

		/// <summary>The item records of the answer in its order.</summary>
		public OfflineInventorySnapshotItemsItem[] Items { get; set; } = null!;

		internal long? GameId { get; set; }
	}
}
