// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>Identifies the SDK transport layer sending the frame; observability metadata and never an authentication input.</summary>
	public sealed class WsAuthRequestSdk
	{
		/// <summary>The SDK distribution name identifying the transport layer sending the frame. Integration health records a name or version over 64 characters as undeclared.</summary>
		public string Name { get; set; } = null!;

		/// <summary>The version of the SDK distribution named by name. Integration health records a name or version over 64 characters as undeclared.</summary>
		public string Version { get; set; } = null!;

		/// <summary>The engine or runtime the SDK runs in; optional. The same values as an analytics batch's context.platform.</summary>
		public string? Platform { get; set; }
	}

	/// <summary>The payload a client sends on an auth frame, on the first handshake or re-authenticating an open socket. A bare token string is accepted in its place.</summary>
	public sealed class WsAuthRequest
	{
		/// <summary>The bearer token. On a re-auth it must resolve to the same identity the socket already authenticated with.</summary>
		public string Token { get; set; } = null!;

		/// <summary>Identifies the SDK transport layer sending the frame; observability metadata and never an authentication input.</summary>
		public WsAuthRequestSdk? Sdk { get; set; }
	}
}
