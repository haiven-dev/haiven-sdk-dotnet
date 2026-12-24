// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>One item in entitlements. The entitlement records of the answer in its order.</summary>
	public sealed class OfflineEntitlementsSnapshotEntitlementsItem
	{
		/// <summary>The entitlement's code, such as avatar_frame/founder_champion.</summary>
		public string Code { get; set; } = null!;

		/// <summary>The entitlement kind: item, subscription or founder.</summary>
		public string Kind { get; set; } = null!;

		/// <summary>haiven for what Haiven gave the player, game for an item this game defined or lists for access.</summary>
		public string Source { get; set; } = null!;

		/// <summary>The entitlement state. active is the only state today.</summary>
		public string State { get; set; } = null!;

		/// <summary>When the entitlement started.</summary>
		public string ValidFrom { get; set; } = null!;

		/// <summary>When the entitlement ends; null when it does not. A subscription ends offline at this time.</summary>
		public string? ValidTo { get; set; }

		/// <summary>The account's Founder No.; only the founder entitlement carries it.</summary>
		public int? FounderNumber { get; set; }
	}

	/// <summary>The payload of the signed entitlements snapshot a game credential reads from GET /users/me/entitlements. The SDK verifies the ES256 signature against the key set and treats the records as provisional until the next read.</summary>
	public sealed class OfflineEntitlementsSnapshot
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

		/// <summary>When the records were read.</summary>
		public string AsOf { get; set; } = null!;

		/// <summary>The entitlement records of the answer in its order.</summary>
		public OfflineEntitlementsSnapshotEntitlementsItem[] Entitlements { get; set; } = null!;

		internal long? GameId { get; set; }
	}
}
