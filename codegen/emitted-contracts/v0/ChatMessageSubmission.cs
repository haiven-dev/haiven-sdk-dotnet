// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>One item in customEmoji. The platform emoji the content writes as &lt;:name:id&gt;, so a client can draw them without another request.</summary>
	public sealed class ChatMessageSubmissionMessageCustomEmojiItem
	{
		/// <summary>The id of the platform emoji. It is the id its &lt;:name:id&gt; token writes.</summary>
		public string Id { get; set; } = null!;

		/// <summary>The human-readable name of this value.</summary>
		public string Name { get; set; } = null!;

		/// <summary>The URL of the emoji's image.</summary>
		public string ImageUrl { get; set; } = null!;
	}

	/// <summary>The message author's user summary at the time the message is sent.</summary>
	public sealed class ChatMessageSubmissionMessageAuthor
	{
		/// <summary>The stable identifier of this value.</summary>
		public string Id { get; set; } = null!;

		/// <summary>The user's username.</summary>
		public string Username { get; set; } = null!;

		/// <summary>The member name shown to other users.</summary>
		public string DisplayName { get; set; } = null!;

		/// <summary>The URL of the user's profile image.</summary>
		public string? ProfileImageUrl { get; set; }

		/// <summary>The item reference of the avatar frame the user has equipped; resolve it against the avatar frame catalog.</summary>
		public string? AvatarFrame { get; set; }
	}

	/// <summary>The accepted chat message projection.</summary>
	public sealed class ChatMessageSubmissionMessage
	{
		/// <summary>The identifier of the user who authored the message.</summary>
		public string? AuthorId { get; set; }

		/// <summary>The message author's user summary at the time the message is sent.</summary>
		public ChatMessageSubmissionMessageAuthor? Author { get; set; }

		/// <summary>The chat channel identifier.</summary>
		public string ChannelId { get; set; } = null!;

		/// <summary>The stable identifier of this value.</summary>
		public string Id { get; set; } = null!;

		/// <summary>The client-generated identifier used for submission correlation.</summary>
		public string? ClientMessageId { get; set; }

		/// <summary>The parent message identifier when this message is a reply.</summary>
		public string? ParentMessageId { get; set; }

		/// <summary>The user-authored message content.</summary>
		public string? Content { get; set; }

		/// <summary>The platform emoji the content writes as &lt;:name:id&gt;, so a client can draw them without another request.</summary>
		public ChatMessageSubmissionMessageCustomEmojiItem[]? CustomEmoji { get; set; }

		/// <summary>The time the value was created.</summary>
		public string? CreatedAt { get; set; }

		/// <summary>The time the value was last updated.</summary>
		public string? UpdatedAt { get; set; }
	}

	/// <summary>The accepted message projection and its current moderation state.</summary>
	public sealed class ChatMessageSubmission
	{
		/// <summary>The accepted chat message projection.</summary>
		public ChatMessageSubmissionMessage? Message { get; set; }

		/// <summary>The server-side safety state governing message visibility.</summary>
		public string ModerationState { get; set; } = null!;
	}
}
