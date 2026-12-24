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
	public readonly struct ErrorCode : IEquatable<ErrorCode>
	{
		public static readonly ErrorCode Unauthorized = new("unauthorized");
		public static readonly ErrorCode Forbidden = new("forbidden");
		public static readonly ErrorCode BadRequest = new("bad_request");
		public static readonly ErrorCode InternalError = new("internal_error");
		public static readonly ErrorCode InvalidJson = new("invalid_json");
		public static readonly ErrorCode FailedToDecodeJson = new("failed_to_decode_json");
		public static readonly ErrorCode RequestBodyTooLarge = new("request_body_too_large");
		public static readonly ErrorCode ResourceNotFound = new("resource_not_found");
		public static readonly ErrorCode ResourceAlreadyExists = new("resource_already_exists");
		public static readonly ErrorCode MediaRejected = new("media_rejected");
		public static readonly ErrorCode MediaTooLarge = new("media_too_large");
		public static readonly ErrorCode InvalidFormRequest = new("invalid_form_request");
		public static readonly ErrorCode MessageNotFound = new("message_not_found");
		public static readonly ErrorCode RateLimited = new("rate_limited");
		public static readonly ErrorCode UserExists = new("user_exists");
		public static readonly ErrorCode UserUnverified = new("user_unverified");
		public static readonly ErrorCode UserCreationFailed = new("user_creation_failed");
		public static readonly ErrorCode UsernameRequired = new("username_required");
		public static readonly ErrorCode UsernameOrEmailRequired = new("username_or_email_required");
		public static readonly ErrorCode UsernameInvalid = new("username_invalid");
		public static readonly ErrorCode DisplayNameInvalid = new("display_name_invalid");
		public static readonly ErrorCode DateOfBirthInvalid = new("date_of_birth_invalid");
		public static readonly ErrorCode DateOfBirthRequired = new("date_of_birth_required");
		public static readonly ErrorCode EmailRequired = new("email_required");
		public static readonly ErrorCode EmailInvalid = new("email_invalid");
		public static readonly ErrorCode EmailExists = new("email_exists");
		public static readonly ErrorCode EarlyAccessCodeRequired = new("early_access_code_required");
		public static readonly ErrorCode EarlyAccessCodeInvalid = new("early_access_code_invalid");
		public static readonly ErrorCode PasswordInvalid = new("password_invalid");
		public static readonly ErrorCode PasswordsMatch = new("passwords_match");
		public static readonly ErrorCode PasswordRequired = new("password_required");
		public static readonly ErrorCode NewPasswordRequired = new("new_password_required");
		public static readonly ErrorCode PreviousPasswordRequired = new("previous_password_required");
		public static readonly ErrorCode ChallengeUnsupported = new("challenge_unsupported");
		public static readonly ErrorCode ChallengeSessionRequired = new("challenge_session_required");
		public static readonly ErrorCode ChallengeFieldRequired = new("challenge_field_required");
		public static readonly ErrorCode LogoutFailed = new("logout_failed");
		public static readonly ErrorCode DevEulaRequired = new("dev_eula_required");
		public static readonly ErrorCode LegalVersionStale = new("legal_version_stale");
		public static readonly ErrorCode LegalVersionExists = new("legal_version_exists");
		public static readonly ErrorCode EmailNotVerified = new("email_not_verified");
		public static readonly ErrorCode TokenRequired = new("token_required");
		public static readonly ErrorCode TokenExpiredOrNotFound = new("token_expired_or_not_found");
		public static readonly ErrorCode ValidationSecretMismatch = new("validation_secret_mismatch");
		public static readonly ErrorCode InvalidChannelId = new("invalid_channel_id");
		public static readonly ErrorCode InvalidCommunityId = new("invalid_community_id");
		public static readonly ErrorCode InvalidBeforeCommunityId = new("invalid_before_community_id");
		public static readonly ErrorCode InvalidMessageId = new("invalid_message_id");
		public static readonly ErrorCode InvalidParentMessageId = new("invalid_parent_message_id");
		public static readonly ErrorCode InvalidBeforeMessageId = new("invalid_before_message_id");
		public static readonly ErrorCode InvalidMemberId = new("invalid_member_id");
		public static readonly ErrorCode InvalidGroupId = new("invalid_group_id");
		public static readonly ErrorCode InvalidGroupName = new("invalid_group_name");
		public static readonly ErrorCode InvalidUserId = new("invalid_user_id");
		public static readonly ErrorCode InvalidLimit = new("invalid_limit");
		public static readonly ErrorCode InvalidCommunityName = new("invalid_community_name");
		public static readonly ErrorCode InvalidChannelName = new("invalid_channel_name");
		public static readonly ErrorCode NotCommunityOwner = new("not_community_owner");
		public static readonly ErrorCode NotCommunityMember = new("not_community_member");
		public static readonly ErrorCode NotChannelMember = new("not_channel_member");
		public static readonly ErrorCode NotMessageAuthor = new("not_message_author");
		public static readonly ErrorCode ContentRequired = new("content_required");
		public static readonly ErrorCode ContentTooLong = new("content_too_long");
		/// <summary>The supplied client message ID is invalid.</summary>
		public static readonly ErrorCode ClientMessageIdInvalid = new("client_message_id_invalid");
		/// <summary>The supplied client message ID conflicts with an existing message.</summary>
		public static readonly ErrorCode ClientMessageIdConflict = new("client_message_id_conflict");
		public static readonly ErrorCode CannotRemoveOwner = new("cannot_remove_owner");
		public static readonly ErrorCode DmSelfForbidden = new("dm_self_forbidden");
		public static readonly ErrorCode NotFriends = new("not_friends");
		public static readonly ErrorCode FriendSelfForbidden = new("friend_self_forbidden");
		public static readonly ErrorCode RequestNotFound = new("request_not_found");
		public static readonly ErrorCode UserNotFound = new("user_not_found");
		public static readonly ErrorCode ReportReasonInvalid = new("report_reason_invalid");
		public static readonly ErrorCode ReportSelfForbidden = new("report_self_forbidden");
		public static readonly ErrorCode ReportLimitReached = new("report_limit_reached");
		public static readonly ErrorCode BlockSelfForbidden = new("block_self_forbidden");
		public static readonly ErrorCode MessageNotAccessible = new("message_not_accessible");
		public static readonly ErrorCode InvalidScope = new("invalid_scope");
		public static readonly ErrorCode InvalidResourceId = new("invalid_resource_id");
		public static readonly ErrorCode InvalidRoleId = new("invalid_role_id");
		public static readonly ErrorCode InvalidRoleName = new("invalid_role_name");
		public static readonly ErrorCode NoPermissionsProvided = new("no_permissions_provided");
		public static readonly ErrorCode UnknownPermission = new("unknown_permission");
		public static readonly ErrorCode PermissionNotInScope = new("permission_not_in_scope");
		public static readonly ErrorCode UserNotMember = new("user_not_member");
		public static readonly ErrorCode RoleNotInScope = new("role_not_in_scope");
		public static readonly ErrorCode RoleNotOwned = new("role_not_owned");
		public static readonly ErrorCode SystemRoleForbidden = new("system_role_forbidden");
		public static readonly ErrorCode RoleNotFound = new("role_not_found");
		public static readonly ErrorCode UnknownAvailability = new("unknown_availability");
		public static readonly ErrorCode InvalidStatusEmoji = new("invalid_status_emoji");
		public static readonly ErrorCode StatusTextTooLong = new("status_text_too_long");
		public static readonly ErrorCode InvalidEmoji = new("invalid_emoji");
		public static readonly ErrorCode EmojiNotOwned = new("emoji_not_owned");
		public static readonly ErrorCode ReactionLimitReached = new("reaction_limit_reached");
		public static readonly ErrorCode BioTooLong = new("bio_too_long");
		public static readonly ErrorCode HeadlineTooLong = new("headline_too_long");
		public static readonly ErrorCode InvalidVisibility = new("invalid_visibility");
		public static readonly ErrorCode ImageFieldsRequired = new("image_fields_required");
		public static readonly ErrorCode InvalidImageType = new("invalid_image_type");
		public static readonly ErrorCode UnsupportedContentType = new("unsupported_content_type");
		public static readonly ErrorCode InviteNotFound = new("invite_not_found");
		public static readonly ErrorCode InvalidInviteCode = new("invalid_invite_code");
		public static readonly ErrorCode UnableToDeleteInvite = new("unable_to_delete_invite");
		public static readonly ErrorCode CommunityIdRequired = new("community_id_required");
		public static readonly ErrorCode InvalidStudioId = new("invalid_studio_id");
		public static readonly ErrorCode UnableToParseQuantity = new("unable_to_parse_quantity");
		public static readonly ErrorCode QuantityRequired = new("quantity_required");
		public static readonly ErrorCode UnableToCreateCodes = new("unable_to_create_codes");
		public static readonly ErrorCode MemberIdRequired = new("member_id_required");
		public static readonly ErrorCode InvalidLink = new("invalid_link");
		public static readonly ErrorCode StudioIdRequired = new("studio_id_required");
		public static readonly ErrorCode AppIdRequired = new("app_id_required");
		public static readonly ErrorCode BuildIdRequired = new("build_id_required");
		public static readonly ErrorCode UserIdRequired = new("user_id_required");
		public static readonly ErrorCode HookNameRequired = new("hook_name_required");
		public static readonly ErrorCode InvalidHookName = new("invalid_hook_name");
		public static readonly ErrorCode InvalidAppId = new("invalid_app_id");
		public static readonly ErrorCode InvalidFileName = new("invalid_file_name");
		public static readonly ErrorCode InvalidStatusType = new("invalid_status_type");
		public static readonly ErrorCode StudioSlugRequired = new("studio_slug_required");
		public static readonly ErrorCode PlayerNameRequired = new("player_name_required");
		public static readonly ErrorCode SteamIdRequired = new("steam_id_required");
		public static readonly ErrorCode InviteCodeRequired = new("invite_code_required");
		public static readonly ErrorCode ConfirmationCodeRequired = new("confirmation_code_required");
		public static readonly ErrorCode StudioNameExists = new("studio_name_exists");
		public static readonly ErrorCode InvalidHandoffRequest = new("invalid_handoff_request");
		public static readonly ErrorCode UnsupportedPkce = new("unsupported_pkce");
		public static readonly ErrorCode InvalidHandoffCode = new("invalid_handoff_code");
		public static readonly ErrorCode HandoffSessionExpired = new("handoff_session_expired");
		public static readonly ErrorCode HandoffUnavailable = new("handoff_unavailable");
		public static readonly ErrorCode AvatarFrameInvalid = new("avatar_frame_invalid");
		public static readonly ErrorCode AvatarFrameNotOwned = new("avatar_frame_not_owned");
		public static readonly ErrorCode AuthUnavailable = new("auth_unavailable");
		public static readonly ErrorCode FederationUnavailable = new("federation_unavailable");
		public static readonly ErrorCode FederationProviderInvalid = new("federation_provider_invalid");
		public static readonly ErrorCode FederationStateInvalid = new("federation_state_invalid");
		public static readonly ErrorCode FederationExchangeFailed = new("federation_exchange_failed");
		public static readonly ErrorCode ContinuationInvalid = new("continuation_invalid");
		public static readonly ErrorCode StalePurchaseRevision = new("stale_purchase_revision");
		public static readonly ErrorCode PurchaseInProgress = new("purchase_in_progress");
		public static readonly ErrorCode AcceptBeforeExpired = new("accept_before_expired");
		public static readonly ErrorCode PurchaseUnavailable = new("purchase_unavailable");
		public static readonly ErrorCode RewardNotEligible = new("reward_not_eligible");
		public static readonly ErrorCode RewardAlreadyClaimed = new("reward_already_claimed");
		public static readonly ErrorCode RewardClaimConflict = new("reward_claim_conflict");
		public static readonly ErrorCode AppInReview = new("app_in_review");
		public static readonly ErrorCode EmailRegisteredWithSso = new("email_registered_with_sso");
		public static readonly ErrorCode EmailRegisteredWithPassword = new("email_registered_with_password");
		public static readonly ErrorCode IdentityAlreadyLinked = new("identity_already_linked");
		public static readonly ErrorCode ProviderAlreadyLinked = new("provider_already_linked");
		public static readonly ErrorCode PasswordAlreadySet = new("password_already_set");
		public static readonly ErrorCode LastSignInMethod = new("last_sign_in_method");
		public static readonly ErrorCode JurisdictionRequired = new("jurisdiction_required");
		public static readonly ErrorCode JurisdictionInvalid = new("jurisdiction_invalid");
		public static readonly ErrorCode JurisdictionMismatch = new("jurisdiction_mismatch");
		public static readonly ErrorCode AgeAssuranceUnavailable = new("age_assurance_unavailable");
		public static readonly ErrorCode AgeVerificationRequired = new("age_verification_required");
		public static readonly ErrorCode ParentalConsentRequired = new("parental_consent_required");
		public static readonly ErrorCode JurisdictionProhibited = new("jurisdiction_prohibited");
		public static readonly ErrorCode OwnAgeVerificationRequired = new("own_age_verification_required");
		public static readonly ErrorCode ChildLiteAccessAvailable = new("child_lite_access_available");
		/// <summary>The player can turn this feature on themselves and has not.</summary>
		public static readonly ErrorCode PlayerOptInRequired = new("player_opt_in_required");
		public static readonly ErrorCode AgeGateNoPendingChallenge = new("age_gate_no_pending_challenge");
		public static readonly ErrorCode AgeGateNoActiveSession = new("age_gate_no_active_session");
		public static readonly ErrorCode AgeGateVendorRejected = new("age_gate_vendor_rejected");
		public static readonly ErrorCode AgeGateJurisdictionUnknown = new("age_gate_jurisdiction_unknown");
		public static readonly ErrorCode AgeGateAlreadyClassified = new("age_gate_already_classified");
		public static readonly ErrorCode AgeGateDetailsOnFile = new("age_gate_details_on_file");
		public static readonly ErrorCode ParentalConsentDenied = new("parental_consent_denied");
		public static readonly ErrorCode AgeGateRetryNotYet = new("age_gate_retry_not_yet");
		public static readonly ErrorCode AgeGateNothingToRetry = new("age_gate_nothing_to_retry");
		public static readonly ErrorCode AlreadyOnWaitlist = new("already_on_waitlist");
		public static readonly ErrorCode InviteAlreadyRedeemed = new("invite_already_redeemed");
		public static readonly ErrorCode EmailSendFailed = new("email_send_failed");
		public static readonly ErrorCode SteamAppNotFound = new("steam_app_not_found");
		public static readonly ErrorCode InvalidAppName = new("invalid_app_name");
		public static readonly ErrorCode ReleaseDayRequired = new("release_day_required");
		public static readonly ErrorCode ClientClosedRequest = new("client_closed_request");
		public static readonly ErrorCode SessionNotFound = new("session_not_found");
		public static readonly ErrorCode SessionFull = new("session_full");
		public static readonly ErrorCode SessionLocked = new("session_locked");
		public static readonly ErrorCode KickedFromSession = new("kicked_from_session");
		public static readonly ErrorCode AlreadyInSession = new("already_in_session");
		public static readonly ErrorCode ConnectionNotBound = new("connection_not_bound");
		public static readonly ErrorCode SessionUpdateRefused = new("session_update_refused");
		public static readonly ErrorCode GameAccessRequired = new("game_access_required");
		public static readonly ErrorCode RelayUnavailable = new("relay_unavailable");
		public static readonly ErrorCode InvalidJoinPolicy = new("invalid_join_policy");
		public static readonly ErrorCode CommunityInviteOnly = new("community_invite_only");
		public static readonly ErrorCode OfficialCommunityMustStayPublic = new("official_community_must_stay_public");
		public static readonly ErrorCode CommunityOpen = new("community_open");
		public static readonly ErrorCode AlreadyCommunityMember = new("already_community_member");
		public static readonly ErrorCode JoinRequestPending = new("join_request_pending");
		public static readonly ErrorCode AppNotPublished = new("app_not_published");
		public static readonly ErrorCode AppNotApproved = new("app_not_approved");
		public static readonly ErrorCode OfficialNameReserved = new("official_name_reserved");
		public static readonly ErrorCode InvalidChannelAudience = new("invalid_channel_audience");
		public static readonly ErrorCode StudioOwnerChanged = new("studio_owner_changed");
		public static readonly ErrorCode OwnerNotEligible = new("owner_not_eligible");
		public static readonly ErrorCode InvalidReason = new("invalid_reason");
		public static readonly ErrorCode LastSuperAdmin = new("last_super_admin");
		public static readonly ErrorCode AdminStudioInvitesDisabled = new("admin_studio_invites_disabled");
		public static readonly ErrorCode UploadMissing = new("upload_missing");
		public static readonly ErrorCode UploadContentTypeMismatch = new("upload_content_type_mismatch");
		public static readonly ErrorCode InsufficientGameItems = new("insufficient_game_items");
		public static readonly ErrorCode IdempotencyConflict = new("idempotency_conflict");
		public static readonly ErrorCode ItemNotConsumable = new("item_not_consumable");
		public static readonly ErrorCode QuestSetChanged = new("quest_set_changed");
		public static readonly ErrorCode BuildManifestInvalid = new("build_manifest_invalid");
		public static readonly ErrorCode BuildUploadConflict = new("build_upload_conflict");
		public static readonly ErrorCode BuildChunkReservationConflict = new("build_chunk_reservation_conflict");
		public static readonly ErrorCode BuildStorageRecoveryInProgress = new("build_storage_recovery_in_progress");
		/// <summary>The new chunks would take the game past its lifetime build storage limit.</summary>
		public static readonly ErrorCode BuildStorageQuotaExceeded = new("build_storage_quota_exceeded");
		/// <summary>The account is disabled until it is re-enabled.</summary>
		public static readonly ErrorCode AccountDisabled = new("account_disabled");
		/// <summary>The feature is switched off on this Haiven deployment.</summary>
		public static readonly ErrorCode FeatureDisabled = new("feature_disabled");
		/// <summary>The account still owns communities. Delete or transfer each one before disabling it.</summary>
		public static readonly ErrorCode AccountOwnsCommunities = new("account_owns_communities");
		/// <summary>A studio owns the community, so it cannot be transferred.</summary>
		public static readonly ErrorCode CommunityOwnedByStudio = new("community_owned_by_studio");
		/// <summary>The community cannot be transferred to its current owner.</summary>
		public static readonly ErrorCode CommunityTransferSelfForbidden = new("community_transfer_self_forbidden");
		/// <summary>The studio cannot be transferred to its current owner.</summary>
		public static readonly ErrorCode StudioTransferSelfForbidden = new("studio_transfer_self_forbidden");
		/// <summary>The studio is frozen while its owner's account winds down.</summary>
		public static readonly ErrorCode StudioFrozen = new("studio_frozen");
		/// <summary>A legal hold keeps the account, so it cannot be deleted.</summary>
		public static readonly ErrorCode LegalHoldActive = new("legal_hold_active");
		/// <summary>The legal hold has already been released.</summary>
		public static readonly ErrorCode LegalHoldReleased = new("legal_hold_released");
		/// <summary>The account is banned until the ban ends or is lifted.</summary>
		public static readonly ErrorCode AccountBanned = new("account_banned");
		/// <summary>The ban to lift is not the one in force on the account.</summary>
		public static readonly ErrorCode AccountNotBanned = new("account_not_banned");
		/// <summary>The account's deletion has started, so it can no longer be banned, unbanned or disabled.</summary>
		public static readonly ErrorCode AccountDeletionStarted = new("account_deletion_started");
		/// <summary>This ban has already been appealed.</summary>
		public static readonly ErrorCode BanAlreadyAppealed = new("ban_already_appealed");
		/// <summary>The ban can no longer be appealed, or its appeal answered.</summary>
		public static readonly ErrorCode BanAppealClosed = new("ban_appeal_closed");
		/// <summary>The ban has no appeal waiting for an answer.</summary>
		public static readonly ErrorCode BanAppealNotPending = new("ban_appeal_not_pending");
		/// <summary>The ban is no longer the latest on the account. Read the ban again before appealing.</summary>
		public static readonly ErrorCode BanChanged = new("ban_changed");
		/// <summary>The account's last data export is still being built.</summary>
		public static readonly ErrorCode DataExportPending = new("data_export_pending");
		/// <summary>The account requested a data export less than a day ago.</summary>
		public static readonly ErrorCode DataExportTooSoon = new("data_export_too_soon");
		/// <summary>The data export is still being built, failed or has expired.</summary>
		public static readonly ErrorCode DataExportNotReady = new("data_export_not_ready");
		/// <summary>Data exports are not available on this Haiven deployment.</summary>
		public static readonly ErrorCode DataExportUnavailable = new("data_export_unavailable");
		/// <summary>The request waited too long for other work to finish. Nothing was changed, so retry shortly.</summary>
		public static readonly ErrorCode TemporarilyUnavailable = new("temporarily_unavailable");

		private static readonly HashSet<string> Registered = new()
		{
			"unauthorized",
			"forbidden",
			"bad_request",
			"internal_error",
			"invalid_json",
			"failed_to_decode_json",
			"request_body_too_large",
			"resource_not_found",
			"resource_already_exists",
			"media_rejected",
			"media_too_large",
			"invalid_form_request",
			"message_not_found",
			"rate_limited",
			"user_exists",
			"user_unverified",
			"user_creation_failed",
			"username_required",
			"username_or_email_required",
			"username_invalid",
			"display_name_invalid",
			"date_of_birth_invalid",
			"date_of_birth_required",
			"email_required",
			"email_invalid",
			"email_exists",
			"early_access_code_required",
			"early_access_code_invalid",
			"password_invalid",
			"passwords_match",
			"password_required",
			"new_password_required",
			"previous_password_required",
			"challenge_unsupported",
			"challenge_session_required",
			"challenge_field_required",
			"logout_failed",
			"dev_eula_required",
			"legal_version_stale",
			"legal_version_exists",
			"email_not_verified",
			"token_required",
			"token_expired_or_not_found",
			"validation_secret_mismatch",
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
			"friend_self_forbidden",
			"request_not_found",
			"user_not_found",
			"report_reason_invalid",
			"report_self_forbidden",
			"report_limit_reached",
			"block_self_forbidden",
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
			"reaction_limit_reached",
			"bio_too_long",
			"headline_too_long",
			"invalid_visibility",
			"image_fields_required",
			"invalid_image_type",
			"unsupported_content_type",
			"invite_not_found",
			"invalid_invite_code",
			"unable_to_delete_invite",
			"community_id_required",
			"invalid_studio_id",
			"unable_to_parse_quantity",
			"quantity_required",
			"unable_to_create_codes",
			"member_id_required",
			"invalid_link",
			"studio_id_required",
			"app_id_required",
			"build_id_required",
			"user_id_required",
			"hook_name_required",
			"invalid_hook_name",
			"invalid_app_id",
			"invalid_file_name",
			"invalid_status_type",
			"studio_slug_required",
			"player_name_required",
			"steam_id_required",
			"invite_code_required",
			"confirmation_code_required",
			"studio_name_exists",
			"invalid_handoff_request",
			"unsupported_pkce",
			"invalid_handoff_code",
			"handoff_session_expired",
			"handoff_unavailable",
			"avatar_frame_invalid",
			"avatar_frame_not_owned",
			"auth_unavailable",
			"federation_unavailable",
			"federation_provider_invalid",
			"federation_state_invalid",
			"federation_exchange_failed",
			"continuation_invalid",
			"stale_purchase_revision",
			"purchase_in_progress",
			"accept_before_expired",
			"purchase_unavailable",
			"reward_not_eligible",
			"reward_already_claimed",
			"reward_claim_conflict",
			"app_in_review",
			"email_registered_with_sso",
			"email_registered_with_password",
			"identity_already_linked",
			"provider_already_linked",
			"password_already_set",
			"last_sign_in_method",
			"jurisdiction_required",
			"jurisdiction_invalid",
			"jurisdiction_mismatch",
			"age_assurance_unavailable",
			"age_verification_required",
			"parental_consent_required",
			"jurisdiction_prohibited",
			"own_age_verification_required",
			"child_lite_access_available",
			"player_opt_in_required",
			"age_gate_no_pending_challenge",
			"age_gate_no_active_session",
			"age_gate_vendor_rejected",
			"age_gate_jurisdiction_unknown",
			"age_gate_already_classified",
			"age_gate_details_on_file",
			"parental_consent_denied",
			"age_gate_retry_not_yet",
			"age_gate_nothing_to_retry",
			"already_on_waitlist",
			"invite_already_redeemed",
			"email_send_failed",
			"steam_app_not_found",
			"invalid_app_name",
			"release_day_required",
			"client_closed_request",
			"session_not_found",
			"session_full",
			"session_locked",
			"kicked_from_session",
			"already_in_session",
			"connection_not_bound",
			"session_update_refused",
			"game_access_required",
			"relay_unavailable",
			"invalid_join_policy",
			"community_invite_only",
			"official_community_must_stay_public",
			"community_open",
			"already_community_member",
			"join_request_pending",
			"app_not_published",
			"app_not_approved",
			"official_name_reserved",
			"invalid_channel_audience",
			"studio_owner_changed",
			"owner_not_eligible",
			"invalid_reason",
			"last_super_admin",
			"admin_studio_invites_disabled",
			"upload_missing",
			"upload_content_type_mismatch",
			"insufficient_game_items",
			"idempotency_conflict",
			"item_not_consumable",
			"quest_set_changed",
			"build_manifest_invalid",
			"build_upload_conflict",
			"build_chunk_reservation_conflict",
			"build_storage_recovery_in_progress",
			"build_storage_quota_exceeded",
			"account_disabled",
			"feature_disabled",
			"account_owns_communities",
			"community_owned_by_studio",
			"community_transfer_self_forbidden",
			"studio_transfer_self_forbidden",
			"studio_frozen",
			"legal_hold_active",
			"legal_hold_released",
			"account_banned",
			"account_not_banned",
			"account_deletion_started",
			"ban_already_appealed",
			"ban_appeal_closed",
			"ban_appeal_not_pending",
			"ban_changed",
			"data_export_pending",
			"data_export_too_soon",
			"data_export_not_ready",
			"data_export_unavailable",
			"temporarily_unavailable",
		};

		public ErrorCode(string value) => Value = value;

		/// <summary>The wire string, recognised or not.</summary>
		public string Value { get; }

		/// <summary>Whether this binding was compiled knowing the value. Never a parse gate.</summary>
		public bool IsRecognised => Registered.Contains(Value);

		public bool Equals(ErrorCode other) => string.Equals(Value, other.Value, StringComparison.Ordinal);
		public override bool Equals(object? obj) => obj is ErrorCode other && Equals(other);
		public override int GetHashCode() => Value is null ? 0 : StringComparer.Ordinal.GetHashCode(Value);
		public static bool operator ==(ErrorCode left, ErrorCode right) => left.Equals(right);
		public static bool operator !=(ErrorCode left, ErrorCode right) => !left.Equals(right);

		public static implicit operator ErrorCode(string value) => new(value);
		public override string ToString() => Value;
	}
}
