// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>A member or game-defined global chat was declared in a peer-to-peer session. The payload carries kind, and key when the chat is global.</summary>
	public sealed class SessionChatDeclared
	{
		/// <summary>The session.</summary>
		public string SessionId { get; set; } = null!;

		/// <summary>The new session chat channel.</summary>
		public string ChatChannelId { get; set; } = null!;

		/// <summary>The kind of chat declared.</summary>
		public string Kind { get; set; } = null!;

		/// <summary>The key of a game-defined global chat.</summary>
		public string? Key { get; set; }

		/// <summary>Every member of the chat in user ID order. The declaring player is one of them.</summary>
		public string[] MemberUserIds { get; set; } = null!;
	}
}
