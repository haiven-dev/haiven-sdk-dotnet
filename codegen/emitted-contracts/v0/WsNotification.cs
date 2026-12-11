// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>A stored notification belonging to the authenticated user.</summary>
	public sealed class WsNotification
	{
		/// <summary>The notification's server-assigned identifier.</summary>
		public string Id { get; set; } = null!;

		/// <summary>The user the notification belongs to.</summary>
		public string UserId { get; set; } = null!;

		/// <summary>The notification's category, one of chat, user or general.</summary>
		public string Kind { get; set; } = null!;

		/// <summary>The notification's sub-category within its kind.</summary>
		public string Variety { get; set; } = null!;

		/// <summary>The notification's headline, or null when it has none.</summary>
		public string? Title { get; set; }

		/// <summary>The notification's message text, or null when it has none.</summary>
		public string? Body { get; set; }

		/// <summary>The notification's structured detail as base64-encoded JSON, or null when it has none.</summary>
		public string? Data { get; set; }

		/// <summary>Whether the user has read the notification, or null when it was never set.</summary>
		public bool? IsRead { get; set; }

		/// <summary>When the notification was written, or null when it was never set.</summary>
		public string? CreatedAt { get; set; }

		/// <summary>When the notification was last changed, or null when it was never set.</summary>
		public string? UpdatedAt { get; set; }
	}
}
