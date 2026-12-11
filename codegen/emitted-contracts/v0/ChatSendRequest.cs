// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>A request to submit a chat message.</summary>
	public sealed class ChatSendRequest
	{
		/// <summary>The chat channel identifier.</summary>
		public string ChannelId { get; set; } = null!;

		/// <summary>The parent message identifier when this message is a reply.</summary>
		public string? ParentMessageId { get; set; }

		/// <summary>The sender's own id for this message (at most 128 characters). It is the deduplication key: a resend with the same id (for example after a reconnect) returns the message already sent instead of a duplicate. The same id for a different channel or parent or content is client_message_id_conflict.</summary>
		public string? ClientMessageId { get; set; }

		/// <summary>The user-authored message content.</summary>
		public string Content { get; set; } = null!;
	}
}
