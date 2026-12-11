// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>The emoji associated with the user's status.</summary>
	public sealed class FriendRelationshipPresenceStatusEmoji
	{
		/// <summary>The stable identifier of this value.</summary>
		public string? Id { get; set; }

		/// <summary>The human-readable name of this value.</summary>
		public string Name { get; set; } = null!;

		/// <summary>The URL of the emoji's image, or null for a standard emoji, which is drawn from its character.</summary>
		public string? ImageUrl { get; set; }
	}

	/// <summary>The user's current custom status.</summary>
	public sealed class FriendRelationshipPresenceStatus
	{
		/// <summary>The emoji associated with the user's status.</summary>
		public FriendRelationshipPresenceStatusEmoji? Emoji { get; set; }

		/// <summary>The text associated with the user's status.</summary>
		public string Text { get; set; } = null!;

		/// <summary>The time at which this value expires.</summary>
		public string ExpiresAt { get; set; } = null!;
	}

	/// <summary>The user's current availability state.</summary>
	public sealed class FriendRelationshipPresenceAvailability
	{
		/// <summary>The current state represented by this value.</summary>
		public string State { get; set; } = null!;

		/// <summary>The time at which this value expires.</summary>
		public string ExpiresAt { get; set; } = null!;
	}

	/// <summary>The friend's current availability and status.</summary>
	public sealed class FriendRelationshipPresence
	{
		/// <summary>The user identifier.</summary>
		public string UserId { get; set; } = null!;

		/// <summary>The user's current availability state.</summary>
		public FriendRelationshipPresenceAvailability? Availability { get; set; }

		/// <summary>The user's current custom status.</summary>
		public FriendRelationshipPresenceStatus? Status { get; set; }
	}

	/// <summary>An accepted friendship as seen by one of its two users.</summary>
	public sealed class FriendRelationship
	{
		/// <summary>The stable identifier of this value.</summary>
		public string Id { get; set; } = null!;

		/// <summary>The identifier of the other user in the friendship or friend request.</summary>
		public string FriendId { get; set; } = null!;

		/// <summary>The user's username.</summary>
		public string Username { get; set; } = null!;

		/// <summary>The member name shown to other users.</summary>
		public string DisplayName { get; set; } = null!;

		/// <summary>The URL of the user's profile image.</summary>
		public string ProfileImageUrl { get; set; } = null!;

		/// <summary>The item reference of the avatar frame the user has equipped; resolve it against the avatar frame catalog.</summary>
		public string AvatarFrame { get; set; } = null!;

		/// <summary>The time the value was created.</summary>
		public string CreatedAt { get; set; } = null!;

		/// <summary>The viewing user's display order for this friend.</summary>
		public int SortOrder { get; set; }

		/// <summary>Whether the viewing user has marked this friend as a favorite.</summary>
		public bool Favorite { get; set; }

		/// <summary>The friend's current availability and status.</summary>
		public FriendRelationshipPresence? Presence { get; set; }
	}
}
