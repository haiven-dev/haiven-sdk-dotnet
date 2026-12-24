// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>A visible update to a chat community.</summary>
	public sealed class ChatCommunityUpdate
	{
		/// <summary>The chat community identifier.</summary>
		public string CommunityId { get; set; } = null!;

		/// <summary>The human-readable name of this value.</summary>
		public string Name { get; set; } = null!;

		/// <summary>The URL of the chat community icon, or null when it has no icon.</summary>
		public string IconUrl { get; set; } = null!;

		/// <summary>The URL of the chat community cover image, or null when it has no cover.</summary>
		public string CoverUrl { get; set; } = null!;

		/// <summary>The player who owns the chat community, or null when a studio owns it.</summary>
		public string? OwnerUserId { get; set; }
	}
}
