// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>The advisory result of an embedded policy evaluation, surfaced to the client before the server has decided.</summary>
	public sealed class LocalSafetyAssessment
	{
		/// <summary>Advisory outcome of the local evaluation; never an authoritative allow.</summary>
		public object? Outcome { get; set; } = null!;

		/// <summary>Severity the matched policy rule assigned to this content.</summary>
		public object? EffectiveSeverity { get; set; } = null!;

		/// <summary>Identifier of the policy rule that produced this assessment.</summary>
		public string MatchedRuleId { get; set; } = null!;

		/// <summary>Whether the bundle's default rule produced this assessment because no specific rule matched.</summary>
		public bool DefaultRuleUsed { get; set; }

		/// <summary>SHA-256 digest of the policy bundle that produced this assessment, as lowercase hex.</summary>
		public string BundleSha256 { get; set; } = null!;

		/// <summary>Version label of the policy bundle that produced this assessment.</summary>
		public string PolicyVersion { get; set; } = null!;
	}
}
