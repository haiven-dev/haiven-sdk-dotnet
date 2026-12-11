// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>The payload of a chat channel event.</summary>
	public sealed class WsChatChannelEvent
	{
		/// <summary>The community the channel belongs to.</summary>
		public string CommunityId { get; set; } = null!;

		/// <summary>The channel this event is about.</summary>
		public string ChannelId { get; set; } = null!;

		/// <summary>The user who created the channel.</summary>
		public string CreatedByUserId { get; set; } = null!;

		/// <summary>The channel name, or null when it has none.</summary>
		public string? Name { get; set; }

		/// <summary>The category the channel is grouped under, or null when it is ungrouped.</summary>
		public string? Category { get; set; }

		/// <summary>The channel's sort position within its category, or null when unordered.</summary>
		public int? Position { get; set; }
	}
}
