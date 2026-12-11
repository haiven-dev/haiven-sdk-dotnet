// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>The payload of a chat community membership change.</summary>
	public sealed class WsChatMemberEvent
	{
		/// <summary>The community whose membership changed.</summary>
		public string CommunityId { get; set; } = null!;

		/// <summary>The member who joined or left.</summary>
		public string UserId { get; set; } = null!;

		/// <summary>The member's display name at the time of the change.</summary>
		public string DisplayName { get; set; } = null!;
	}
}
