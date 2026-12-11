// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>One item in map. Every known surface and code pair with the guidance id it resolves to.</summary>
	public sealed class ErrorGuidanceMapItem
	{
		/// <summary>Where a code was observed. rest is the error envelope code of an HTTP response, ws the error field of a WebSocket reply, ws-close a socket close written as close-code:reason, sdk a client-side code from sdk-error-code, and http-status the status of an HTTP failure that carried no error envelope.</summary>
		public string Surface { get; set; } = null!;

		/// <summary>The code as the surface carries it: a snake_case code, close-code:reason for ws-close, or a three-digit status for http-status.</summary>
		public string Code { get; set; } = null!;

		/// <summary>The additive reason a refusal carried. A mapping with a reason is more specific than the one for the same code without it; a client that receives an unlisted reason uses the mapping without one.</summary>
		public string? Reason { get; set; }

		/// <summary>A stable guidance id: an area and a slug joined by a dot, or the fallback id unknown-code.</summary>
		public string Guidance { get; set; } = null!;

		/// <summary>Whether the pair has a bespoke mapping or inherits its category's guidance.</summary>
		public string Via { get; set; } = null!;

		/// <summary>The category the pair belongs to, present when via is category.</summary>
		public string? Category { get; set; }
	}

	/// <summary>Present when the record is withdrawn. Its id stays reserved and is never reused.</summary>
	public sealed class ErrorGuidanceRecordsItemTombstone
	{
		/// <summary>Why the record was withdrawn.</summary>
		public string Reason { get; set; } = null!;

		/// <summary>The record that took over, when there is one.</summary>
		public string? ReplacedBy { get; set; }
	}

	/// <summary>One item in records. Every guidance record, active or tombstoned, in authored order.</summary>
	public sealed class ErrorGuidanceRecordsItem
	{
		/// <summary>A stable guidance id: an area and a slug joined by a dot, or the fallback id unknown-code.</summary>
		public string Id { get; set; } = null!;

		/// <summary>One sentence saying what happened, for a developer.</summary>
		public string What { get; set; } = null!;

		/// <summary>The usual reasons it happens.</summary>
		public string Cause { get; set; } = null!;

		/// <summary>The single most useful thing to do next. It never contains a token, key or secret.</summary>
		public string NextStep { get; set; } = null!;

		/// <summary>What kind of step resolves the error: change configuration, sign the player in again, retry later, report it to Haiven, or wait for something outside the game.</summary>
		public string Action { get; set; } = null!;

		/// <summary>The docs path and anchor that explain this record. A client prefixes it with the docs origin of the configured environment from the setup manifest.</summary>
		public string Docs { get; set; } = null!;

		/// <summary>A haiven CLI command that diagnoses or fixes the error, when there is one.</summary>
		public string? Cli { get; set; }

		/// <summary>The Studio anchor id where the developer fixes the error, when there is one.</summary>
		public string? Studio { get; set; }

		/// <summary>Present when the record is withdrawn. Its id stays reserved and is never reused.</summary>
		public ErrorGuidanceRecordsItemTombstone? Tombstone { get; set; }
	}

	/// <summary>One item in categories. The coarse categories that give a code without a bespoke record its guidance.</summary>
	public sealed class ErrorGuidanceCategoriesItem
	{
		/// <summary>The category name.</summary>
		public string Id { get; set; } = null!;

		/// <summary>The guidance id every code in this category resolves to unless it has a bespoke mapping.</summary>
		public string Guidance { get; set; } = null!;
	}

	/// <summary>The guidance table SDKs, the CLI and the docs compile in: what each error code means for a developer, what to do next, and where the docs explain it, keyed by surface and code.</summary>
	public sealed class ErrorGuidance
	{
		/// <summary>The guidance line this table belongs to.</summary>
		public object? GuidanceVersion { get; set; } = null!;

		/// <summary>The guidance id a client uses for any surface and code pair the map does not list, including codes minted after it was built.</summary>
		public string Fallback { get; set; } = null!;

		/// <summary>The coarse categories that give a code without a bespoke record its guidance.</summary>
		public ErrorGuidanceCategoriesItem[] Categories { get; set; } = null!;

		/// <summary>Every guidance record, active or tombstoned, in authored order.</summary>
		public ErrorGuidanceRecordsItem[] Records { get; set; } = null!;

		/// <summary>Every known surface and code pair with the guidance id it resolves to.</summary>
		public ErrorGuidanceMapItem[] Map { get; set; } = null!;
	}
}
