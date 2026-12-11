// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>The SDK identity reported by the connecting client when available.</summary>
	public sealed class WsHandshakeSdk
	{
		/// <summary>The SDK distribution name identifying the transport layer sending the frame. Integration health records a name or version over 64 characters as undeclared.</summary>
		public string Name { get; set; } = null!;

		/// <summary>The version of the SDK distribution named by name. Integration health records a name or version over 64 characters as undeclared.</summary>
		public string Version { get; set; } = null!;

		/// <summary>The engine or runtime the SDK runs in; optional. The same values as an analytics batch's context.platform.</summary>
		public string? Platform { get; set; }
	}

	/// <summary>The gaming surface contract selected for this connection.</summary>
	public sealed class WsHandshakeContract
	{
		/// <summary>The stable API surface selected for this connection.</summary>
		public string Surface { get; set; } = null!;

		/// <summary>The selected compatibility major for the API surface.</summary>
		public int SurfaceMajor { get; set; }

		/// <summary>The exact selected revision within the surface major.</summary>
		public string SurfaceRevision { get; set; } = null!;

		/// <summary>The SHA-256 digest of the selected surface description.</summary>
		public string DescriptionDigest { get; set; } = null!;

		/// <summary>The optional protocol capabilities selected for this connection.</summary>
		public string[] Capabilities { get; set; } = null!;

		/// <summary>The WebSocket subprotocol selected for this connection.</summary>
		public string Subprotocol { get; set; } = null!;
	}

	/// <summary>The negotiated contract and optional SDK identity for a WebSocket connection.</summary>
	public sealed class WsHandshake
	{
		/// <summary>The server-generated WebSocket connection identifier.</summary>
		public string ConnectionId { get; set; } = null!;

		/// <summary>The gaming surface contract selected for this connection.</summary>
		public WsHandshakeContract? Contract { get; set; }

		/// <summary>The SDK identity reported by the connecting client when available.</summary>
		public WsHandshakeSdk? Sdk { get; set; }
	}
}
