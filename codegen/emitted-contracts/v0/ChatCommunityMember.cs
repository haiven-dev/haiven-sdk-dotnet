// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>The user summary for this chat participant.</summary>
	public sealed class ChatCommunityMemberUser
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

	/// <summary>A member of a chat community.</summary>
	public sealed class ChatCommunityMember
	{
		/// <summary>The chat community identifier.</summary>
		public string CommunityId { get; set; } = null!;

		/// <summary>The user identifier.</summary>
		public string UserId { get; set; } = null!;

		/// <summary>The user summary for this chat participant.</summary>
		public ChatCommunityMemberUser? User { get; set; }

		/// <summary>The number of active members in the community after this membership change.</summary>
		public int MemberCount { get; set; }
	}
}
