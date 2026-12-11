// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>The emoji associated with the user's status.</summary>
	public sealed class PresenceStatusEmoji
	{
		/// <summary>The stable identifier of this value.</summary>
		public string? Id { get; set; }

		/// <summary>The human-readable name of this value.</summary>
		public string Name { get; set; } = null!;

		/// <summary>The URL of the emoji's image, or null for a standard emoji, which is drawn from its character.</summary>
		public string? ImageUrl { get; set; }
	}

	/// <summary>The user's current custom status.</summary>
	public sealed class PresenceStatus
	{
		/// <summary>The emoji associated with the user's status.</summary>
		public PresenceStatusEmoji? Emoji { get; set; }

		/// <summary>The text associated with the user's status.</summary>
		public string Text { get; set; } = null!;

		/// <summary>The time at which this value expires.</summary>
		public string ExpiresAt { get; set; } = null!;
	}

	/// <summary>The user's current availability state.</summary>
	public sealed class PresenceAvailability
	{
		/// <summary>The current state represented by this value.</summary>
		public string State { get; set; } = null!;

		/// <summary>The time at which this value expires.</summary>
		public string ExpiresAt { get; set; } = null!;
	}

	/// <summary>A user's current availability and status.</summary>
	public sealed class Presence
	{
		/// <summary>The user identifier.</summary>
		public string UserId { get; set; } = null!;

		/// <summary>The user's current availability state.</summary>
		public PresenceAvailability? Availability { get; set; }

		/// <summary>The user's current custom status.</summary>
		public PresenceStatus? Status { get; set; }
	}
}
