// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>The payload of a chat message event.</summary>
	public sealed class WsChatMessageEvent
	{
		/// <summary>The channel the message belongs to.</summary>
		public string ChannelId { get; set; } = null!;

		/// <summary>The message's server-assigned identifier.</summary>
		public string Id { get; set; } = null!;

		/// <summary>The user who wrote the message.</summary>
		public string? AuthorId { get; set; }

		/// <summary>The identifier the sending client assigned, echoed so it can reconcile its optimistic copy.</summary>
		public string? ClientMessageId { get; set; }

		/// <summary>The message this one replies to, when it is a reply.</summary>
		public string? ParentMessageId { get; set; }

		/// <summary>The message body.</summary>
		public string? Content { get; set; }

		/// <summary>When the message was first written.</summary>
		public string? CreatedAt { get; set; }

		/// <summary>When the message was last edited.</summary>
		public string? UpdatedAt { get; set; }
	}
}
