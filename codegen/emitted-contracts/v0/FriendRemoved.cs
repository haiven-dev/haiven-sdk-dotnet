// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>A friendship or pending friend request the other user deleted.</summary>
	public sealed class FriendRemoved
	{
		/// <summary>The stable identifier of this value.</summary>
		public string Id { get; set; } = null!;
	}
}
