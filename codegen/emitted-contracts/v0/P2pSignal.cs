// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>One signaling message from a session member to another, relayed by the server.</summary>
	public sealed class P2pSignal
	{
		/// <summary>The session both members belong to.</summary>
		public string SessionId { get; set; } = null!;

		/// <summary>The member to deliver the message to.</summary>
		public string ToUserId { get; set; } = null!;

		/// <summary>One connection attempt including an ICE restart.</summary>
		public string AttemptId { get; set; } = null!;

		/// <summary>Rises from 1 within the attempt.</summary>
		public int Seq { get; set; }

		/// <summary>Opaque to the server: at most 4096 bytes.</summary>
		public string Data { get; set; } = null!;
	}
}
