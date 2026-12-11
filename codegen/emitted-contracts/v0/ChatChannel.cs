// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>A chat channel visible to a gaming client.</summary>
	public sealed class ChatChannel
	{
		/// <summary>The chat community identifier.</summary>
		public string CommunityId { get; set; } = null!;

		/// <summary>The chat channel identifier.</summary>
		public string ChannelId { get; set; } = null!;

		/// <summary>The identifier of the user who created the channel.</summary>
		public string CreatedByUserId { get; set; } = null!;

		/// <summary>The human-readable name of this channel.</summary>
		public string Name { get; set; } = null!;

		/// <summary>The category used to group the channel.</summary>
		public string Category { get; set; } = null!;

		/// <summary>The display order of the channel within its category.</summary>
		public int Position { get; set; }

		/// <summary>Whether the recipient may post in this channel. Set only on an event sent to one user: chat.channel when the channel becomes theirs to see and chat.channel.updated when their right to post in it changes.</summary>
		public bool? CanSend { get; set; }
	}
}
