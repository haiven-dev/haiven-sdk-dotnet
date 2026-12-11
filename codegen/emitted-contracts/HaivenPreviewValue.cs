// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Json
{
	/// <summary>The part of a parsed node a Preview 1 object accessor can copy.</summary>
	internal interface IHaivenPreviewValue
	{
		/// <summary>True when the node is a JSON string.</summary>
		bool IsString { get; }

		/// <summary>True when the node is JSON null.</summary>
		bool IsNull { get; }

		/// <summary>The decoded string. Callers read it only when <see cref="IsString"/> is true.</summary>
		string Text { get; }
	}
}
