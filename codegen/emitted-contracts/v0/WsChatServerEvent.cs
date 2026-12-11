// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>The payload of a chat community update.</summary>
	public sealed class WsChatServerEvent
	{
		/// <summary>The community this event is about.</summary>
		public string CommunityId { get; set; } = null!;

		/// <summary>The community's display name after the update.</summary>
		public string Name { get; set; } = null!;

		/// <summary>The community's icon, or null when it has none.</summary>
		public string? IconUrl { get; set; }
	}
}
