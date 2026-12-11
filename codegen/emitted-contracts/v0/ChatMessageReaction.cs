// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>The player who added or removed the reaction.</summary>
	public sealed class ChatMessageReactionUser
	{
		/// <summary>The stable identifier of this value.</summary>
		public string Id { get; set; } = null!;

		/// <summary>The member name shown to other users.</summary>
		public string DisplayName { get; set; } = null!;
	}

	/// <summary>The emoji of the reaction.</summary>
	public sealed class ChatMessageReactionEmoji
	{
		/// <summary>The stable identifier of this value.</summary>
		public string? Id { get; set; }

		/// <summary>The human-readable name of this value.</summary>
		public string Name { get; set; } = null!;

		/// <summary>The URL of the emoji's image, or null for a standard emoji, which is drawn from its character.</summary>
		public string? ImageUrl { get; set; }
	}

	/// <summary>A reaction a player added to or removed from a chat message, sent to the channel's members.</summary>
	public sealed class ChatMessageReaction
	{
		/// <summary>The chat channel identifier.</summary>
		public string ChannelId { get; set; } = null!;

		/// <summary>The chat message identifier.</summary>
		public string MessageId { get; set; } = null!;

		/// <summary>The emoji of the reaction.</summary>
		public ChatMessageReactionEmoji? Emoji { get; set; }

		/// <summary>The player who added or removed the reaction.</summary>
		public ChatMessageReactionUser? User { get; set; }

		/// <summary>Whether the player added the reaction; false when they removed it.</summary>
		public bool Added { get; set; }
	}
}
