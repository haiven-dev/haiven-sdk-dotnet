// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>The user's self-set status.</summary>
	public sealed class WsPresenceEventStatus
	{
		/// <summary>The status emoji, or the empty string when there is none.</summary>
		public string Emoji { get; set; } = null!;

		/// <summary>The status text, or the empty string when there is none.</summary>
		public string Text { get; set; } = null!;

		/// <summary>When this status lapses, or null when it does not.</summary>
		public string? ExpiresAt { get; set; }
	}

	/// <summary>Whether the user is reachable, and until when.</summary>
	public sealed class WsPresenceEventAvailability
	{
		/// <summary>The availability state.</summary>
		public string State { get; set; } = null!;

		/// <summary>When this availability lapses, or null when it does not.</summary>
		public string? ExpiresAt { get; set; }
	}

	/// <summary>The payload of a presence update.</summary>
	public sealed class WsPresenceEvent
	{
		/// <summary>The user whose presence changed.</summary>
		public string UserId { get; set; } = null!;

		/// <summary>Whether the user is reachable, and until when.</summary>
		public WsPresenceEventAvailability? Availability { get; set; }

		/// <summary>The user's self-set status.</summary>
		public WsPresenceEventStatus? Status { get; set; }
	}
}
