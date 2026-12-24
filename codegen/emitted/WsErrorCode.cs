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
	public readonly struct WsErrorCode : IEquatable<WsErrorCode>
	{
		public static readonly WsErrorCode Unauthorized = new("unauthorized");
		public static readonly WsErrorCode Forbidden = new("forbidden");
		public static readonly WsErrorCode InternalError = new("internal_error");
		public static readonly WsErrorCode InvalidPayload = new("invalid_payload");
		public static readonly WsErrorCode RoomNotFound = new("room_not_found");
		public static readonly WsErrorCode MessageNotFound = new("message_not_found");
		public static readonly WsErrorCode DbFailed = new("db_failed");
		public static readonly WsErrorCode InvalidToken = new("invalid_token");
		public static readonly WsErrorCode ExpiredToken = new("expired_token");
		public static readonly WsErrorCode UnknownMessageType = new("unknown_message_type");
		public static readonly WsErrorCode RateLimited = new("rate_limited");
		public static readonly WsErrorCode InvalidChannelId = new("invalid_channel_id");
		public static readonly WsErrorCode InvalidCommunityId = new("invalid_community_id");
		public static readonly WsErrorCode InvalidBeforeCommunityId = new("invalid_before_community_id");
		public static readonly WsErrorCode InvalidMessageId = new("invalid_message_id");
		public static readonly WsErrorCode InvalidParentMessageId = new("invalid_parent_message_id");
		public static readonly WsErrorCode InvalidBeforeMessageId = new("invalid_before_message_id");
		public static readonly WsErrorCode InvalidMemberId = new("invalid_member_id");
		public static readonly WsErrorCode InvalidGroupId = new("invalid_group_id");
		public static readonly WsErrorCode InvalidGroupName = new("invalid_group_name");
		public static readonly WsErrorCode InvalidUserId = new("invalid_user_id");
		public static readonly WsErrorCode InvalidLimit = new("invalid_limit");
		public static readonly WsErrorCode InvalidCommunityName = new("invalid_community_name");
		public static readonly WsErrorCode InvalidChannelName = new("invalid_channel_name");
		public static readonly WsErrorCode NotCommunityOwner = new("not_community_owner");
		public static readonly WsErrorCode NotCommunityMember = new("not_community_member");
		public static readonly WsErrorCode NotChannelMember = new("not_channel_member");
		public static readonly WsErrorCode NotMessageAuthor = new("not_message_author");
		public static readonly WsErrorCode ContentRequired = new("content_required");
		public static readonly WsErrorCode ContentTooLong = new("content_too_long");
		/// <summary>The supplied client message ID is invalid.</summary>
		public static readonly WsErrorCode ClientMessageIdInvalid = new("client_message_id_invalid");
		/// <summary>The supplied client message ID conflicts with an existing message.</summary>
		public static readonly WsErrorCode ClientMessageIdConflict = new("client_message_id_conflict");
		public static readonly WsErrorCode CannotRemoveOwner = new("cannot_remove_owner");
		public static readonly WsErrorCode DmSelfForbidden = new("dm_self_forbidden");
		public static readonly WsErrorCode NotFriends = new("not_friends");
		public static readonly WsErrorCode RequestNotFound = new("request_not_found");
		public static readonly WsErrorCode UserNotFound = new("user_not_found");
		public static readonly WsErrorCode ReportReasonInvalid = new("report_reason_invalid");
		public static readonly WsErrorCode ReportSelfForbidden = new("report_self_forbidden");
		public static readonly WsErrorCode ReportLimitReached = new("report_limit_reached");
		public static readonly WsErrorCode MessageNotAccessible = new("message_not_accessible");
		public static readonly WsErrorCode InvalidScope = new("invalid_scope");
		public static readonly WsErrorCode InvalidResourceId = new("invalid_resource_id");
		public static readonly WsErrorCode InvalidRoleId = new("invalid_role_id");
		public static readonly WsErrorCode InvalidRoleName = new("invalid_role_name");
		public static readonly WsErrorCode NoPermissionsProvided = new("no_permissions_provided");
		public static readonly WsErrorCode UnknownPermission = new("unknown_permission");
		public static readonly WsErrorCode PermissionNotInScope = new("permission_not_in_scope");
		public static readonly WsErrorCode UserNotMember = new("user_not_member");
		public static readonly WsErrorCode RoleNotInScope = new("role_not_in_scope");
		public static readonly WsErrorCode RoleNotOwned = new("role_not_owned");
		public static readonly WsErrorCode SystemRoleForbidden = new("system_role_forbidden");
		public static readonly WsErrorCode RoleNotFound = new("role_not_found");
		public static readonly WsErrorCode UnknownAvailability = new("unknown_availability");
		public static readonly WsErrorCode InvalidStatusEmoji = new("invalid_status_emoji");
		public static readonly WsErrorCode StatusTextTooLong = new("status_text_too_long");
		public static readonly WsErrorCode InvalidEmoji = new("invalid_emoji");
		public static readonly WsErrorCode EmojiNotOwned = new("emoji_not_owned");
		public static readonly WsErrorCode AgeAssuranceUnavailable = new("age_assurance_unavailable");
		public static readonly WsErrorCode AgeVerificationRequired = new("age_verification_required");
		public static readonly WsErrorCode ParentalConsentRequired = new("parental_consent_required");
		public static readonly WsErrorCode JurisdictionProhibited = new("jurisdiction_prohibited");
		public static readonly WsErrorCode OwnAgeVerificationRequired = new("own_age_verification_required");
		public static readonly WsErrorCode ChildLiteAccessAvailable = new("child_lite_access_available");
		/// <summary>The player can turn this feature on themselves and has not.</summary>
		public static readonly WsErrorCode PlayerOptInRequired = new("player_opt_in_required");
		public static readonly WsErrorCode ParentalConsentDenied = new("parental_consent_denied");
		public static readonly WsErrorCode ClientClosedRequest = new("client_closed_request");
		public static readonly WsErrorCode SessionNotFound = new("session_not_found");
		public static readonly WsErrorCode PeerNotInSession = new("peer_not_in_session");
		public static readonly WsErrorCode RelayUnavailable = new("relay_unavailable");
		/// <summary>The account is disabled until it is re-enabled.</summary>
		public static readonly WsErrorCode AccountDisabled = new("account_disabled");
		/// <summary>The account is banned until the ban ends or is lifted.</summary>
		public static readonly WsErrorCode AccountBanned = new("account_banned");

		private static readonly HashSet<string> Registered = new()
		{
			"unauthorized",
			"forbidden",
			"internal_error",
			"invalid_payload",
			"room_not_found",
			"message_not_found",
			"db_failed",
			"invalid_token",
			"expired_token",
			"unknown_message_type",
			"rate_limited",
			"invalid_channel_id",
			"invalid_community_id",
			"invalid_before_community_id",
			"invalid_message_id",
			"invalid_parent_message_id",
			"invalid_before_message_id",
			"invalid_member_id",
			"invalid_group_id",
			"invalid_group_name",
			"invalid_user_id",
			"invalid_limit",
			"invalid_community_name",
			"invalid_channel_name",
			"not_community_owner",
			"not_community_member",
			"not_channel_member",
			"not_message_author",
			"content_required",
			"content_too_long",
			"client_message_id_invalid",
			"client_message_id_conflict",
			"cannot_remove_owner",
			"dm_self_forbidden",
			"not_friends",
			"request_not_found",
			"user_not_found",
			"report_reason_invalid",
			"report_self_forbidden",
			"report_limit_reached",
			"message_not_accessible",
			"invalid_scope",
			"invalid_resource_id",
			"invalid_role_id",
			"invalid_role_name",
			"no_permissions_provided",
			"unknown_permission",
			"permission_not_in_scope",
			"user_not_member",
			"role_not_in_scope",
			"role_not_owned",
			"system_role_forbidden",
			"role_not_found",
			"unknown_availability",
			"invalid_status_emoji",
			"status_text_too_long",
			"invalid_emoji",
			"emoji_not_owned",
			"age_assurance_unavailable",
			"age_verification_required",
			"parental_consent_required",
			"jurisdiction_prohibited",
			"own_age_verification_required",
			"child_lite_access_available",
			"player_opt_in_required",
			"parental_consent_denied",
			"client_closed_request",
			"session_not_found",
			"peer_not_in_session",
			"relay_unavailable",
			"account_disabled",
			"account_banned",
		};

		public WsErrorCode(string value) => Value = value;

		/// <summary>The wire string, recognised or not.</summary>
		public string Value { get; }

		/// <summary>Whether this binding was compiled knowing the value. Never a parse gate.</summary>
		public bool IsRecognised => Registered.Contains(Value);

		public bool Equals(WsErrorCode other) => string.Equals(Value, other.Value, StringComparison.Ordinal);
		public override bool Equals(object? obj) => obj is WsErrorCode other && Equals(other);
		public override int GetHashCode() => Value is null ? 0 : StringComparer.Ordinal.GetHashCode(Value);
		public static bool operator ==(WsErrorCode left, WsErrorCode right) => left.Equals(right);
		public static bool operator !=(WsErrorCode left, WsErrorCode right) => !left.Equals(right);

		public static implicit operator WsErrorCode(string value) => new(value);
		public override string ToString() => Value;
	}
}
