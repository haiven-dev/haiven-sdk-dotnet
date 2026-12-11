// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>The payload a client sends on a chat.send frame, posting a message to a channel.</summary>
	public sealed class WsChatSendRequest
	{
		/// <summary>The channel to post the message to.</summary>
		public string ChannelId { get; set; } = null!;

		/// <summary>The message text.</summary>
		public string Content { get; set; } = null!;

		/// <summary>The message this one replies to, omitted when it is not a reply.</summary>
		public string? ParentMessageId { get; set; }

		/// <summary>An identifier the client chooses to recognise its own message on the broadcast that follows.</summary>
		public string? ClientMessageId { get; set; }
	}
}
