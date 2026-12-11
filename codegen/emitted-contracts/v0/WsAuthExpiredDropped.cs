// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>One item in types. Discarded frame counts grouped by WebSocket message type.</summary>
	public sealed class WsAuthExpiredDroppedTypesItem
	{
		/// <summary>The WebSocket message type represented by this value.</summary>
		/// <remarks>Open vocabulary WsMessageTypeV0: recognised values are in the emitted vocabulary; never reject one that is not.</remarks>
		public string Type { get; set; } = null!;

		/// <summary>The number of values represented by this object.</summary>
		public int Count { get; set; }
	}

	/// <summary>Frames discarded after a WebSocket session expired.</summary>
	public sealed class WsAuthExpiredDropped
	{
		/// <summary>The number of values represented by this object.</summary>
		public int Count { get; set; }

		/// <summary>Discarded frame counts grouped by WebSocket message type.</summary>
		public WsAuthExpiredDroppedTypesItem[] Types { get; set; } = null!;

		/// <summary>The request identifiers of discarded client frames when available.</summary>
		public string[] RequestIds { get; set; } = null!;

		/// <summary>Whether additional discarded-frame details were omitted.</summary>
		public bool Truncated { get; set; }
	}
}
