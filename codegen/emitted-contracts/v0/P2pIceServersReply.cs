// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>One item in iceServers. Servers to pass to RTCPeerConnection.</summary>
	public sealed class P2pIceServersReplyIceServersItem
	{
		/// <summary>STUN and TURN URLs of one server.</summary>
		public string[] Urls { get; set; } = null!;

		/// <summary>The TURN username: absent for STUN.</summary>
		public string? Username { get; set; }

		/// <summary>The TURN password: absent for STUN.</summary>
		public string? Credential { get; set; }
	}

	/// <summary>STUN and TURN servers for the caller's session participation, with when to fetch them again.</summary>
	public sealed class P2pIceServersReply
	{
		/// <summary>Whether direct candidates are allowed: auto allows them and relay-only does not.</summary>
		public string RelayPolicy { get; set; } = null!;

		/// <summary>The time at which this value expires.</summary>
		public string? ExpiresAt { get; set; }

		/// <summary>When to fetch new credentials: null with STUN only.</summary>
		/// <remarks>
		/// Preview 1 published this accessor as object and stored the parsed node.
		/// A compiled caller still binds it. A string node is kept, and its text is
		/// RefreshAfterString. A string assigned here is kept as that text.
		/// </remarks>
		public object? RefreshAfter
		{
			get => _refreshAfterNode ?? _refreshAfterString;
			set
			{
				if (value is string text)
				{
					_refreshAfterString = text;
					_refreshAfterNode = null;
				}
				else if (value is Haiven.Sdk.Json.IHaivenPreviewValue preview)
				{
					if (preview.IsNull)
					{
						_refreshAfterNode = null;
						_refreshAfterString = null;
					}
					else
					{
						_refreshAfterNode = value;
						_refreshAfterString = preview.IsString ? preview.Text : null;
					}
				}
				else
				{
					_refreshAfterNode = value;
					if (value is null) _refreshAfterString = null;
				}
			}
		}

		/// <summary>When to fetch new credentials: null with STUN only.</summary>
		public string? RefreshAfterString
		{
			get => _refreshAfterString;
			set
			{
				_refreshAfterString = value;
				_refreshAfterNode = null;
			}
		}

		private string? _refreshAfterString;
		private object? _refreshAfterNode;

		/// <summary>Servers to pass to RTCPeerConnection.</summary>
		public P2pIceServersReplyIceServersItem[] IceServers { get; set; } = null!;
	}
}
