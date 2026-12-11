// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>A signaling message delivered to its recipient, with the sender the server authenticated.</summary>
	public sealed class P2pSignalReceived
	{
		/// <summary>The session both members belong to.</summary>
		public string SessionId { get; set; } = null!;

		/// <summary>The sender as the server authenticated it.</summary>
		public string FromUserId { get; set; } = null!;

		/// <summary>The sender's connection attempt.</summary>
		public string AttemptId { get; set; } = null!;

		/// <summary>The sender's sequence number within the attempt.</summary>
		public int Seq { get; set; }

		/// <summary>The sender's opaque signaling data.</summary>
		public string Data { get; set; } = null!;
	}
}
