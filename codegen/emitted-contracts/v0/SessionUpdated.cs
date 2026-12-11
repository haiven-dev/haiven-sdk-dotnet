// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>The host changed the session's state, visibility or metadata.</summary>
	public sealed class SessionUpdated
	{
		/// <summary>The session.</summary>
		public string SessionId { get; set; } = null!;

		/// <summary>Whether the session takes joins: open does and locked does not.</summary>
		public string State { get; set; } = null!;

		/// <summary>Who may find and join the session.</summary>
		public string Visibility { get; set; } = null!;

		/// <summary>The most members the session holds.</summary>
		public int MaxMembers { get; set; }

		/// <summary>The six-character code of a private session: null otherwise.</summary>
		/// <remarks>
		/// Preview 1 published this accessor as object and stored the parsed node.
		/// A compiled caller still binds it. A string node is kept, and its text is
		/// JoinCodeString. A string assigned here is kept as that text.
		/// </remarks>
		public object? JoinCode
		{
			get => _joinCodeNode ?? _joinCodeString;
			set
			{
				if (value is string text)
				{
					_joinCodeString = text;
					_joinCodeNode = null;
				}
				else if (value is Haiven.Sdk.Json.IHaivenPreviewValue preview)
				{
					if (preview.IsNull)
					{
						_joinCodeNode = null;
						_joinCodeString = null;
					}
					else
					{
						_joinCodeNode = value;
						_joinCodeString = preview.IsString ? preview.Text : null;
					}
				}
				else
				{
					_joinCodeNode = value;
					if (value is null) _joinCodeString = null;
				}
			}
		}

		/// <summary>The six-character code of a private session: null otherwise.</summary>
		public string? JoinCodeString
		{
			get => _joinCodeString;
			set
			{
				_joinCodeString = value;
				_joinCodeNode = null;
			}
		}

		private string? _joinCodeString;
		private object? _joinCodeNode;

		/// <summary>The game's own key and value pairs.</summary>
		public object Metadata { get; set; } = null!;
	}
}
