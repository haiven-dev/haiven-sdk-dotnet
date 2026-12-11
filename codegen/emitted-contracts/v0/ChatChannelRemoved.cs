// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>A community channel the recipient can no longer see, because its view setting or their roles or groups changed. The server has stopped sending its messages.</summary>
	public sealed class ChatChannelRemoved
	{
		/// <summary>The chat community identifier.</summary>
		public string CommunityId { get; set; } = null!;

		/// <summary>The chat channel identifier.</summary>
		public string ChannelId { get; set; } = null!;
	}
}
