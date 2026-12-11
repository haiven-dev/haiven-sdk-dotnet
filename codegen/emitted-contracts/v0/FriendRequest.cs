// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>A pending friend request and the other user it involves.</summary>
	public sealed class FriendRequest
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
	}
}
