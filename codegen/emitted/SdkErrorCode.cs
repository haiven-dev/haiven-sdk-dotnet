// Generated from the published Haiven contract schemas — do not edit by hand.
//
// The values are the `x-extensible-enum` published for this vocabulary in the
// Haiven contract schemas.
//
// The set is open: an unrecognised value is one this binding predates, not an
// invalid one. Never reject on it.

using System;
using System.Collections.Generic;

namespace Haiven.Wire
{
	public readonly struct SdkErrorCode : IEquatable<SdkErrorCode>
	{
		public static readonly SdkErrorCode ConfigMissingIntegrationId = new("config_missing_integration_id");
		public static readonly SdkErrorCode ConfigInvalidBaseUrl = new("config_invalid_base_url");
		public static readonly SdkErrorCode ConfigEnvironmentUnknown = new("config_environment_unknown");
		public static readonly SdkErrorCode EnvironmentNotAvailable = new("environment_not_available");
		public static readonly SdkErrorCode RedirectUriLocalhost = new("redirect_uri_localhost");
		public static readonly SdkErrorCode RedirectPortInUse = new("redirect_port_in_use");
		public static readonly SdkErrorCode LoginCancelled = new("login_cancelled");
		public static readonly SdkErrorCode LoginTimeout = new("login_timeout");
		public static readonly SdkErrorCode CallbackNotDelivered = new("callback_not_delivered");
		public static readonly SdkErrorCode StateMismatch = new("state_mismatch");
		public static readonly SdkErrorCode InvalidCredential = new("invalid_credential");
		public static readonly SdkErrorCode RealtimeOpenedBeforeConnect = new("realtime_opened_before_connect");
		public static readonly SdkErrorCode MainThreadRequired = new("main_thread_required");
		public static readonly SdkErrorCode TransportUnreachable = new("transport_unreachable");
		/// <summary>The SDK cannot identify the game because its environment ID is missing or invalid.</summary>
		public static readonly SdkErrorCode ConfigInvalidEnvironmentId = new("config_invalid_environment_id");

		private static readonly HashSet<string> Registered = new()
		{
			"config_missing_integration_id",
			"config_invalid_base_url",
			"config_environment_unknown",
			"environment_not_available",
			"redirect_uri_localhost",
			"redirect_port_in_use",
			"login_cancelled",
			"login_timeout",
			"callback_not_delivered",
			"state_mismatch",
			"invalid_credential",
			"realtime_opened_before_connect",
			"main_thread_required",
			"transport_unreachable",
			"config_invalid_environment_id",
		};

		public SdkErrorCode(string value) => Value = value;

		/// <summary>The wire string, recognised or not.</summary>
		public string Value { get; }

		/// <summary>Whether this binding was compiled knowing the value. Never a parse gate.</summary>
		public bool IsRecognised => Registered.Contains(Value);

		public bool Equals(SdkErrorCode other) => string.Equals(Value, other.Value, StringComparison.Ordinal);
		public override bool Equals(object? obj) => obj is SdkErrorCode other && Equals(other);
		public override int GetHashCode() => Value is null ? 0 : StringComparer.Ordinal.GetHashCode(Value);
		public static bool operator ==(SdkErrorCode left, SdkErrorCode right) => left.Equals(right);
		public static bool operator !=(SdkErrorCode left, SdkErrorCode right) => !left.Equals(right);

		public static implicit operator SdkErrorCode(string value) => new(value);
		public override string ToString() => Value;
	}
}
