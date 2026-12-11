// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>A change to the signed-in player's stored age-gate status, sent to their open sockets.</summary>
	public sealed class AgegateUpdated
	{
		/// <summary>The stored age band: digital-minor, digital-youth or digital-adult. Absent when none is stored.</summary>
		public string? Band { get; set; }

		/// <summary>How the stored age was established: unverified, pending, verified or failed.</summary>
		public string AssuranceState { get; set; } = null!;

		/// <summary>When the stored band was verified.</summary>
		public string? VerifiedAt { get; set; }

		/// <summary>When a new parental consent may be requested, while a failed one locks the account.</summary>
		public string? ConsentRetryAt { get; set; }

		/// <summary>What changed the status, such as challenge_passed or verification_failed. New values may be added.</summary>
		public string Reason { get; set; } = null!;
	}
}
