// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>The platform Message of the Day, sent once to a signed-in SDK connection right after auth.success while an admin-authored message is active. Web clients do not receive it.</summary>
	public sealed class Motd
	{
		/// <summary>The stable identifier of the message; a client that already showed it can skip it.</summary>
		public string Id { get; set; } = null!;

		/// <summary>A short heading for the message; absent when it has none.</summary>
		public string? Title { get; set; }

		/// <summary>The message text to show the player.</summary>
		public string Body { get; set; } = null!;

		/// <summary>An absolute https link for the message's call to action; absent when it has none.</summary>
		public string? Url { get; set; }

		/// <summary>When the message started being shown.</summary>
		public string StartsAt { get; set; } = null!;

		/// <summary>When the message stops being shown; absent while it runs until an admin deactivates it.</summary>
		public string? EndsAt { get; set; }
	}
}
