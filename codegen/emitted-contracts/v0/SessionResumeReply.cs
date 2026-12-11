// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>The socket a resumed participation is now bound to.</summary>
	public sealed class SessionResumeReply
	{
		/// <summary>The resumed participation.</summary>
		public string ParticipationId { get; set; } = null!;

		/// <summary>The server-generated WebSocket connection identifier.</summary>
		public string ConnectionId { get; set; } = null!;
	}
}
