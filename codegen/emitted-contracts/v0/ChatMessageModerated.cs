// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>A moderation decision made after the send or edit reply changed a message's state, sent only to its author's open sockets. It carries the author's own clientMessageId so the client can match it to the message it sent.</summary>
	public sealed class ChatMessageModerated
	{
		/// <summary>The chat message identifier.</summary>
		public string MessageId { get; set; } = null!;

		/// <summary>The chat channel identifier.</summary>
		public string ChannelId { get; set; } = null!;

		/// <summary>The parent message identifier when this message is a reply.</summary>
		public string? ParentMessageId { get; set; }

		/// <summary>The client-generated identifier used for submission correlation.</summary>
		public string? ClientMessageId { get; set; }

		/// <summary>The server-side safety state governing message visibility.</summary>
		public string ModerationState { get; set; } = null!;
	}
}
