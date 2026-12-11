// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>A recipient's acknowledgement of one signaling message.</summary>
	public sealed class P2pSignalAck
	{
		/// <summary>The session both members belong to.</summary>
		public string SessionId { get; set; } = null!;

		/// <summary>The original sender of the acknowledged message.</summary>
		public string ToUserId { get; set; } = null!;

		/// <summary>The attempt of the acknowledged message.</summary>
		public string AttemptId { get; set; } = null!;

		/// <summary>The sequence number of the acknowledged message.</summary>
		public int Seq { get; set; }
	}
}
