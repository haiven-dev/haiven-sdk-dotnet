// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	// A list of user notifications.
	using NotificationList = System.Collections.Generic.List<NotificationListItem>;

	public sealed class NotificationListItem
	{
		/// <summary>The stable identifier of this value.</summary>
		public string Id { get; set; } = null!;

		/// <summary>The user identifier.</summary>
		public string UserId { get; set; } = null!;

		/// <summary>The notification category used for grouping and read state.</summary>
		public string Kind { get; set; } = null!;

		/// <summary>The presentation variant used for the notification.</summary>
		public string Variety { get; set; } = null!;

		/// <summary>The notification title shown to the user.</summary>
		public string Title { get; set; } = null!;

		/// <summary>The notification body shown to the user.</summary>
		public string Body { get; set; } = null!;

		/// <summary>Opaque application data encoded for JSON transport.</summary>
		public string Data { get; set; } = null!;

		/// <summary>Whether the user has read the notification.</summary>
		public bool IsRead { get; set; }

		/// <summary>The time the value was created.</summary>
		public string CreatedAt { get; set; } = null!;

		/// <summary>The time the value was last updated.</summary>
		public string UpdatedAt { get; set; } = null!;
	}
}
