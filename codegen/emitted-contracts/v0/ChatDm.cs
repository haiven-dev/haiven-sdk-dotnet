// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>The user summary for this chat participant.</summary>
	public sealed class ChatDmFriendUser
	{
		/// <summary>The stable identifier of this value.</summary>
		public string Id { get; set; } = null!;

		/// <summary>The user's username.</summary>
		public string Username { get; set; } = null!;

		/// <summary>The member name shown to other users.</summary>
		public string DisplayName { get; set; } = null!;

		/// <summary>The URL of the user's profile image.</summary>
		public string? ProfileImageUrl { get; set; }

		/// <summary>The item reference of the avatar frame the user has equipped; resolve it against the avatar frame catalog.</summary>
		public string? AvatarFrame { get; set; }
	}

	/// <summary>The other participant in the direct-message channel.</summary>
	public sealed class ChatDmFriend
	{
		/// <summary>The stable identifier of this value.</summary>
		public string Id { get; set; } = null!;

		/// <summary>The user summary for this chat participant.</summary>
		public ChatDmFriendUser? User { get; set; }

		/// <summary>The time the user left the direct-message channel, or null while active.</summary>
		public string LeftAt { get; set; } = null!;
	}

	/// <summary>A direct-message channel and its other participant.</summary>
	public sealed class ChatDm
	{
		/// <summary>The chat channel identifier.</summary>
		public string ChannelId { get; set; } = null!;

		/// <summary>The other participant in the direct-message channel.</summary>
		public ChatDmFriend? Friend { get; set; }

		/// <summary>Whether the direct-message channel is read-only because its members are no longer friends; its history stays readable but sends are refused.</summary>
		public bool ReadOnly { get; set; }
	}
}
