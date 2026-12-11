// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>A notification lookup request.</summary>
	public sealed class NotificationGetRequest
	{
		/// <summary>The stable identifier of this value.</summary>
		public string Id { get; set; } = null!;
	}
}
