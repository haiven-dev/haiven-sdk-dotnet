// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>A server frame that answers one frame the client sent.</summary>
	public sealed class WsServerReply
	{
		/// <summary>The frame discriminator, echoing the type of the frame being answered or naming an auth outcome.</summary>
		public string Type { get; set; } = null!;

		/// <summary>The identifier the client sent on the frame this answers, or the empty string when the server initiated it.</summary>
		public string RequestId { get; set; } = null!;

		/// <summary>Whether the frame this answers was accepted.</summary>
		/// <remarks>
		/// NULLABLE DESPITE BEING REQUIRED. The wire always carries it, but a reader
		/// must be able to ask whether it was there: a non-nullable bool maps an absent
		/// field to false, which classifies every event as a failed reply.
		/// </remarks>
		public bool? Success { get; set; }

		/// <summary>The result body, present when the frame succeeded and the type carries one.</summary>
		public object? Payload { get; set; }

		/// <summary>A machine-readable error code from the published vocabulary, present only when success is false.</summary>
		public string? Error { get; set; }
	}
}
