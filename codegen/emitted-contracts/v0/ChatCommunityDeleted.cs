// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>A chat community its owner deleted; the last event it sends before its subscribers are dropped.</summary>
	public sealed class ChatCommunityDeleted
	{
		/// <summary>The chat community identifier.</summary>
		public string CommunityId { get; set; } = null!;
	}
}
