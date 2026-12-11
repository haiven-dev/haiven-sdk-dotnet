// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>Every frame a client sends over the /v0/ws socket.</summary>
	public sealed class WsClientFrame
	{
		/// <summary>The frame discriminator, such as chat.send or ping. Clients must accept a type minted after they shipped rather than treating it as a protocol error.</summary>
		public string Type { get; set; } = null!;

		/// <summary>An identifier the client chooses to correlate this frame with the reply that answers it.</summary>
		public string? RequestId { get; set; }

		/// <summary>The frame body, whose shape is determined by the type field.</summary>
		public object? Payload { get; set; }
	}
}
