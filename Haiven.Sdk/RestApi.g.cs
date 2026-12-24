// Generated from the public Haiven gaming HTTP API v0 OpenAPI description.
// Do not edit by hand.
// Game handoff credential policy: Cache-Control: no-store; no refresh credential.

#nullable enable

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Haiven.Sdk.Json;
using Haiven.Wire;

namespace Haiven.Sdk.Rest
{
	/// <summary>Sent by POST /legal/accept.</summary>
	public sealed class AcceptRequest
	{
		public string? Type { get; set; }

		public string? Version { get; set; }
	}

	/// <summary>Sent by POST /users/me/age-gate/verification/access-age-verification.</summary>
	public sealed class AccessAgeVerificationRequest
	{
		public VerificationCriteria? Criteria { get; set; }

		public VerificationOptions? Options { get; set; }

		public VerificationSubject? Subject { get; set; }
	}

	/// <summary>Part of AccountBanResponse.</summary>
	public sealed class AccountBan
	{
		public string? AppealDeadline { get; set; }

		/// <summary>AppealResolution is approved or rejected once an admin has answered the appeal, and null until then.</summary>
		public string? AppealResolution { get; set; }

		/// <summary>Appealable is true while the ban can still be appealed, until AppealDeadline, which is null otherwise.</summary>
		public bool? Appealable { get; set; }

		public bool? Appealed { get; set; }

		public string? BannedAt { get; set; }

		/// <summary>BannedUntil is when the ban ended, or when an approved appeal or a newer ban ended it.</summary>
		public string? BannedUntil { get; set; }

		/// <summary>ID names the ban to appeal it.</summary>
		public string? Id { get; set; }

		public string? Reason { get; set; }

		/// <summary>TosSection is the Terms of Service section the ban named, and Reason the admin's reason, both as emailed.</summary>
		public string? TosSection { get; set; }
	}

	/// <summary>Sent by POST /users/me/ban/appeal.</summary>
	public sealed class AccountBanAppealRequest
	{
		/// <summary>BanID is the ban as GET /users/me/ban showed it, so a ban that replaced it since doesn't take the appeal in its place.</summary>
		public string BanId { get; set; } = null!;

		/// <summary>Message is the person's appeal, read by the admin who answers it.</summary>
		public string Message { get; set; } = null!;
	}

	/// <summary>Returned by GET /users/me/ban.</summary>
	public sealed class AccountBanResponse
	{
		public AccountBan? Ban { get; set; }
	}

	/// <summary>Returned by GET /users/me/entitlements.</summary>
	public sealed class AccountEntitlementsResponse
	{
		public string? AsOf { get; set; }

		public List<EntitlementResponse>? Entitlements { get; set; }

		/// <summary>ProjectionVersion is the entitlement projection version the answer was read at. Only a web bearer gets it: it counts the whole account, so a game would learn of a purchase in another game.</summary>
		public long? ProjectionVersion { get; set; }

		/// <summary>Revision names the records of a game's answer and is also its ETag. A game compares it only for equality. A web bearer does not get it.</summary>
		public string? Revision { get; set; }

		/// <summary>Snapshot is the signed offline copy of a game's answer, a JWS with typ haiven-offline+jwt. It is left out while the deployment's offline entitlements snapshot is off, and for a web bearer.</summary>
		public string? Snapshot { get; set; }
	}

	/// <summary>Part of UserSettingsData.</summary>
	public sealed class AccountSettings
	{
		public string? DisplayName { get; set; }

		public string? RealName { get; set; }

		public bool? UseDisplayName { get; set; }
	}

	/// <summary>Sent by POST /users/me/age-gate/verification/age-appeal.</summary>
	public sealed class AgeAppealRequest
	{
		public VerificationCriteria? Criteria { get; set; }

		public string? Locale { get; set; }

		public VerificationOptions? Options { get; set; }

		public VerificationSubject? Subject { get; set; }
	}

	/// <summary>Sent by POST /users/me/age-gate/check.</summary>
	public sealed class AgeCheckRequest
	{
		public string? DateOfBirth { get; set; }

		public string? Jurisdiction { get; set; }
	}

	/// <summary>Returned by POST /users/me/age-gate/challenge/retry, POST /users/me/age-gate/check.</summary>
	public sealed class AgeCheckResponse
	{
		public string? AssuranceState { get; set; }

		public string? Band { get; set; }

		public AgeGateChallengeInfo? PendingChallenge { get; set; }
	}

	/// <summary>Part of AgeCheckResponse, AgeGateStatus, AgeGateUpgradeResponse.</summary>
	public sealed class AgeGateChallengeInfo
	{
		public bool? ChildLiteAccessEnabled { get; set; }

		public string? OneTimePassword { get; set; }

		public string? OtpExpiresAt { get; set; }

		public string? Type { get; set; }

		public string? Url { get; set; }
	}

	/// <summary>Returned by GET /age-gate/requirements.</summary>
	public sealed class AgeGateRequirementsResponse
	{
		public bool? AgeAssuranceRequired { get; set; }

		public List<string>? ApprovedAgeCollectionMethods { get; set; }

		public long? CivilAge { get; set; }

		public long? DigitalConsentAge { get; set; }

		public long? MinimumAge { get; set; }

		public bool? ShouldDisplay { get; set; }
	}

	/// <summary>Returned by GET /users/me/age-gate.</summary>
	public sealed class AgeGateStatus
	{
		public string? AssuranceState { get; set; }

		public string? Band { get; set; }

		/// <summary>ConsentRetryAt is set while a failed parental consent locks the account and no retry is waiting for the parent: when POST /users/me/age-gate/challenge/retry becomes possible.</summary>
		public string? ConsentRetryAt { get; set; }

		public string? CountryCode { get; set; }

		public string? DateOfBirth { get; set; }

		/// <summary>LockedFeatures is what the age gate refuses the caller now, so a client can show a lock before a request is refused. An empty list means nothing is locked. It is absent when that could not be worked out.</summary>
		public List<LockedFeature>? LockedFeatures { get; set; }

		/// <summary>PendingChallenge is populated only while the stored state is pending with a challenge linked (the account is mid-consent), and a live GET /challenge/get has succeeded.</summary>
		public AgeGateChallengeInfo? PendingChallenge { get; set; }

		/// <summary>PendingUpgrade is the newest check POST /users/me/age-gate/upgrade or /request-access started that has no result yet, while its link can still be valid. Its type CHALLENGE_SESSION_UPGRADE is a parent's.</summary>
		public AgeGateChallengeInfo? PendingUpgrade { get; set; }

		/// <summary>Session is populated only when a session_ref is linked and a live GET /session/get succeeded.</summary>
		public SessionInfo? Session { get; set; }

		public string? VerifiedAt { get; set; }
	}

	/// <summary>Returned by POST /users/me/age-gate/enable-feature, POST /users/me/age-gate/request-access, POST /users/me/age-gate/upgrade.</summary>
	public sealed class AgeGateUpgradeResponse
	{
		public AgeGateChallengeInfo? Challenge { get; set; }

		public string Status { get; set; } = null!;
	}

	/// <summary>Sent by POST /users/me/age-gate/verification/age-key.</summary>
	public sealed class AgeKeyVerificationRequest
	{
		public VerificationCriteria? Criteria { get; set; }

		public VerificationOptions? Options { get; set; }

		public string? SubjectEmail { get; set; }
	}

	/// <summary>Part of IngestAnalyticsRequest, ReportTelemetryErrorRequest.</summary>
	public sealed class AnalyticsContext
	{
		public string? Environment { get; set; }

		/// <summary>IntegrationID is the game's launch integration id, the one the game login handoff uses.</summary>
		public string? IntegrationId { get; set; }

		public string? Platform { get; set; }

		public AnalyticsSDK? Sdk { get; set; }
	}

	/// <summary>Part of IngestAnalyticsRequest.</summary>
	public sealed class AnalyticsEvent
	{
		/// <summary>AnalyticsSessionID is a client-generated UUID grouping one SDK analytics session. It is not the server-issued id of an authoritative play-session record.</summary>
		public string? AnalyticsSessionId { get; set; }

		/// <summary>EventID is a client-generated UUID and the idempotency key: resending it is a no-op.</summary>
		public string? EventId { get; set; }

		public string? OccurredAt { get; set; }

		/// <summary>Properties are flat scalars, at most 32. playtime requires a non-cumulative, non-overlapping seconds delta in (0, 86400] ending at occurredAt; sdk.health requires status ok, degraded or error; sdk.error requires errorType and operation (prefer POST /sdk/telemetry/errors).</summary>
		public Dictionary<string, IHaivenJsonNode>? Properties { get; set; }

		public string? Type { get; set; }
	}

	/// <summary>Part of IngestAnalyticsResponse.</summary>
	public sealed class AnalyticsRejection
	{
		public long? Index { get; set; }

		public string? Reason { get; set; }
	}

	/// <summary>Part of AnalyticsContext.</summary>
	public sealed class AnalyticsSDK
	{
		public string? Name { get; set; }

		public string? Version { get; set; }
	}

	/// <summary>Returned by GET /announcements/{announcement_id}. Part of AnnouncementPage.</summary>
	public sealed class Announcement
	{
		public string? Body { get; set; }

		public string? Category { get; set; }

		/// <summary>CoverImageURL is absent until an uploaded cover has cleared review.</summary>
		public string? CoverImageUrl { get; set; }

		public string? Id { get; set; }

		public string? PublishedAt { get; set; }

		/// <summary>Read is true once the caller has opened the post, and for posts published before they signed up.</summary>
		public bool? Read { get; set; }

		public string? Title { get; set; }
	}

	/// <summary>Returned by GET /announcements.</summary>
	public sealed class AnnouncementPage
	{
		public List<Announcement>? Items { get; set; }

		public long? Total { get; set; }
	}

	/// <summary>Returned by GET /apps/{app_id}/communities.</summary>
	public sealed class AppCommunitiesResponse
	{
		public List<AppCommunityCard>? Communities { get; set; }
	}

	/// <summary>Part of AppCommunitiesResponse.</summary>
	public sealed class AppCommunityCard
	{
		public string? CoverUrl { get; set; }

		public string? IconUrl { get; set; }

		public string? Id { get; set; }

		public bool? IsOfficial { get; set; }

		public long? MemberCount { get; set; }

		public string? Name { get; set; }
	}

	/// <summary>Part of StoreApp.</summary>
	public sealed class AppMedia
	{
		public StoreArtItem? HeroImage { get; set; }

		public StoreArtItem? Landscape { get; set; }

		public StoreArtItem? Portrait { get; set; }

		public List<ScreenshotItem>? Screenshots { get; set; }

		public StoreArtItem? Square { get; set; }

		public List<VideoItem>? Videos { get; set; }
	}

	/// <summary>Returned by GET /apps, GET /users/me/follows, GET /users/me/games, and 1 more.</summary>
	public sealed class AppPage
	{
		public List<StoreCard>? Items { get; set; }

		/// <summary>Total counts every match across all pages.</summary>
		public long? Total { get; set; }
	}

	/// <summary>Sent by POST /apps/{app_id}/report.</summary>
	public sealed class AppReportRequest
	{
		public string? Details { get; set; }

		public string? Reason { get; set; }
	}

	/// <summary>Part of UserSettingsData.</summary>
	public sealed class AppearanceSettings
	{
		public string Language { get; set; } = null!;

		public string? TextSize { get; set; }

		public string? Theme { get; set; }
	}

	/// <summary>Part of ChannelAudience.</summary>
	public sealed class AudienceSetting
	{
		public List<string>? GroupIds { get; set; }

		public string? Mode { get; set; }

		public List<string>? RoleIds { get; set; }
	}

	/// <summary>Returned by POST /users/me/presence/availability. Sent by POST /users/me/presence/availability. Part of PresenceMessage.</summary>
	public sealed class Availability
	{
		public string? ExpiresAt { get; set; }

		public string? State { get; set; }
	}

	/// <summary>Part of AvatarFramesResponse.</summary>
	public sealed class AvatarFrame
	{
		public string? Ref { get; set; }

		public string? Url { get; set; }
	}

	/// <summary>Returned by GET /avatar-frames.</summary>
	public sealed class AvatarFramesResponse
	{
		public List<AvatarFrame>? Frames { get; set; }
	}

	/// <summary>Sent by POST /auth/ban-appeal.</summary>
	public sealed class BanAppealRequest
	{
		/// <summary>Message is the person's appeal, read by the admin who answers it.</summary>
		public string Message { get; set; } = null!;

		/// <summary>Ticket is the appealTicket a refused sign-in answered with.</summary>
		public string Ticket { get; set; } = null!;
	}

	/// <summary>Part of RewardEligibilityResponse.</summary>
	public static class Basis
	{
		public const string BasisActiveSubscription = "active_subscription";
		public const string BasisNoSubscription = "no_subscription";
	}

	/// <summary>Returned by GET /users/me/block.</summary>
	public sealed class BlockedUser
	{
		public string? AvatarFrame { get; set; }

		public string? BlockedId { get; set; }

		public string? BlockerId { get; set; }

		public string? CreatedAt { get; set; }

		public string? DisplayName { get; set; }

		public string? ProfileImageUrl { get; set; }

		public string? Username { get; set; }
	}

	/// <summary>Part of CatalogPage.</summary>
	public sealed class CatalogOffer
	{
		public string? DisplayName { get; set; }

		public string? Id { get; set; }

		public string? ImageUrl { get; set; }

		public string? ItemKind { get; set; }

		public string? OfferCode { get; set; }

		public long? Version { get; set; }
	}

	/// <summary>Returned by GET /catalog/offers.</summary>
	public sealed class CatalogPage
	{
		public string? NextCursor { get; set; }

		public List<CatalogOffer>? Offers { get; set; }
	}

	/// <summary>Part of LoginResponse.</summary>
	public sealed class ChallengeInfo
	{
		public string? Name { get; set; }

		public Dictionary<string, string>? Parameters { get; set; }

		public string? Session { get; set; }
	}

	/// <summary>Sent by POST /users/me/password.</summary>
	public sealed class ChangePasswordRequest
	{
		public string? Previous { get; set; }

		public string? Proposed { get; set; }
	}

	/// <summary>Part of CommunitiesListResponse.</summary>
	public sealed class Channel
	{
		/// <summary>CanSend is whether the reader may post here, so a client can disable the input.</summary>
		public bool? CanSend { get; set; }

		public bool? HasUnread { get; set; }

		public string? Id { get; set; }

		public string? LastReadId { get; set; }

		public string? Name { get; set; }
	}

	/// <summary>Returned by PUT /chat/communities/{community_id}/channels/{channel_id}/audience. Sent by PUT /chat/communities/{community_id}/channels/{channel_id}/audience. Part of ChannelResponse.</summary>
	public sealed class ChannelAudience
	{
		public AudienceSetting? Send { get; set; }

		public AudienceSetting? View { get; set; }
	}

	/// <summary>Returned by GET /chat/communities/{community_id}/channels.</summary>
	public sealed class ChannelResponse
	{
		public ChannelAudience? Audience { get; set; }

		public bool? CanSend { get; set; }

		public string? Category { get; set; }

		public string? ChannelType { get; set; }

		public string? Id { get; set; }

		public string? Name { get; set; }

		public long? Position { get; set; }
	}

	/// <summary>Sent by POST /users/me/rewards/claims.</summary>
	public sealed class ClaimRewardRequest
	{
		/// <summary>ClaimID is generated by the game client, a UUIDv7, and makes a retry of the same claim safe: a repeat returns the recorded claim.</summary>
		public string? ClaimId { get; set; }

		/// <summary>IntegrationID is the game's launch integration id, the one the game login handoff uses.</summary>
		public string? IntegrationId { get; set; }

		/// <summary>RewardRef is the game's own identifier of the reward, 1 to 128 characters.</summary>
		public string? RewardRef { get; set; }

		/// <summary>Status names a player status this reward is for. Omit it for a subscriber reward. It is open so future status codes do not break generated clients.</summary>
		public string? Status { get; set; }
	}

	/// <summary>Returned by GET /chat/communities, POST /chat/communities/discovery/{community_id}/preview, GET /chat/communities/{community_id}.</summary>
	public sealed class CommunitiesListResponse
	{
		/// <summary>ActiveNowCount is how many members are online, away or busy right now; invisible ones are left out.</summary>
		public long? ActiveNowCount { get; set; }

		/// <summary>AppID is the game the community is about, or null.</summary>
		public string? AppId { get; set; }

		public List<Channel>? Channels { get; set; }

		public string? CoverUrl { get; set; }

		public string? IconUrl { get; set; }

		public string? Id { get; set; }

		/// <summary>IsOfficial is true for the community a game points at as its official one (apps.official_community_id).</summary>
		public bool? IsOfficial { get; set; }

		public string? JoinPolicy { get; set; }

		/// <summary>LastActiveAt is when a public channel last had a visible message; null if none has.</summary>
		public string? LastActiveAt { get; set; }

		public long? MemberCount { get; set; }

		public string? Name { get; set; }

		public Summary? Owner { get; set; }

		public string? OwnerId { get; set; }

		public string? OwnerType { get; set; }

		public string? Visibility { get; set; }
	}

	/// <summary>Returned by GET /chat/communities/{community_id}/groups/{group_id}/members.</summary>
	public sealed class CommunityGroupMembersPage
	{
		public long? Count { get; set; }

		public List<Summary>? Members { get; set; }

		public string? NextCursor { get; set; }
	}

	/// <summary>Part of ListCommunityMembersResponse.</summary>
	public sealed class CommunityGroupSummary
	{
		public string? Color { get; set; }

		/// <summary>Icon is the group's emoji, or null when the group has none.</summary>
		public Emoji? Icon { get; set; }

		public string? Id { get; set; }

		public string? Name { get; set; }
	}

	/// <summary>Part of CommunityJoinRequestsPage.</summary>
	public sealed class CommunityJoinRequest
	{
		public string? CreatedAt { get; set; }

		public string? Id { get; set; }

		public Summary? User { get; set; }
	}

	/// <summary>Returned by GET /chat/communities/{community_id}/join-requests.</summary>
	public sealed class CommunityJoinRequestsPage
	{
		public long? Count { get; set; }

		public string? NextCursor { get; set; }

		public List<CommunityJoinRequest>? Requests { get; set; }
	}

	/// <summary>Returned by GET /chat/communities/{community_id}/members.</summary>
	public sealed class CommunityMembersPage
	{
		public long? Count { get; set; }

		public List<ListCommunityMembersResponse>? Members { get; set; }

		public string? NextCursor { get; set; }
	}

	/// <summary>Sent by POST /chat/communities/{community_id}/report.</summary>
	public sealed class CommunityReportRequest
	{
		public string? Details { get; set; }

		public string? Reason { get; set; }
	}

	/// <summary>Returned by POST /chat/communities, PATCH /chat/communities/{community_id}, PUT /chat/communities/{community_id}/owner.</summary>
	public sealed class CommunityResponse
	{
		/// <summary>AppID is the game the community is about, or null.</summary>
		public string? AppId { get; set; }

		public string? CoverUrl { get; set; }

		public string? IconUrl { get; set; }

		public string? Id { get; set; }

		/// <summary>IsOfficial is true for the community a game points at as its official one (apps.official_community_id).</summary>
		public bool? IsOfficial { get; set; }

		public string? JoinPolicy { get; set; }

		public string? Name { get; set; }

		public string? OwnerUserId { get; set; }

		public string? Visibility { get; set; }
	}

	/// <summary>Part of ListCommunityMembersResponse.</summary>
	public sealed class CommunityRoleSummary
	{
		public string? Color { get; set; }

		/// <summary>Icon is one of the role editor's icons, or null when the role has none.</summary>
		public string? Icon { get; set; }

		public string? Id { get; set; }

		public string? Name { get; set; }
	}

	/// <summary>Returned by GET /chat/communities/{community_id}/stats.</summary>
	public sealed class CommunityStatsResponse
	{
		public string? LastActiveAt { get; set; }

		public double? MessagesPerDay { get; set; }

		public double? PreviousMessagesPerDay { get; set; }

		public long? ReportsCount { get; set; }
	}

	/// <summary>Sent by POST /chat/communities/{community_id}/images/complete.</summary>
	public sealed class CompleteCommunityImageRequest
	{
		public string? ImageId { get; set; }
	}

	/// <summary>Sent by POST /users/me/images/complete.</summary>
	public sealed class CompleteUserImageRequest
	{
		public string? ImageId { get; set; }
	}

	/// <summary>Sent by POST /auth/confirm-forgot-password.</summary>
	public sealed class ConfirmForgotPasswordRequest
	{
		public string? ConfirmationCode { get; set; }

		public string? NewPassword { get; set; }

		/// <summary>Username allows the username or email</summary>
		public string? Username { get; set; }
	}

	/// <summary>Sent by POST /auth/reenable/confirm.</summary>
	public sealed class ConfirmReenableRequest
	{
		/// <summary>Code is the one POST /auth/reenable emailed.</summary>
		public string Code { get; set; } = null!;

		/// <summary>Ticket is the reenableTicket a refused sign-in answered with.</summary>
		public string Ticket { get; set; } = null!;
	}

	/// <summary>Sent by POST /auth/signup/confirm.</summary>
	public sealed class ConfirmValidationCodeRequest
	{
		public string? Email { get; set; }

		public string? Secret { get; set; }

		public string? Token { get; set; }
	}

	/// <summary>Part of RewardClaimResponse.</summary>
	public static class Confirmation
	{
		public const string ConfirmationClientReported = "client_reported";
		public const string ConfirmationServerConfirmed = "server_confirmed";
	}

	/// <summary>Sent by POST /users/me/age-gate/verification/connect-id.</summary>
	public sealed class ConnectIDVerificationRequest
	{
		public VerificationCriteria? Criteria { get; set; }

		public VerificationOptions? Options { get; set; }

		public string? SubjectEmail { get; set; }
	}

	public sealed class ConsumeItemResponse
	{
		/// <summary>EventID is the journal entry of the consumption.</summary>
		public string? EventId { get; set; }

		public string? ItemRef { get; set; }

		/// <summary>Remaining is the balance after the consumption.</summary>
		public long? Remaining { get; set; }

		/// <summary>Revision is the revision of the game's inventory after the consumption, the value the inventory read answers for the same records.</summary>
		public string? Revision { get; set; }
	}

	/// <summary>Sent by POST /chat/communities/{community_id}/channels.</summary>
	public sealed class CreateChannelRequest
	{
		public string? Category { get; set; }

		public string? Name { get; set; }

		public long? Position { get; set; }
	}

	/// <summary>Returned by POST /chat/communities/{community_id}/channels.</summary>
	public sealed class CreateChannelRow
	{
		public string? Category { get; set; }

		public string? ChannelType { get; set; }

		public string? CreatedByUserId { get; set; }

		public string? Id { get; set; }

		public string? Name { get; set; }

		public long? Position { get; set; }
	}

	/// <summary>Sent by POST /chat/communities/{community_id}/images.</summary>
	public sealed class CreateCommunityImageRequest
	{
		public string? ContentType { get; set; }

		public string? FileExt { get; set; }

		public string? ImageType { get; set; }
	}

	/// <summary>Sent by POST /chat/communities/{community_id}/invites.</summary>
	public sealed class CreateCommunityInviteRequest
	{
		public List<string>? AssignedRoles { get; set; }

		public string? ExpiresAt { get; set; }

		public string? TargetUserId { get; set; }

		public long? UsesAllowed { get; set; }
	}

	/// <summary>Sent by POST /chat/communities.</summary>
	public sealed class CreateCommunityRequest
	{
		/// <summary>AppID is the published game the community is about, if any.</summary>
		public string? AppId { get; set; }

		public string? JoinPolicy { get; set; }

		public string? Name { get; set; }

		/// <summary>Visibility is required. JoinPolicy defaults to open for public and invite_only for private.</summary>
		public string Visibility { get; set; } = null!;
	}

	/// <summary>Sent by POST /chat/communities/{community_id}/groups, PATCH /chat/communities/{community_id}/groups/{group_id}.</summary>
	public sealed class CreateGroupRequest
	{
		public string? Color { get; set; }

		/// <summary>Icon is the emoji shown beside the names of the group's members: a standard emoji's character, or the id of an emoji the editor owns. On update, leaving it out or sending null keeps the current one and "" removes it.</summary>
		public string? Icon { get; set; }

		public string? Name { get; set; }
	}

	/// <summary>Sent by POST /auth/handoff.</summary>
	public sealed class CreateHandoffRequest
	{
		public string? CodeChallenge { get; set; }

		/// <summary>CodeChallengeMethod must be S256.</summary>
		public string? CodeChallengeMethod { get; set; }

		/// <summary>EnvironmentID is the public Environment ID. Send this or integrationId.</summary>
		public string? EnvironmentId { get; set; }

		/// <summary>IntegrationID is the deprecated name for environmentId. If both are sent, the values must match.</summary>
		public string? IntegrationId { get; set; }

		public string? RedirectUri { get; set; }

		public string? State { get; set; }
	}

	/// <summary>Returned by POST /auth/handoff.</summary>
	public sealed class CreateHandoffResponse
	{
		public string? Code { get; set; }

		public string? ExpiresAt { get; set; }

		public string? RedirectUri { get; set; }

		public string? State { get; set; }
	}

	/// <summary>Returned by POST /chat/communities/{community_id}/images, POST /users/me/images.</summary>
	public sealed class CreateImageItemResponse
	{
		public string? ContentDisposition { get; set; }

		public string? ContentType { get; set; }

		public string? FileName { get; set; }

		public string? Id { get; set; }

		public string? PresignedUrl { get; set; }
	}

	/// <summary>Sent by POST /games/{game_id}/sessions.</summary>
	public sealed class CreateRequest
	{
		/// <summary>AdmissionID makes a retried create return the first answer.</summary>
		public string? AdmissionId { get; set; }

		public bool? AllowMixedAges { get; set; }

		/// <summary>ConnectionID is the caller's game socket, from its auth.success.</summary>
		public string? ConnectionId { get; set; }

		/// <summary>JoinPayload is handed to every guest on join, at most 512 bytes.</summary>
		public string? JoinPayload { get; set; }

		public long? MaxMembers { get; set; }

		public Dictionary<string, string>? Metadata { get; set; }

		public bool? RequireRelay { get; set; }

		/// <summary>ResumeToken is 32 random bytes as unpadded base64url, kept by the SDK to resume the participation from a new socket.</summary>
		public string? ResumeToken { get; set; }

		public string? Visibility { get; set; }
	}

	/// <summary>Returned by POST /games/{game_id}/sessions.</summary>
	public sealed class CreateResponse
	{
		/// <summary>ChatChannelID identifies the automatic global chat every participant joins. The game defines its global chats; this one remains so a session still has the chat every member is in.</summary>
		public string? ChatChannelId { get; set; }

		public string? JoinCode { get; set; }

		public string? ParticipationId { get; set; }

		public string? RelayPolicy { get; set; }

		public string? SessionId { get; set; }

		public string? State { get; set; }
	}

	/// <summary>Sent by POST /permissions/{resource_id}/roles.</summary>
	public sealed class CreateRoleRequest
	{
		public string? Color { get; set; }

		/// <summary>Icon is one of the role editor's icons (listed in docs/features/permissions.md), or null or "" for none.</summary>
		public string? Icon { get; set; }

		public string? Name { get; set; }

		public List<string>? Permissions { get; set; }
	}

	/// <summary>Sent by POST /users/me/images.</summary>
	public sealed class CreateUserImageRequest
	{
		public string? ContentType { get; set; }

		public string? FileExt { get; set; }

		public string? ImageType { get; set; }
	}

	/// <summary>Sent by POST /users/me/age-gate/verification/credit-card.</summary>
	public sealed class CreditCardVerificationRequest
	{
		public VerificationCriteria? Criteria { get; set; }

		public VerificationOptions? Options { get; set; }

		public string? SubjectEmail { get; set; }
	}

	/// <summary>Returned by GET /users/me, PATCH /users/me.</summary>
	public sealed class CurrentUserSessionResponse
	{
		/// <summary>ConsentRetryAt is set while a failed parental consent locks the account and no retry is waiting for the parent: when POST /users/me/age-gate/challenge/retry becomes possible. Absent otherwise.</summary>
		public string? ConsentRetryAt { get; set; }

		public string? DisplayName { get; set; }

		public string? Email { get; set; }

		public string? Id { get; set; }

		/// <summary>Legal lets the client catch an unsigned or superseded document on a call it already makes, rather than paying for a check on every request.</summary>
		public Standing? Legal { get; set; }

		public string? ProfileImageUrl { get; set; }

		public string? Username { get; set; }
	}

	/// <summary>Sent by POST /users/me/age-gate/verification/custom.</summary>
	public sealed class CustomAgeVerificationRequest
	{
		public VerificationCriteria? Criteria { get; set; }

		public VerificationOptions? Options { get; set; }

		public string? ScenarioId { get; set; }

		public VerificationSubject? Subject { get; set; }
	}

	/// <summary>Part of MessageEvent, MessageResponse.</summary>
	public sealed class CustomEmoji
	{
		/// <summary>ID is the platform emoji's id, the one its &lt;:name:id&gt; token writes.</summary>
		public string Id { get; set; } = null!;

		/// <summary>ImageURL is where the emoji's image is drawn from.</summary>
		public string ImageUrl { get; set; } = null!;

		public string Name { get; set; } = null!;
	}

	/// <summary>Returned by POST /chat/me/{user_id}.</summary>
	public sealed class DM
	{
		public string? ChannelId { get; set; }

		public DMMember? Friend { get; set; }

		public bool? ReadOnly { get; set; }
	}

	/// <summary>Returned by GET /chat/me.</summary>
	public sealed class DMListing
	{
		public string? ChannelId { get; set; }

		public DMMember? Friend { get; set; }

		/// <summary>HasUnread is whether the newest visible message is past the caller's read marker.</summary>
		public bool? HasUnread { get; set; }

		/// <summary>LastMessageAt is when the newest visible message was sent; null before the first one.</summary>
		public string? LastMessageAt { get; set; }

		public bool? ReadOnly { get; set; }
	}

	/// <summary>Part of DM, DMListing.</summary>
	public sealed class DMMember
	{
		public string? Id { get; set; }

		public string? LeftAt { get; set; }

		public Summary? User { get; set; }
	}

	/// <summary>Returned by GET /users/me/data-export/download.</summary>
	public sealed class DataExportDownloadResponse
	{
		public string? ExpiresAt { get; set; }

		public string? Url { get; set; }
	}

	/// <summary>Part of DataExportStatusResponse.</summary>
	public sealed class DataExportResponse
	{
		/// <summary>ExpiresAt is when a ready archive is deleted.</summary>
		public string? ExpiresAt { get; set; }

		public string? Id { get; set; }

		public string? ReadyAt { get; set; }

		public string? RequestedAt { get; set; }

		public long? SizeBytes { get; set; }

		public string? Status { get; set; }
	}

	/// <summary>Returned by GET /users/me/data-export, POST /users/me/data-export.</summary>
	public sealed class DataExportStatusResponse
	{
		/// <summary>Downloadable is the newest archive that can still be downloaded, the one /download links, or null when there is none. It can be older than export while a newer request is queued, building or failed.</summary>
		public DataExportResponse? Downloadable { get; set; }

		public DataExportResponse? Export { get; set; }

		public string? NextAllowedAt { get; set; }
	}

	/// <summary>Error body of POST /users/me/data-export.</summary>
	public sealed class DataExportTooSoonErrorResponse
	{
		public string? Code { get; set; }

		public string? Message { get; set; }

		public string? NextAllowedAt { get; set; }

		/// <summary>Permission names the feature an age refusal is about. On player_opt_in_required, the client sends it to POST /users/me/age-gate/enable-feature. Absent on other errors.</summary>
		public string? Permission { get; set; }

		/// <summary>Reason says which of the code's causes this response had. Only invalid_handoff_request sets it, and it is absent otherwise. Branch on code; use reason to name the fix, and accept a value you do not know.</summary>
		public string? Reason { get; set; }

		public string? RequestId { get; set; }

		public long? Status { get; set; }
	}

	/// <summary>Sent by POST /games/{game_id}/sessions/{session_id}/chats.</summary>
	public sealed class DeclareChatRequest
	{
		/// <summary>Key names a global chat the game defines. Required when kind is global, and only then.</summary>
		public string? Key { get; set; }

		/// <summary>Kind is "member" when omitted, or "global" when the host defines a global chat.</summary>
		public string? Kind { get; set; }

		/// <summary>MemberUserIDs are a member chat's members: 2 to 16 current participants of the session, each once, the caller among them. A global chat sends none.</summary>
		public List<string>? MemberUserIds { get; set; }
	}

	/// <summary>Returned by POST /games/{game_id}/sessions/{session_id}/chats.</summary>
	public sealed class DeclareChatResponse
	{
		/// <summary>ChatChannelID is the chat's channel: send, read and report on it as on the session's global chat.</summary>
		public string? ChatChannelId { get; set; }

		/// <summary>Key is set only on a game-defined global chat.</summary>
		public string? Key { get; set; }

		public string Kind { get; set; } = null!;

		/// <summary>MemberUserIDs lists the players the chat was declared with, in user ID order.</summary>
		public List<string>? MemberUserIds { get; set; }
	}

	/// <summary>Returned by GET /permissions/definitions.</summary>
	public sealed class Definition
	{
		public string? Description { get; set; }

		public string? Permission { get; set; }

		public string? Scope { get; set; }
	}

	/// <summary>Returned by PUT /users/me/disable.</summary>
	public sealed class DisableAccountResponse
	{
		/// <summary>DeleteAfter is when the account is deleted, unless it is re-enabled first.</summary>
		public string? DeleteAfter { get; set; }
	}

	/// <summary>Returned by GET /users/me/disable/preview.</summary>
	public sealed class DisablePreviewResponse
	{
		public List<StudioOutcome>? Studios { get; set; }
	}

	/// <summary>Returned by GET /legal/{type}.</summary>
	public sealed class DocumentResponse
	{
		public string? PublishedAt { get; set; }

		public string? Type { get; set; }

		public string? Url { get; set; }

		public string? Version { get; set; }
	}

	/// <summary>Part of Standing.</summary>
	public sealed class DocumentState
	{
		public bool? Accepted { get; set; }

		public string? AcceptedVersion { get; set; }

		public string? CurrentVersion { get; set; }

		public string? Url { get; set; }
	}

	/// <summary>Sent by PATCH /chat/messages.</summary>
	public sealed class EditMessageRequest
	{
		public string? Content { get; set; }

		public string? MessageId { get; set; }
	}

	/// <summary>Part of NotificationsSettings.</summary>
	public sealed class EmailNotifications
	{
		public bool? MarketingOptIn { get; set; }

		public bool? SecurityAlerts { get; set; }

		public bool? WeeklyActiveSummary { get; set; }
	}

	/// <summary>Part of CommunityGroupSummary, GroupResponse, Pack, and 2 more.</summary>
	public sealed class Emoji
	{
		public string? Id { get; set; }

		public string? ImageUrl { get; set; }

		public string? Name { get; set; }
	}

	/// <summary>Sent by POST /users/me/age-gate/enable-feature.</summary>
	public sealed class EnableFeatureRequest
	{
		public string Permission { get; set; } = null!;
	}

	/// <summary>Part of RunResult.</summary>
	public sealed class EngineSnapshot
	{
		public string? Adapter { get; set; }

		public string? Category { get; set; }

		public double? Confidence { get; set; }

		public List<string>? MatchedIndicators { get; set; }

		public string? Mode { get; set; }

		public string? Name { get; set; }

		public string? Rationale { get; set; }

		public string? Severity { get; set; }

		public string? SignalSummary { get; set; }

		public string? Version { get; set; }
	}

	/// <summary>Part of AccountEntitlementsResponse.</summary>
	public sealed class EntitlementResponse
	{
		public string? Code { get; set; }

		/// <summary>FounderNumber is the account's "Founder No.", given in the order accounts became founders. Only the founder entitlement carries it.</summary>
		public long? FounderNumber { get; set; }

		public string? Kind { get; set; }

		/// <summary>Source is haiven for what Haiven gave the player, and game for an item a game defined or lists for access. A game may grant and spend only its own game records, by the rights its studio set.</summary>
		public string? Source { get; set; }

		public string? State { get; set; }

		public string? ValidFrom { get; set; }

		public string? ValidTo { get; set; }
	}

	/// <summary>Part of InviteResponse.</summary>
	public sealed class EntityInfo
	{
		public string? About { get; set; }

		public string? BackgroundImageUrl { get; set; }

		public string? CreatedAt { get; set; }

		public string? Id { get; set; }

		/// <summary>IsOfficial marks a game's official community, so an invite to an impostor can't pass for one. Studios never set it.</summary>
		public bool? IsOfficial { get; set; }

		public long? MemberCount { get; set; }

		public string? Name { get; set; }

		public string? ProfileImageUrl { get; set; }
	}

	/// <summary>A stable snake_case error discriminator. Clients switch on it and never parse the human-readable message beside it. The listed values are the vocabulary registered for the REST surface at generation time; other surfaces publish a different partition. The set is open: the server may register a new code at any time, so a client must accept, preserve and forward a value it does not recognise rather than discard the value or reject the response. The values are published under x-extensible-enum rather than enum for that reason — a generator that does not understand the extension emits a plain string, which stays open, whereas enum yields a sealed type that breaks on a code minted after the client shipped.</summary>
	public static class ErrorCode
	{
		public const string Unauthorized = "unauthorized";
		public const string Forbidden = "forbidden";
		public const string BadRequest = "bad_request";
		public const string InternalError = "internal_error";
		public const string InvalidJson = "invalid_json";
		public const string FailedToDecodeJson = "failed_to_decode_json";
		public const string RequestBodyTooLarge = "request_body_too_large";
		public const string ResourceNotFound = "resource_not_found";
		public const string ResourceAlreadyExists = "resource_already_exists";
		public const string MediaRejected = "media_rejected";
		public const string MediaTooLarge = "media_too_large";
		public const string InvalidFormRequest = "invalid_form_request";
		public const string MessageNotFound = "message_not_found";
		public const string RateLimited = "rate_limited";
		public const string UserExists = "user_exists";
		public const string UserUnverified = "user_unverified";
		public const string UserCreationFailed = "user_creation_failed";
		public const string UsernameRequired = "username_required";
		public const string UsernameOrEmailRequired = "username_or_email_required";
		public const string UsernameInvalid = "username_invalid";
		public const string DisplayNameInvalid = "display_name_invalid";
		public const string DateOfBirthInvalid = "date_of_birth_invalid";
		public const string DateOfBirthRequired = "date_of_birth_required";
		public const string EmailRequired = "email_required";
		public const string EmailInvalid = "email_invalid";
		public const string EmailExists = "email_exists";
		public const string EarlyAccessCodeRequired = "early_access_code_required";
		public const string EarlyAccessCodeInvalid = "early_access_code_invalid";
		public const string PasswordInvalid = "password_invalid";
		public const string PasswordsMatch = "passwords_match";
		public const string PasswordRequired = "password_required";
		public const string NewPasswordRequired = "new_password_required";
		public const string PreviousPasswordRequired = "previous_password_required";
		public const string ChallengeUnsupported = "challenge_unsupported";
		public const string ChallengeSessionRequired = "challenge_session_required";
		public const string ChallengeFieldRequired = "challenge_field_required";
		public const string LogoutFailed = "logout_failed";
		public const string DevEulaRequired = "dev_eula_required";
		public const string LegalVersionStale = "legal_version_stale";
		public const string LegalVersionExists = "legal_version_exists";
		public const string EmailNotVerified = "email_not_verified";
		public const string TokenRequired = "token_required";
		public const string TokenExpiredOrNotFound = "token_expired_or_not_found";
		public const string ValidationSecretMismatch = "validation_secret_mismatch";
		public const string InvalidChannelId = "invalid_channel_id";
		public const string InvalidCommunityId = "invalid_community_id";
		public const string InvalidBeforeCommunityId = "invalid_before_community_id";
		public const string InvalidMessageId = "invalid_message_id";
		public const string InvalidParentMessageId = "invalid_parent_message_id";
		public const string InvalidBeforeMessageId = "invalid_before_message_id";
		public const string InvalidMemberId = "invalid_member_id";
		public const string InvalidGroupId = "invalid_group_id";
		public const string InvalidGroupName = "invalid_group_name";
		public const string InvalidUserId = "invalid_user_id";
		public const string InvalidLimit = "invalid_limit";
		public const string InvalidCommunityName = "invalid_community_name";
		public const string InvalidChannelName = "invalid_channel_name";
		public const string NotCommunityOwner = "not_community_owner";
		public const string NotCommunityMember = "not_community_member";
		public const string NotChannelMember = "not_channel_member";
		public const string NotMessageAuthor = "not_message_author";
		public const string ContentRequired = "content_required";
		public const string ContentTooLong = "content_too_long";
		/// <summary>The supplied client message ID is invalid.</summary>
		public const string ClientMessageIdInvalid = "client_message_id_invalid";
		/// <summary>The supplied client message ID conflicts with an existing message.</summary>
		public const string ClientMessageIdConflict = "client_message_id_conflict";
		public const string CannotRemoveOwner = "cannot_remove_owner";
		public const string DmSelfForbidden = "dm_self_forbidden";
		public const string NotFriends = "not_friends";
		public const string FriendSelfForbidden = "friend_self_forbidden";
		public const string RequestNotFound = "request_not_found";
		public const string UserNotFound = "user_not_found";
		public const string ReportReasonInvalid = "report_reason_invalid";
		public const string ReportSelfForbidden = "report_self_forbidden";
		public const string ReportLimitReached = "report_limit_reached";
		public const string BlockSelfForbidden = "block_self_forbidden";
		public const string MessageNotAccessible = "message_not_accessible";
		public const string InvalidScope = "invalid_scope";
		public const string InvalidResourceId = "invalid_resource_id";
		public const string InvalidRoleId = "invalid_role_id";
		public const string InvalidRoleName = "invalid_role_name";
		public const string NoPermissionsProvided = "no_permissions_provided";
		public const string UnknownPermission = "unknown_permission";
		public const string PermissionNotInScope = "permission_not_in_scope";
		public const string UserNotMember = "user_not_member";
		public const string RoleNotInScope = "role_not_in_scope";
		public const string RoleNotOwned = "role_not_owned";
		public const string SystemRoleForbidden = "system_role_forbidden";
		public const string RoleNotFound = "role_not_found";
		public const string UnknownAvailability = "unknown_availability";
		public const string InvalidStatusEmoji = "invalid_status_emoji";
		public const string StatusTextTooLong = "status_text_too_long";
		public const string InvalidEmoji = "invalid_emoji";
		public const string EmojiNotOwned = "emoji_not_owned";
		public const string ReactionLimitReached = "reaction_limit_reached";
		public const string BioTooLong = "bio_too_long";
		public const string HeadlineTooLong = "headline_too_long";
		public const string InvalidVisibility = "invalid_visibility";
		public const string ImageFieldsRequired = "image_fields_required";
		public const string InvalidImageType = "invalid_image_type";
		public const string UnsupportedContentType = "unsupported_content_type";
		public const string InviteNotFound = "invite_not_found";
		public const string InvalidInviteCode = "invalid_invite_code";
		public const string UnableToDeleteInvite = "unable_to_delete_invite";
		public const string CommunityIdRequired = "community_id_required";
		public const string InvalidStudioId = "invalid_studio_id";
		public const string UnableToParseQuantity = "unable_to_parse_quantity";
		public const string QuantityRequired = "quantity_required";
		public const string UnableToCreateCodes = "unable_to_create_codes";
		public const string MemberIdRequired = "member_id_required";
		public const string InvalidLink = "invalid_link";
		public const string StudioIdRequired = "studio_id_required";
		public const string AppIdRequired = "app_id_required";
		public const string BuildIdRequired = "build_id_required";
		public const string UserIdRequired = "user_id_required";
		public const string HookNameRequired = "hook_name_required";
		public const string InvalidHookName = "invalid_hook_name";
		public const string InvalidAppId = "invalid_app_id";
		public const string InvalidFileName = "invalid_file_name";
		public const string InvalidStatusType = "invalid_status_type";
		public const string StudioSlugRequired = "studio_slug_required";
		public const string PlayerNameRequired = "player_name_required";
		public const string SteamIdRequired = "steam_id_required";
		public const string InviteCodeRequired = "invite_code_required";
		public const string ConfirmationCodeRequired = "confirmation_code_required";
		public const string StudioNameExists = "studio_name_exists";
		public const string InvalidHandoffRequest = "invalid_handoff_request";
		public const string UnsupportedPkce = "unsupported_pkce";
		public const string InvalidHandoffCode = "invalid_handoff_code";
		public const string HandoffSessionExpired = "handoff_session_expired";
		public const string HandoffUnavailable = "handoff_unavailable";
		public const string AvatarFrameInvalid = "avatar_frame_invalid";
		public const string AvatarFrameNotOwned = "avatar_frame_not_owned";
		public const string AuthUnavailable = "auth_unavailable";
		public const string FederationUnavailable = "federation_unavailable";
		public const string FederationProviderInvalid = "federation_provider_invalid";
		public const string FederationStateInvalid = "federation_state_invalid";
		public const string FederationExchangeFailed = "federation_exchange_failed";
		public const string ContinuationInvalid = "continuation_invalid";
		public const string StalePurchaseRevision = "stale_purchase_revision";
		public const string PurchaseInProgress = "purchase_in_progress";
		public const string AcceptBeforeExpired = "accept_before_expired";
		public const string PurchaseUnavailable = "purchase_unavailable";
		public const string RewardNotEligible = "reward_not_eligible";
		public const string RewardAlreadyClaimed = "reward_already_claimed";
		public const string RewardClaimConflict = "reward_claim_conflict";
		public const string AppInReview = "app_in_review";
		public const string EmailRegisteredWithSso = "email_registered_with_sso";
		public const string EmailRegisteredWithPassword = "email_registered_with_password";
		public const string IdentityAlreadyLinked = "identity_already_linked";
		public const string ProviderAlreadyLinked = "provider_already_linked";
		public const string PasswordAlreadySet = "password_already_set";
		public const string LastSignInMethod = "last_sign_in_method";
		public const string JurisdictionRequired = "jurisdiction_required";
		public const string JurisdictionInvalid = "jurisdiction_invalid";
		public const string JurisdictionMismatch = "jurisdiction_mismatch";
		public const string AgeAssuranceUnavailable = "age_assurance_unavailable";
		public const string AgeVerificationRequired = "age_verification_required";
		public const string ParentalConsentRequired = "parental_consent_required";
		public const string JurisdictionProhibited = "jurisdiction_prohibited";
		public const string OwnAgeVerificationRequired = "own_age_verification_required";
		public const string ChildLiteAccessAvailable = "child_lite_access_available";
		/// <summary>The player can turn this feature on themselves and has not.</summary>
		public const string PlayerOptInRequired = "player_opt_in_required";
		public const string AgeGateNoPendingChallenge = "age_gate_no_pending_challenge";
		public const string AgeGateNoActiveSession = "age_gate_no_active_session";
		public const string AgeGateVendorRejected = "age_gate_vendor_rejected";
		public const string AgeGateJurisdictionUnknown = "age_gate_jurisdiction_unknown";
		public const string AgeGateAlreadyClassified = "age_gate_already_classified";
		public const string AgeGateDetailsOnFile = "age_gate_details_on_file";
		public const string ParentalConsentDenied = "parental_consent_denied";
		public const string AgeGateRetryNotYet = "age_gate_retry_not_yet";
		public const string AgeGateNothingToRetry = "age_gate_nothing_to_retry";
		public const string AlreadyOnWaitlist = "already_on_waitlist";
		public const string InviteAlreadyRedeemed = "invite_already_redeemed";
		public const string EmailSendFailed = "email_send_failed";
		public const string SteamAppNotFound = "steam_app_not_found";
		public const string InvalidAppName = "invalid_app_name";
		public const string ReleaseDayRequired = "release_day_required";
		public const string ClientClosedRequest = "client_closed_request";
		public const string SessionNotFound = "session_not_found";
		public const string SessionFull = "session_full";
		public const string SessionLocked = "session_locked";
		public const string KickedFromSession = "kicked_from_session";
		public const string AlreadyInSession = "already_in_session";
		public const string ConnectionNotBound = "connection_not_bound";
		public const string SessionUpdateRefused = "session_update_refused";
		public const string GameAccessRequired = "game_access_required";
		public const string RelayUnavailable = "relay_unavailable";
		public const string InvalidJoinPolicy = "invalid_join_policy";
		public const string CommunityInviteOnly = "community_invite_only";
		public const string OfficialCommunityMustStayPublic = "official_community_must_stay_public";
		public const string CommunityOpen = "community_open";
		public const string AlreadyCommunityMember = "already_community_member";
		public const string JoinRequestPending = "join_request_pending";
		public const string AppNotPublished = "app_not_published";
		public const string AppNotApproved = "app_not_approved";
		public const string OfficialNameReserved = "official_name_reserved";
		public const string InvalidChannelAudience = "invalid_channel_audience";
		public const string StudioOwnerChanged = "studio_owner_changed";
		public const string OwnerNotEligible = "owner_not_eligible";
		public const string InvalidReason = "invalid_reason";
		public const string LastSuperAdmin = "last_super_admin";
		public const string AdminStudioInvitesDisabled = "admin_studio_invites_disabled";
		public const string UploadMissing = "upload_missing";
		public const string UploadContentTypeMismatch = "upload_content_type_mismatch";
		public const string InsufficientGameItems = "insufficient_game_items";
		public const string IdempotencyConflict = "idempotency_conflict";
		public const string ItemNotConsumable = "item_not_consumable";
		public const string QuestSetChanged = "quest_set_changed";
		public const string BuildManifestInvalid = "build_manifest_invalid";
		public const string BuildUploadConflict = "build_upload_conflict";
		public const string BuildChunkReservationConflict = "build_chunk_reservation_conflict";
		public const string BuildStorageRecoveryInProgress = "build_storage_recovery_in_progress";
		/// <summary>The new chunks would take the game past its lifetime build storage limit.</summary>
		public const string BuildStorageQuotaExceeded = "build_storage_quota_exceeded";
		/// <summary>The account is disabled until it is re-enabled.</summary>
		public const string AccountDisabled = "account_disabled";
		/// <summary>The feature is switched off on this Haiven deployment.</summary>
		public const string FeatureDisabled = "feature_disabled";
		/// <summary>The account still owns communities. Delete or transfer each one before disabling it.</summary>
		public const string AccountOwnsCommunities = "account_owns_communities";
		/// <summary>A studio owns the community, so it cannot be transferred.</summary>
		public const string CommunityOwnedByStudio = "community_owned_by_studio";
		/// <summary>The community cannot be transferred to its current owner.</summary>
		public const string CommunityTransferSelfForbidden = "community_transfer_self_forbidden";
		/// <summary>The studio cannot be transferred to its current owner.</summary>
		public const string StudioTransferSelfForbidden = "studio_transfer_self_forbidden";
		/// <summary>The studio is frozen while its owner's account winds down.</summary>
		public const string StudioFrozen = "studio_frozen";
		/// <summary>A legal hold keeps the account, so it cannot be deleted.</summary>
		public const string LegalHoldActive = "legal_hold_active";
		/// <summary>The legal hold has already been released.</summary>
		public const string LegalHoldReleased = "legal_hold_released";
		/// <summary>The account is banned until the ban ends or is lifted.</summary>
		public const string AccountBanned = "account_banned";
		/// <summary>The ban to lift is not the one in force on the account.</summary>
		public const string AccountNotBanned = "account_not_banned";
		/// <summary>The account's deletion has started, so it can no longer be banned, unbanned or disabled.</summary>
		public const string AccountDeletionStarted = "account_deletion_started";
		/// <summary>This ban has already been appealed.</summary>
		public const string BanAlreadyAppealed = "ban_already_appealed";
		/// <summary>The ban can no longer be appealed, or its appeal answered.</summary>
		public const string BanAppealClosed = "ban_appeal_closed";
		/// <summary>The ban has no appeal waiting for an answer.</summary>
		public const string BanAppealNotPending = "ban_appeal_not_pending";
		/// <summary>The ban is no longer the latest on the account. Read the ban again before appealing.</summary>
		public const string BanChanged = "ban_changed";
		/// <summary>The account's last data export is still being built.</summary>
		public const string DataExportPending = "data_export_pending";
		/// <summary>The account requested a data export less than a day ago.</summary>
		public const string DataExportTooSoon = "data_export_too_soon";
		/// <summary>The data export is still being built, failed or has expired.</summary>
		public const string DataExportNotReady = "data_export_not_ready";
		/// <summary>Data exports are not available on this Haiven deployment.</summary>
		public const string DataExportUnavailable = "data_export_unavailable";
		/// <summary>The request waited too long for other work to finish. Nothing was changed, so retry shortly.</summary>
		public const string TemporarilyUnavailable = "temporarily_unavailable";
	}

	/// <summary>Error body of GET /age-gate/requirements, GET /announcements, GET /announcements/unread, and 204 more.</summary>
	public sealed class ErrorResponse
	{
		public string? Code { get; set; }

		public string? Message { get; set; }

		/// <summary>Permission names the feature an age refusal is about. On player_opt_in_required, the client sends it to POST /users/me/age-gate/enable-feature. Absent on other errors.</summary>
		public string? Permission { get; set; }

		/// <summary>Reason says which of the code's causes this response had. Only invalid_handoff_request sets it, and it is absent otherwise. Branch on code; use reason to name the fix, and accept a value you do not know.</summary>
		public string? Reason { get; set; }

		public string? RequestId { get; set; }

		public long? Status { get; set; }
	}

	/// <summary>Returned by POST /auth/handoff/exchange.</summary>
	public sealed class ExchangeHandoffResponse
	{
		public string? AccessToken { get; set; }

		public GameChatBootstrap? Chat { get; set; }

		/// <summary>ExpiresIn is the seconds left on the returned bearer. It is set for a web token and null for a game credential, which is durable and has no fixed expiry. Clients must accept both.</summary>
		public long? ExpiresIn { get; set; }

		public string? TokenType { get; set; }
	}

	/// <summary>Part of StoreApp.</summary>
	public sealed class ExternalLink
	{
		public string? Label { get; set; }

		public string? Link { get; set; }

		public string? Type { get; set; }
	}

	/// <summary>Part of VerificationOptions.</summary>
	public sealed class FacialAgeEstimationOptions
	{
		public long? FailIfUnder { get; set; }

		public long? PassIfOver { get; set; }
	}

	/// <summary>Sent by POST /users/me/age-gate/verification/facial-age-estimation.</summary>
	public sealed class FacialAgeEstimationRequest
	{
		public VerificationCriteria? Criteria { get; set; }

		public VerificationOptions? Options { get; set; }

		public string? SubjectEmail { get; set; }
	}

	/// <summary>Part of StoreFront.</summary>
	public sealed class FeaturedApp
	{
		/// <summary>Art is the portrait store art, null until one has passed moderation.</summary>
		public string? Art { get; set; }

		/// <summary>Featured is whether the app is in the store's hero right now.</summary>
		public bool? Featured { get; set; }

		public string? HeroImage { get; set; }

		public string? Id { get; set; }

		public bool? IsEarlyAccess { get; set; }

		public string? Name { get; set; }

		/// <summary>PublishedAt is when the app first went live on Haiven.</summary>
		public string? PublishedAt { get; set; }

		public string? ReleaseDate { get; set; }

		/// <summary>ReleaseKind says what ReleaseDate means: tba and coming_soon have no date, year and month are estimates dated the first of their period, and day is the launch date. Only a day that has passed means the game is out.</summary>
		public string? ReleaseKind { get; set; }

		public string? ShortDescription { get; set; }

		public List<Tag>? Tags { get; set; }
	}

	/// <summary>Sent by POST /auth/sso/result.</summary>
	public sealed class FederatedResultRequest
	{
		/// <summary>Code is the one the callback put in the completion URL.</summary>
		public string? Code { get; set; }

		/// <summary>Verifier is the secret whose S256 hash started the sign-in.</summary>
		public string? Verifier { get; set; }
	}

	/// <summary>Returned by POST /auth/sso/result.</summary>
	public sealed class FederatedResultResponse
	{
		/// <summary>AccessToken and RefreshToken are set for a signed_in outcome.</summary>
		public string? AccessToken { get; set; }

		/// <summary>ContinuationToken carries a signup or link_required outcome to its next request, which redeems it once.</summary>
		public string? ContinuationToken { get; set; }

		public string? Email { get; set; }

		/// <summary>Outcome says what the client does next. - signed_in: the player is signed in. AccessToken and RefreshToken are set, and the refresh cookie with them, as POST /auth/login does. - signup: a new player, who finishes with POST /auth/signup. - link_required: the email belongs to a password account. POST /auth/login with that account's password links the provider and signs in.</summary>
		public string? Outcome { get; set; }

		/// <summary>Provider and Email are the provider's and the email it gave, for a signup or link_required outcome.</summary>
		public string? Provider { get; set; }

		public string? RefreshToken { get; set; }
	}

	public sealed class FeedbackRequest
	{
		public string? Label { get; set; }
	}

	public sealed class FeedbackResult
	{
		public string? Label { get; set; }

		public string? RunId { get; set; }

		public bool? Saved { get; set; }
	}

	/// <summary>Part of UserFeedbackRequest.</summary>
	public sealed class FeedbackScreenshot
	{
		public string? FileName { get; set; }

		public string? RawContent { get; set; }
	}

	/// <summary>Returned by GET /chat/channels/{channel_id}/messages.</summary>
	public sealed class FetchMessagesResponse
	{
		public long? Count { get; set; }

		public List<MessageResponse>? Messages { get; set; }

		public string? NextCursor { get; set; }
	}

	/// <summary>Sent by POST /auth/forgot-password.</summary>
	public sealed class ForgotPasswordRequest
	{
		public string? Username { get; set; }
	}

	/// <summary>Returned by GET /users/me/friends.</summary>
	public sealed class FriendListing
	{
		public string? AvatarFrame { get; set; }

		public string? CreatedAt { get; set; }

		public string? DisplayName { get; set; }

		public bool? Favorite { get; set; }

		public string? FriendId { get; set; }

		public string? Id { get; set; }

		/// <summary>LastSeenAt is when the friend last appeared to go offline. It is null while they show as online, away or busy, when their presence can't be read, and for anyone who hasn't gone offline since it started being kept.</summary>
		public string? LastSeenAt { get; set; }

		public PresenceMessage? Presence { get; set; }

		public string? ProfileImageUrl { get; set; }

		public long? SortOrder { get; set; }

		public string? Username { get; set; }
	}

	/// <summary>Sent by PATCH /users/me/friends/{relationship_id}/settings.</summary>
	public sealed class FriendOptions
	{
		public bool? Favorite { get; set; }

		public long? SortOrder { get; set; }
	}

	/// <summary>Returned by GET /users/me/friends/requests, GET /users/me/friends/requests/pending.</summary>
	public sealed class FriendRequest
	{
		public string? AvatarFrame { get; set; }

		public string? CreatedAt { get; set; }

		public string? DisplayName { get; set; }

		public string? FriendId { get; set; }

		public string? Id { get; set; }

		public string? ProfileImageUrl { get; set; }

		public string? Username { get; set; }
	}

	/// <summary>Returned by GET /games/{game_id}/access.</summary>
	public sealed class GameAccessResponse
	{
		/// <summary>Access is true when the caller may launch the game.</summary>
		public bool? Access { get; set; }

		/// <summary>Basis names why; null when there is no access.</summary>
		public string? Basis { get; set; }

		/// <summary>Permanent is true when the access has no end.</summary>
		public bool? Permanent { get; set; }

		/// <summary>RefundHold is true while a refund of the purchase is pending. It is always false until the refund hold exists.</summary>
		public bool? RefundHold { get; set; }

		/// <summary>ValidTo is when time-limited access ends; null when it is permanent or there is none. Phase 1 never sends a time-limited answer.</summary>
		public string? ValidTo { get; set; }
	}

	/// <summary>Part of ExchangeHandoffResponse, HandoffCredential.</summary>
	public sealed class GameChatBootstrap
	{
		public List<GameChatChannel>? Channels { get; set; }

		public string? CommunityId { get; set; }

		public string? DefaultChannelId { get; set; }

		public string? State { get; set; }
	}

	/// <summary>Part of GameChatBootstrap.</summary>
	public sealed class GameChatChannel
	{
		public string? Id { get; set; }

		public string? Name { get; set; }
	}

	/// <summary>Part of GameCredentialsResponse.</summary>
	public sealed class GameCredentialResponse
	{
		/// <summary>AppID is the game's public App ID.</summary>
		public long? AppId { get; set; }

		public string? CredentialId { get; set; }

		public string? ExpiresAt { get; set; }

		public string? GameTitle { get; set; }

		public string? IntegrationId { get; set; }

		public string? IssuedAt { get; set; }

		public string? RevokedAt { get; set; }

		/// <summary>SignedOutAt is when the account logged out of its games, for a credential issued before then: the game is signed out, not live.</summary>
		public string? SignedOutAt { get; set; }
	}

	/// <summary>Returned by GET /users/me/game-credentials.</summary>
	public sealed class GameCredentialsResponse
	{
		public List<GameCredentialResponse>? Items { get; set; }
	}

	/// <summary>Returned by POST /users/me/age-gate/challenge/generate-otp.</summary>
	public sealed class GenerateOTPResponse
	{
		public string? ExpiresAt { get; set; }

		public string? Otp { get; set; }
	}

	/// <summary>Part of Roster.</summary>
	public sealed class GlobalChat
	{
		public string? ChatChannelId { get; set; }

		/// <summary>Key is the name the game gave this chat.</summary>
		public string? Key { get; set; }
	}

	public sealed class GrantItemResponse
	{
		/// <summary>EventID names the grant: the journal entry of a consumable, the grant of a durable item, or the request itself when the player already held it.</summary>
		public string? EventId { get; set; }

		public string? ItemRef { get; set; }

		/// <summary>Quantity is the balance after the grant, or 1 for a durable item.</summary>
		public long? Quantity { get; set; }

		/// <summary>Revision is the revision of the game's inventory after the grant, the value the inventory read answers for the same records.</summary>
		public string? Revision { get; set; }
	}

	/// <summary>Returned by GET /chat/communities/{community_id}/groups, POST /chat/communities/{community_id}/groups, PATCH /chat/communities/{community_id}/groups/{group_id}.</summary>
	public sealed class GroupResponse
	{
		public string? Color { get; set; }

		public string? CommunityId { get; set; }

		public string? CreatedAt { get; set; }

		/// <summary>Icon is the group's emoji, or null when the group has none.</summary>
		public Emoji? Icon { get; set; }

		public string? Id { get; set; }

		public string? Name { get; set; }

		public string? UpdatedAt { get; set; }
	}

	/// <summary>Returned by GET /auth/handoff/credential.</summary>
	public sealed class HandoffCredential
	{
		public string? AccessToken { get; set; }

		public GameChatBootstrap? Chat { get; set; }

		/// <summary>ExpiresAt is when the returned bearer expires. It is set for a web token and null for a game credential, which is durable and has no fixed expiry. Clients must accept both.</summary>
		public string? ExpiresAt { get; set; }

		public string? TokenType { get; set; }
	}

	/// <summary>Returned by GET /auth/handoff/config.</summary>
	public sealed class HandoffEntry
	{
		public string? Completion { get; set; }

		public string? DisplayName { get; set; }

		/// <summary>EnvironmentID is the public Environment ID for this handoff.</summary>
		public string? EnvironmentId { get; set; }

		public string? Instructions { get; set; }

		public string? InstructionsId { get; set; }

		/// <summary>IntegrationID is the deprecated name for environmentId and carries the same value.</summary>
		public string? IntegrationId { get; set; }

		public string? RedirectUri { get; set; }
	}

	/// <summary>Sent by POST /users/me/age-gate/verification/id.</summary>
	public sealed class IDVerificationRequest
	{
		public VerificationCriteria? Criteria { get; set; }

		public VerificationOptions? Options { get; set; }

		public string? SubjectEmail { get; set; }
	}

	/// <summary>Sent by POST /sdk/analytics/events.</summary>
	public sealed class IngestAnalyticsRequest
	{
		public AnalyticsContext? Context { get; set; }

		public List<AnalyticsEvent>? Events { get; set; }
	}

	/// <summary>Returned by POST /sdk/analytics/events.</summary>
	public sealed class IngestAnalyticsResponse
	{
		/// <summary>Accepted counts events stored for the first time, plus events accepted only to discard. Those are legacy player-action types, and any non-Essential event from an account the minor floor applies to. A discarded event counts again on every retry. It was not stored, so it is not a duplicate.</summary>
		public long? Accepted { get; set; }

		/// <summary>Duplicate counts events already stored by an earlier attempt.</summary>
		public long? Duplicate { get; set; }

		public List<AnalyticsRejection>? Rejected { get; set; }
	}

	/// <summary>Returned by GET /users/me/interests, PATCH /users/me/interests. Sent by PATCH /users/me/interests.</summary>
	public sealed class Interests
	{
		public bool? Community { get; set; }

		public bool? Develop { get; set; }

		public bool? Influence { get; set; }

		public bool? Play { get; set; }
	}

	/// <summary>Part of InventoryResponse.</summary>
	public sealed class InventoryItemResponse
	{
		/// <summary>AppID is the public App ID of the game an item of source game belongs to. Only a web bearer gets it.</summary>
		public long? AppId { get; set; }

		/// <summary>Consumable is whether quantity is a balance the game spends. A durable item has quantity 1.</summary>
		public bool? Consumable { get; set; }

		/// <summary>ConsumeAccess is who may spend a consumable: the game client, or only the game server. Only a game credential gets it, on a consumable; the SDK spends a consumable offline only when its snapshot says client.</summary>
		public string? ConsumeAccess { get; set; }

		/// <summary>Kind is the item's kind, such as avatar_frame or game_item. Only a web bearer gets it.</summary>
		public string? Kind { get; set; }

		public long? Quantity { get; set; }

		public string? Ref { get; set; }

		/// <summary>Source is haiven for what Haiven gave the player, and game for an item a game defined or lists for access. A game may grant and spend only its own game items, by the rights its studio set.</summary>
		public string? Source { get; set; }
	}

	/// <summary>Returned by GET /users/me/inventory.</summary>
	public sealed class InventoryResponse
	{
		public List<InventoryItemResponse>? Items { get; set; }

		/// <summary>Revision names the records of a game's answer and is also its ETag. A game compares it only for equality. A web bearer does not get it.</summary>
		public string? Revision { get; set; }

		/// <summary>Snapshot is the signed offline copy of a game's answer, a JWS with typ haiven-offline+jwt. It is left out while the deployment's offline inventory snapshot is off, and for a web bearer.</summary>
		public string? Snapshot { get; set; }
	}

	/// <summary>Sent by POST /games/{game_id}/sessions/{session_id}/invites.</summary>
	public sealed class InviteRequest
	{
		public string? UserId { get; set; }
	}

	/// <summary>Returned by GET /chat/communities/{community_id}/invites, POST /chat/communities/{community_id}/invites, GET /invites/{code}, and 1 more.</summary>
	public sealed class InviteResponse
	{
		public List<string>? AssignedRoles { get; set; }

		public string? Code { get; set; }

		public EntityInfo? Community { get; set; }

		public string? CreatedAt { get; set; }

		public UserInfo? CreatedBy { get; set; }

		public string? ExpiresAt { get; set; }

		public bool? IssuedByPlatform { get; set; }

		public EntityInfo? Studio { get; set; }

		public UserInfo? Target { get; set; }

		public long? UseCount { get; set; }

		public long? UsesAllowed { get; set; }
	}

	public sealed class ItemQuantityRequest
	{
		/// <summary>Quantity is how many to grant or spend, 1 to 1000000. A grant of a durable item takes 1.</summary>
		public long Quantity { get; set; }
	}

	/// <summary>Sent by POST /games/{game_id}/sessions/{session_id}/members.</summary>
	public sealed class JoinRequest
	{
		public string? AdmissionId { get; set; }

		public string? ConnectionId { get; set; }

		/// <summary>JoinCode is the six-character code of a private session, or null.</summary>
		public string? JoinCode { get; set; }

		public string? ResumeToken { get; set; }
	}

	/// <summary>Returned by POST /games/{game_id}/sessions/{session_id}/members.</summary>
	public sealed class JoinResponse
	{
		/// <summary>ChatChannelID identifies the automatic global chat every participant joins.</summary>
		public string? ChatChannelId { get; set; }

		public string? HostUserId { get; set; }

		public string? JoinPayload { get; set; }

		public string? ParticipationId { get; set; }

		public string? RelayPolicy { get; set; }

		public string? SessionId { get; set; }

		public string? State { get; set; }
	}

	/// <summary>Sent by POST /users/me/age-gate/verification/jurisdiction-appeal.</summary>
	public sealed class JurisdictionAppealRequest
	{
		public string? ClaimedJurisdiction { get; set; }

		public VerificationOptions? Options { get; set; }
	}

	/// <summary>Returned by GET /public/offline/keys.</summary>
	public sealed class KeysResponse
	{
		/// <summary>KeySet is a JWS signed by a Haiven root key over the public signing keys, or null when both offline snapshots are off.</summary>
		public string? KeySet { get; set; }
	}

	/// <summary>Part of CommunityMembersPage.</summary>
	public sealed class ListCommunityMembersResponse
	{
		public string? AvatarFrame { get; set; }

		public string? DisplayName { get; set; }

		public List<CommunityGroupSummary>? Groups { get; set; }

		public string? JoinedAt { get; set; }

		public PresenceMessage? Presence { get; set; }

		public string? ProfileImageUrl { get; set; }

		public List<CommunityRoleSummary>? Roles { get; set; }

		public string? UserId { get; set; }
	}

	/// <summary>Part of StudioProfileResponse.</summary>
	public sealed class ListExternalLinks
	{
		public string? Id { get; set; }

		public string? Label { get; set; }

		public string? Link { get; set; }

		public string? LinkType { get; set; }
	}

	/// <summary>Returned by GET /users/me/emoji.</summary>
	public sealed class ListResponse
	{
		public List<Pack>? Packs { get; set; }
	}

	/// <summary>Returned by GET /users/me/sessions.</summary>
	public sealed class ListSessionsResponse
	{
		public List<SessionResponse>? Sessions { get; set; }
	}

	/// <summary>Part of SessionList.</summary>
	public sealed class ListedSession
	{
		public string? HostUserId { get; set; }

		public long? MaxMembers { get; set; }

		public long? MemberCount { get; set; }

		public Dictionary<string, string>? Metadata { get; set; }

		public string? RelayPolicy { get; set; }

		public string? SessionId { get; set; }

		public string? State { get; set; }

		public string? Visibility { get; set; }
	}

	/// <summary>Part of AgeGateStatus.</summary>
	public sealed class LockedFeature
	{
		public string Code { get; set; } = null!;

		public string Permission { get; set; } = null!;
	}

	/// <summary>Sent by POST /auth/login.</summary>
	public sealed class LoginRequest
	{
		/// <summary>ContinuationToken is set only to link an SSO sign-in that ended in link_required. The provider is linked once the password is right.</summary>
		public string? ContinuationToken { get; set; }

		public string? Password { get; set; }

		public string? Session { get; set; }

		/// <summary>Username is the account's username or email</summary>
		public string? Username { get; set; }
	}

	/// <summary>Returned by POST /auth/challenge, POST /auth/login, POST /auth/refresh.</summary>
	public sealed class LoginResponse
	{
		public string? AccessToken { get; set; }

		public ChallengeInfo? Challenge { get; set; }

		public string? RefreshToken { get; set; }
	}

	/// <summary>Part of Roster.</summary>
	public sealed class MemberChat
	{
		/// <summary>ChatChannelID is the chat's channel: send, read and report on it as on the session's global chat.</summary>
		public string? ChatChannelId { get; set; }

		/// <summary>MemberUserIDs lists the players the chat was declared with, in user ID order.</summary>
		public List<string>? MemberUserIds { get; set; }
	}

	/// <summary>Returned by DELETE /chat/messages/{message_id}. Part of MessageSubmission.</summary>
	public sealed class MessageEvent
	{
		public Summary? Author { get; set; }

		public string? AuthorId { get; set; }

		public string? ChannelId { get; set; }

		public string? ClientMessageId { get; set; }

		public string? Content { get; set; }

		public string? CreatedAt { get; set; }

		/// <summary>CustomEmoji is the platform emoji Content writes as &lt;:name:id&gt;.</summary>
		public List<CustomEmoji>? CustomEmoji { get; set; }

		public string? Id { get; set; }

		public string? ParentMessageId { get; set; }

		public string? UpdatedAt { get; set; }
	}

	/// <summary>Sent by POST /chat/messages/{message_id}/report.</summary>
	public sealed class MessageReportRequest
	{
		public string? Details { get; set; }

		public string? Reason { get; set; }
	}

	/// <summary>Part of FetchMessagesResponse.</summary>
	public sealed class MessageResponse
	{
		public Summary? Author { get; set; }

		public string? AuthorId { get; set; }

		public string? ChannelId { get; set; }

		public string? Content { get; set; }

		public string? CreatedAt { get; set; }

		/// <summary>CustomEmoji is the platform emoji Content writes as &lt;:name:id&gt;. A token whose id is not here names an emoji that no longer exists.</summary>
		public List<CustomEmoji>? CustomEmoji { get; set; }

		public string? Id { get; set; }

		public IHaivenJsonNode? LastReplyTime { get; set; }

		public string? ParentMessageId { get; set; }

		/// <summary>Reactions is each emoji on the message as the reader sees it.</summary>
		public List<Reaction>? Reactions { get; set; }

		public long? ReplyCount { get; set; }

		public string? UpdatedAt { get; set; }

		public List<string>? UserReplyIds { get; set; }
	}

	/// <summary>Returned by POST /chat/messages, PATCH /chat/messages.</summary>
	public sealed class MessageSubmission
	{
		public MessageEvent? Message { get; set; }

		public string? ModerationState { get; set; }
	}

	/// <summary>Part of MessageSubmission.</summary>
	public static class ModerationState
	{
		public const string ModerationPending = "pending";
		public const string ModerationAllowed = "allowed";
		public const string ModerationWarned = "warned";
		public const string ModerationReviewPending = "review_pending";
		public const string ModerationHidden = "hidden";
		public const string ModerationBlocked = "blocked";
	}

	/// <summary>Returned by GET /motd.</summary>
	public sealed class Motd
	{
		public string? Body { get; set; }

		/// <summary>EndsAt is absent while the message runs until an admin deactivates it.</summary>
		public string? EndsAt { get; set; }

		public string? Id { get; set; }

		public string? StartsAt { get; set; }

		public string? Title { get; set; }

		/// <summary>URL is an absolute https link for the message's call to action.</summary>
		public string? Url { get; set; }
	}

	/// <summary>Returned by GET /notifications/unread. Part of OnLoadResponse.</summary>
	public sealed class Notification
	{
		public string? Body { get; set; }

		public string? CreatedAt { get; set; }

		public List<long>? Data { get; set; }

		public string? Id { get; set; }

		public bool? IsRead { get; set; }

		public string? Kind { get; set; }

		public string? Title { get; set; }

		public string? UpdatedAt { get; set; }

		public string? UserId { get; set; }

		public string? Variety { get; set; }
	}

	/// <summary>Part of UserSettingsData.</summary>
	public sealed class NotificationsSettings
	{
		public EmailNotifications? EmailNotifications { get; set; }

		public PushNotifications? PushNotifications { get; set; }
	}

	/// <summary>Returned by GET /notifications.</summary>
	public sealed class OnLoadResponse
	{
		public List<Notification>? Notifications { get; set; }

		public List<Notification>? Unread { get; set; }
	}

	/// <summary>Error body of PUT /users/me/disable.</summary>
	public sealed class OwnedCommunitiesErrorResponse
	{
		public string? Code { get; set; }

		public List<OwnedCommunity>? Communities { get; set; }

		public string? Message { get; set; }

		/// <summary>Permission names the feature an age refusal is about. On player_opt_in_required, the client sends it to POST /users/me/age-gate/enable-feature. Absent on other errors.</summary>
		public string? Permission { get; set; }

		/// <summary>Reason says which of the code's causes this response had. Only invalid_handoff_request sets it, and it is absent otherwise. Branch on code; use reason to name the fix, and accept a value you do not know.</summary>
		public string? Reason { get; set; }

		public string? RequestId { get; set; }

		public long? Status { get; set; }
	}

	/// <summary>Part of OwnedCommunitiesErrorResponse.</summary>
	public sealed class OwnedCommunity
	{
		public string? Id { get; set; }

		public string? Name { get; set; }
	}

	/// <summary>Part of ListResponse.</summary>
	public sealed class Pack
	{
		public List<Emoji>? Emoji { get; set; }

		public string? Id { get; set; }

		public string? Name { get; set; }
	}

	/// <summary>Returned by POST /users/me/age-gate/parent-link/cancel.</summary>
	public sealed class ParentLinkCancelResponse
	{
		public bool? Cancelled { get; set; }
	}

	/// <summary>Sent by POST /users/me/age-gate/parent-link/invite.</summary>
	public sealed class ParentLinkInviteRequest
	{
		public string? Locale { get; set; }

		public string? ParentEmail { get; set; }

		public string? PlayerName { get; set; }
	}

	/// <summary>Returned by POST /users/me/age-gate/parent-link/invite.</summary>
	public sealed class ParentLinkInviteResponse
	{
		public bool? Sent { get; set; }
	}

	/// <summary>Returned by GET /users/me/age-gate/parent-link/status.</summary>
	public sealed class ParentLinkStatus
	{
		public string? Status { get; set; }
	}

	/// <summary>Part of CreateRoleRequest, Definition, UpdateRoleRequest.</summary>
	public static class Permission
	{
		public const string CommunityEdit = "community.edit";
		public const string CommunityManageRoles = "community.manage_roles";
		public const string CommunityManageGroups = "community.manage_groups";
		public const string CommunityManageMembers = "community.manage_members";
		public const string CommunityManageChannels = "community.manage_channels";
		public const string CommunityInviteMembers = "community.invite_members";
		public const string CommunityManageMessages = "community.manage_messages";
		public const string CommunityViewInsights = "community.view_insights";
		public const string ChannelSendMessage = "channel.send_message";
		public const string StudioEdit = "studio.edit";
		public const string StudioManageApp = "studio.manage_app";
		public const string StudioManageRoles = "studio.manage_roles";
		public const string StudioManageMembers = "studio.manage_members";
		public const string StudioInviteMembers = "studio.invite_members";
		public const string StudioManageKeys = "studio.manage_keys";
		public const string AppEdit = "app.edit";
		public const string AppUploadBuild = "app.upload_build";
		public const string AppViewSDK = "app.view_sdk";
		public const string AppManageIntegrations = "app.manage_integrations";
		public const string AppManageServerKeys = "app.manage_server_keys";
		public const string AppManageRewards = "app.manage_rewards";
		public const string AppManageItems = "app.manage_items";
		public const string AppManagePricing = "app.manage_pricing";
		public const string AppManageRoles = "app.manage_roles";
	}

	/// <summary>Part of RewardEligibilityResponse.</summary>
	public sealed class PlayerStatus
	{
		/// <summary>Code names the status. It is an open vocabulary: the server sends only the codes listed here, and a client keeps, logs and forwards a code it does not know.</summary>
		public string? Code { get; set; }

		/// <summary>Since is when the player first held the status at this tier.</summary>
		public string? Since { get; set; }

		/// <summary>Tier is the highest tier the player holds, or null for a status without tiers. Each status documents its own tiers in docs/features/rewards.md.</summary>
		public string? Tier { get; set; }
	}

	/// <summary>Part of UserSettingsData.</summary>
	public sealed class PreferenceSettings
	{
	}

	/// <summary>Returned by GET /users/me/presence. Part of FriendListing, ListCommunityMembersResponse, PublicUserProfileResponse, and 1 more.</summary>
	public sealed class PresenceMessage
	{
		public Availability? Availability { get; set; }

		public Status? Status { get; set; }

		public string? UserId { get; set; }
	}

	/// <summary>Part of UserSettingsData.</summary>
	public sealed class PrivacySettings
	{
		public Profile? Profile { get; set; }
	}

	/// <summary>Part of PrivacySettings.</summary>
	public sealed class Profile
	{
		public string? Bio { get; set; }

		public string? General { get; set; }

		public bool? HelpImprove { get; set; }

		public string? MutualFriends { get; set; }

		public string? MutualGames { get; set; }

		public string? RecentAccolades { get; set; }

		public string? ShowActivity { get; set; }

		public bool? ShowOnlineStatus { get; set; }
	}

	/// <summary>Part of PublicUserProfileResponse.</summary>
	public sealed class ProfileStudio
	{
		public string? Id { get; set; }

		public string? Name { get; set; }

		public string? ProfileImageUrl { get; set; }

		public string? Slug { get; set; }
	}

	/// <summary>Returned by GET /chat/communities/discovery.</summary>
	public sealed class PublicCommunitiesListResponse
	{
		/// <summary>ActiveNowCount is how many members are online, away or busy right now; invisible ones are left out.</summary>
		public long? ActiveNowCount { get; set; }

		/// <summary>AppID is the game the community is about, or null.</summary>
		public string? AppId { get; set; }

		public string? CoverUrl { get; set; }

		public string? CreatedAt { get; set; }

		public string? IconUrl { get; set; }

		public string? Id { get; set; }

		/// <summary>IsOfficial is true for the community a game points at as its official one (apps.official_community_id).</summary>
		public bool? IsOfficial { get; set; }

		/// <summary>JoinPolicy is invite_only for a community that can be neither joined nor previewed from here.</summary>
		public string? JoinPolicy { get; set; }

		/// <summary>JoinRequested is true once the caller has asked to join, until they may ask again.</summary>
		public bool? JoinRequested { get; set; }

		/// <summary>LastActiveAt is when a public channel last had a visible message; null if none has.</summary>
		public string? LastActiveAt { get; set; }

		public long? MemberCount { get; set; }

		public string? Name { get; set; }
	}

	/// <summary>Part of StudioProfileResponse.</summary>
	public sealed class PublicStudioApp
	{
		public string? HeroImageUrl { get; set; }

		public bool? IsEarlyAccess { get; set; }

		public string? LongDescription { get; set; }

		public string? Name { get; set; }

		public string? ReleaseDate { get; set; }

		public string? ReleaseKind { get; set; }

		public string? ShortDescription { get; set; }

		public string? SquareImageUrl { get; set; }

		public List<PublicStudioAppTag>? Tags { get; set; }
	}

	/// <summary>Part of PublicStudioApp.</summary>
	public sealed class PublicStudioAppTag
	{
		public string? Id { get; set; }

		public string? Name { get; set; }
	}

	/// <summary>Returned by GET /public/users/{username}.</summary>
	public sealed class PublicUserProfileResponse
	{
		public string? AvatarFrame { get; set; }

		public string? Bio { get; set; }

		public string? CreatedAt { get; set; }

		public string? DisplayName { get; set; }

		public string? Headline { get; set; }

		public string? Id { get; set; }

		public List<Summary>? MutualFriends { get; set; }

		public PresenceMessage? Presence { get; set; }

		public string? ProfileBannerUrl { get; set; }

		public string? ProfileImageUrl { get; set; }

		public List<ProfileStudio>? Studios { get; set; }

		public string? Username { get; set; }

		public string? Visibility { get; set; }
	}

	/// <summary>Returned by POST /subscriptions/me/purchases, POST /subscriptions/me/purchases/{purchase_intent_id}/pay. Part of SubscriptionState.</summary>
	public sealed class Purchase
	{
		public string? AcceptBefore { get; set; }

		public string? FundingOfferCode { get; set; }

		public string? Id { get; set; }

		public string? Kind { get; set; }

		public string? PeriodEnd { get; set; }

		public string? PeriodStart { get; set; }

		public long? PriceCredits { get; set; }

		public bool? SpendRequested { get; set; }

		public string? State { get; set; }
	}

	/// <summary>Part of NotificationsSettings.</summary>
	public sealed class PushNotifications
	{
		public bool? AchievementsUnlocked { get; set; }

		public bool? FriendRequests { get; set; }

		public bool? GameInvites { get; set; }

		public bool? GameUpdates { get; set; }

		public bool? Mentions { get; set; }

		public bool? Messages { get; set; }
	}

	/// <summary>Part of MessageResponse.</summary>
	public sealed class Reaction
	{
		public long? Count { get; set; }

		public Emoji? Emoji { get; set; }

		/// <summary>Me is whether the reader reacted with this emoji.</summary>
		public bool? Me { get; set; }

		/// <summary>Users is the first people to react with this emoji, oldest first, at most ten.</summary>
		public List<Reactor>? Users { get; set; }
	}

	/// <summary>Part of Reaction.</summary>
	public sealed class Reactor
	{
		public string? DisplayName { get; set; }

		public string? Id { get; set; }
	}

	/// <summary>Sent by POST /auth/reenable.</summary>
	public sealed class ReenableRequest
	{
		/// <summary>Ticket is the reenableTicket a refused sign-in answered with.</summary>
		public string Ticket { get; set; } = null!;
	}

	/// <summary>Returned by GET /users/me/referrals.</summary>
	public sealed class ReferralResponse
	{
		public string? Code { get; set; }
	}

	/// <summary>Sent by POST /auth/logout, POST /auth/refresh.</summary>
	public sealed class RefreshRequest
	{
		public string? RefreshToken { get; set; }
	}

	/// <summary>Part of AnalyticsRejection.</summary>
	public static class RejectReason
	{
		public const string RejectInvalidEventID = "invalid_event_id";
		public const string RejectUnknownType = "unknown_type";
		public const string RejectInvalidOccurredAt = "invalid_occurred_at";
		public const string RejectInvalidAnalyticsSessionID = "invalid_analytics_session_id";
		public const string RejectInvalidProperties = "invalid_properties";
	}

	/// <summary>Returned by DELETE /users/me/friends/{relationship_id}.</summary>
	public sealed class RemovedFriend
	{
		public string? FriendId { get; set; }
	}

	/// <summary>Sent by POST /users/me/report.</summary>
	public sealed class ReportRequest
	{
		public string? Details { get; set; }

		public string? Reason { get; set; }

		public string? ReportedId { get; set; }
	}

	/// <summary>Sent by POST /sdk/telemetry/errors.</summary>
	public sealed class ReportTelemetryErrorRequest
	{
		public List<TelemetryAnnotation>? Annotations { get; set; }

		public TelemetryError? Error { get; set; }

		public string? EventId { get; set; }

		public string? OccurredAt { get; set; }

		public AnalyticsContext? Runtime { get; set; }

		public string? SessionId { get; set; }
	}

	/// <summary>Returned by POST /sdk/telemetry/errors.</summary>
	public sealed class ReportTelemetryErrorResponse
	{
		/// <summary>Accepted is true when this attempt stored the report, or when the minor floor discarded it.</summary>
		public bool? Accepted { get; set; }

		/// <summary>Duplicate is true when an earlier attempt already stored this eventId.</summary>
		public bool? Duplicate { get; set; }
	}

	/// <summary>Sent by POST /users/me/age-gate/request-access.</summary>
	public sealed class RequestAccessRequest
	{
		public string? Locale { get; set; }

		public string ParentEmail { get; set; } = null!;
	}

	/// <summary>Part of SystemRequirements.</summary>
	public sealed class Requirements
	{
		public string? Graphics { get; set; }

		public string? Memory { get; set; }

		public string? Notes { get; set; }

		public string? OsDescription { get; set; }

		public string? Processor { get; set; }

		public string? Storage { get; set; }
	}

	/// <summary>Sent by POST /auth/signup/resend-code.</summary>
	public sealed class ResendConfirmationCodeRequest
	{
		public string? Email { get; set; }

		public string? Secret { get; set; }
	}

	/// <summary>Returned by POST /auth/signup/resend-code.</summary>
	public sealed class ResendConfirmationCodeResponse
	{
		public string? Secret { get; set; }
	}

	/// <summary>Sent by POST /subscriptions/me/purchases.</summary>
	public sealed class ReservePurchaseRequest
	{
		public long? PurchaseRevision { get; set; }
	}

	/// <summary>Sent by POST /auth/challenge.</summary>
	public sealed class RespondToChallengeRequest
	{
		public string? ChallengeName { get; set; }

		/// <summary>ContinuationToken is the one login was given, when it was linking an SSO sign-in. The link is made once the challenge is cleared.</summary>
		public string? ContinuationToken { get; set; }

		public Dictionary<string, string>? Responses { get; set; }

		public string? Session { get; set; }

		public string? Username { get; set; }
	}

	/// <summary>Returned by POST /environments/rewards/claims, POST /environments/rewards/claims/{claim_id}/confirm, POST /integrations/rewards/claims, and 2 more.</summary>
	public sealed class RewardClaimResponse
	{
		public string? ClaimId { get; set; }

		public string? ClaimedAt { get; set; }

		/// <summary>Confirmation is client_reported when only the player's client vouched for the claim, server_confirmed once the game's server did.</summary>
		public string? Confirmation { get; set; }

		/// <summary>ConfirmedAt is when the game's server confirmed the claim, or null.</summary>
		public string? ConfirmedAt { get; set; }

		public string? IntegrationId { get; set; }

		public string? RewardRef { get; set; }

		/// <summary>Sandbox is true for a test claim kept apart from live rewards.</summary>
		public bool? Sandbox { get; set; }

		/// <summary>Status is null for a subscriber claim and the open status code otherwise.</summary>
		public string? Status { get; set; }
	}

	/// <summary>Returned by GET /users/me/rewards/eligibility.</summary>
	public sealed class RewardEligibilityResponse
	{
		public string? AsOf { get; set; }

		/// <summary>Basis names why: active_subscription or no_subscription.</summary>
		public string? Basis { get; set; }

		/// <summary>Eligible is true when the account holds an active Haiven subscription.</summary>
		public bool? Eligible { get; set; }

		/// <summary>ProjectionVersion is the entitlement projection version this answer was read at, the same counter GET /users/me/entitlements returns. A game credential does not get it: it counts the whole account, so a game would learn of a purchase in another game.</summary>
		public long? ProjectionVersion { get; set; }

		/// <summary>Sandbox is true for eligibility in a registered sandbox environment.</summary>
		public bool? Sandbox { get; set; }

		/// <summary>Statuses are the recognitions the player holds that games may see, such as founder. Empty, never null, when there are none. A status does not make an account eligible.</summary>
		public List<PlayerStatus>? Statuses { get; set; }

		/// <summary>SubscriptionValidTo is when the qualifying subscription ends; null when it has no end or there is none.</summary>
		public string? SubscriptionValidTo { get; set; }
	}

	/// <summary>Returned by GET /permissions/{resource_id}/roles, POST /permissions/{resource_id}/roles, PATCH /permissions/{resource_id}/roles/{role_id}.</summary>
	public sealed class Role
	{
		public string? AppId { get; set; }

		public string? Color { get; set; }

		public string? CommunityId { get; set; }

		public string? CreatedAt { get; set; }

		public string? Icon { get; set; }

		public string? Id { get; set; }

		public bool? IsSystem { get; set; }

		public string? Name { get; set; }

		public List<string>? Permissions { get; set; }

		public string? StudioId { get; set; }

		public string? UpdatedAt { get; set; }
	}

	/// <summary>Returned by GET /games/{game_id}/sessions/{session_id}, PATCH /games/{game_id}/sessions/{session_id}.</summary>
	public sealed class Roster
	{
		/// <summary>ChatChannelID is the session's automatic global chat, which every member is in.</summary>
		public string? ChatChannelId { get; set; }

		/// <summary>GlobalChats are the global chats the game defined. Empty until it defines one. The automatic chat above is not in this list.</summary>
		public List<GlobalChat>? GlobalChats { get; set; }

		public string? HostUserId { get; set; }

		public string? JoinCode { get; set; }

		public string? JoinPayload { get; set; }

		public long? MaxMembers { get; set; }

		/// <summary>MemberChats lists the caller's active member chats, excluding chats declared by a player they blocked.</summary>
		public List<MemberChat>? MemberChats { get; set; }

		public List<RosterMember>? Members { get; set; }

		public Dictionary<string, string>? Metadata { get; set; }

		public string? RelayPolicy { get; set; }

		public string? SessionId { get; set; }

		public string? State { get; set; }

		public string? Visibility { get; set; }
	}

	/// <summary>Part of Roster.</summary>
	public sealed class RosterMember
	{
		public bool? IsHost { get; set; }

		public string? ParticipationId { get; set; }

		public string? State { get; set; }

		public string? UserId { get; set; }
	}

	public sealed class RunResult
	{
		public string? Action { get; set; }

		public double? Confidence { get; set; }

		public bool? DetailsAvailable { get; set; }

		public long? DurationMs { get; set; }

		public List<EngineSnapshot>? Engines { get; set; }

		public string? ErrorCode { get; set; }

		public string? FusedSeverity { get; set; }

		public string? Id { get; set; }

		public string? MatchedRuleId { get; set; }

		public string? PolicySeverity { get; set; }

		public List<string>? ReasonCodes { get; set; }

		public bool? ReviewRequired { get; set; }

		public string? Status { get; set; }
	}

	/// <summary>Returned by POST /chat/communities/{community_id}/images/complete, POST /users/me/images/complete.</summary>
	public sealed class Scanning
	{
		public string? Status { get; set; }
	}

	/// <summary>Part of AppMedia.</summary>
	public sealed class ScreenshotItem
	{
		public long? DisplayOrder { get; set; }

		public string? FullPath { get; set; }

		public string? Id { get; set; }
	}

	/// <summary>Returned by GET /search, GET /store/search, GET /username-taken.</summary>
	public sealed class SearchMatchResponse
	{
		public bool? Match { get; set; }

		public string? Mode { get; set; }

		public string? Query { get; set; }

		public long? QueryMS { get; set; }
	}

	/// <summary>Sent by POST /users/me/age-gate/challenge/send-email.</summary>
	public sealed class SendChallengeEmailRequest
	{
		public string? Email { get; set; }

		public string? Locale { get; set; }
	}

	/// <summary>Sent by POST /chat/messages.</summary>
	public sealed class SendMessageRequest
	{
		public string? ChannelId { get; set; }

		public string? ClientMessageId { get; set; }

		public string? Content { get; set; }

		public string? ParentMessageId { get; set; }
	}

	/// <summary>Sent by POST /environments/rewards/claims, POST /integrations/rewards/claims.</summary>
	public sealed class ServerClaimRewardRequest
	{
		public string? ClaimId { get; set; }

		public string? RewardRef { get; set; }

		public string? Status { get; set; }

		public string? UserId { get; set; }
	}

	/// <summary>Part of AgeGateStatus.</summary>
	public sealed class SessionInfo
	{
		public string? AgeCategory { get; set; }

		public string? AgeStatus { get; set; }

		public bool? HasApproverEmail { get; set; }

		public string? ManagedBy { get; set; }
	}

	/// <summary>Returned by GET /games/{game_id}/sessions.</summary>
	public sealed class SessionList
	{
		/// <summary>Cursor fetches the next page; null on the last one.</summary>
		public string? Cursor { get; set; }

		public List<ListedSession>? Items { get; set; }
	}

	/// <summary>Part of ListSessionsResponse.</summary>
	public sealed class SessionResponse
	{
		public string? Client { get; set; }

		public string? CreatedAt { get; set; }

		public bool? Current { get; set; }

		public string? Device { get; set; }

		public string? Id { get; set; }

		public string? Ip { get; set; }

		public string? Os { get; set; }

		public string? UserAgent { get; set; }
	}

	/// <summary>Sent by POST /users/me/presence/status.</summary>
	public sealed class SetStatusRequest
	{
		/// <summary>Emoji is a standard emoji's character or the id of an emoji the user owns. Empty for none.</summary>
		public string? Emoji { get; set; }

		public string? ExpiresAt { get; set; }

		public string? Text { get; set; }
	}

	/// <summary>Sent by POST /users/me/sign-in-methods/password.</summary>
	public sealed class SetUpPasswordRequest
	{
		/// <summary>Email is the account's own address, or a different one verified with validate-email and confirm first. It becomes the account's address.</summary>
		public string? Email { get; set; }

		public string? Password { get; set; }
	}

	/// <summary>Part of StoreFront.</summary>
	public sealed class Shelf
	{
		public List<StoreCard>? Apps { get; set; }

		/// <summary>Description explains to a player why these games are on the shelf.</summary>
		public string? Description { get; set; }

		/// <summary>Key names what the shelf is: new_releases (released apps, newest first), early_access, or tag (the apps carrying TagID). The same list, paged, is GET /apps with sort=new and the matching filter.</summary>
		public string? Key { get; set; }

		public string? TagId { get; set; }

		public string? Title { get; set; }
	}

	/// <summary>Part of SignInMethodsResponse.</summary>
	public sealed class SignInIdentity
	{
		public string? Email { get; set; }

		public string? Provider { get; set; }
	}

	/// <summary>Returned by GET /users/me/sign-in-methods.</summary>
	public sealed class SignInMethodsResponse
	{
		/// <summary>HasPassword is whether the account has a username and password sign-in.</summary>
		public bool? HasPassword { get; set; }

		/// <summary>Identities are the Google and Apple identities linked to the account, oldest first.</summary>
		public List<SignInIdentity>? Identities { get; set; }
	}

	/// <summary>Error body of POST /auth/challenge, POST /auth/login, POST /auth/refresh, and 1 more.</summary>
	public sealed class SignInRefusedErrorResponse
	{
		/// <summary>AppealTicket goes to POST /auth/ban-appeal. It comes with a sign-in's account_banned while the ban can still be appealed: before it is appealed, before a temporary ban ends, and before the account's deletion date. It lasts 30 minutes, and is missing when it couldn't be issued: signing in again issues another.</summary>
		public string? AppealTicket { get; set; }

		/// <summary>Appealed says whether the ban has been appealed: a ban is appealed once. It comes with a sign-in's account_banned, not with a refresh's.</summary>
		public bool? Appealed { get; set; }

		/// <summary>BannedUntil is when an account_banned refusal's ban ends. It is missing for a permanent ban, and when the ban's end isn't given.</summary>
		public string? BannedUntil { get; set; }

		public string? Code { get; set; }

		public string? Message { get; set; }

		/// <summary>Permanent is true for a permanent ban. With neither it nor bannedUntil, the refusal doesn't say when the ban ends: an SSO sign-in that matched the account's email only, without a verified email, isn't told.</summary>
		public bool? Permanent { get; set; }

		/// <summary>Permission names the feature an age refusal is about. On player_opt_in_required, the client sends it to POST /users/me/age-gate/enable-feature. Absent on other errors.</summary>
		public string? Permission { get; set; }

		/// <summary>Reason says which of the code's causes this response had. Only invalid_handoff_request sets it, and it is absent otherwise. Branch on code; use reason to name the fix, and accept a value you do not know.</summary>
		public string? Reason { get; set; }

		/// <summary>ReenableTicket goes to POST /auth/reenable and POST /auth/reenable/confirm. It lasts 30 minutes from the sign-in and takes five confirm attempts. It is missing when the account can no longer be re-enabled, and when it couldn't be issued: signing in again issues another.</summary>
		public string? ReenableTicket { get; set; }

		public string? RequestId { get; set; }

		/// <summary>SignInURL replaces the ticket when an SSO sign-in's email matched an account that signs in only with a password. Signing in with the password issues the ticket.</summary>
		public string? SignInUrl { get; set; }

		public long? Status { get; set; }
	}

	/// <summary>Part of SignupResponse.</summary>
	public sealed class SignupChallengeInfo
	{
		public bool? ChildLiteAccessEnabled { get; set; }

		public string? OneTimePassword { get; set; }

		public string? OtpExpiresAt { get; set; }

		public string? Type { get; set; }

		public string? Url { get; set; }
	}

	/// <summary>Sent by POST /auth/signup.</summary>
	public sealed class SignupRequest
	{
		/// <summary>ContinuationToken is set only for a federated signups provisional identity. Password is ignored when it is set and required when it is not.</summary>
		public string? ContinuationToken { get; set; }

		public string? DateOfBirth { get; set; }

		public string? EarlyAccessCode { get; set; }

		public string? Email { get; set; }

		/// <summary>EULAVersion and PrivacyPolicyVersion are the documents the signup form displayed. Optional, and never a reason to refuse the account: see recordSignupAcceptance.</summary>
		public string? EulaVersion { get; set; }

		/// <summary>Jurisdiction is required by the age-assurance gate: k-ID takes an explicit jurisdiction on every age-gate call, so unlike date of birth it cannot be resolved server-side from anything the server already has. Expected as an ISO 3166-1 alpha-2 country code, optionally suffixed with an ISO 3166-2 region (e.g. "US-CA").</summary>
		public string? Jurisdiction { get; set; }

		/// <summary>JurisdictionConfirmed answers a jurisdiction_mismatch: the player has confirmed the jurisdiction despite their IP's country.</summary>
		public bool? JurisdictionConfirmed { get; set; }

		public bool? MarketingOptIn { get; set; }

		public string? Password { get; set; }

		public string? PrivacyPolicyVersion { get; set; }

		public string? ReferralCode { get; set; }

		public string? Username { get; set; }
	}

	/// <summary>Returned by POST /auth/signup.</summary>
	public sealed class SignupResponse
	{
		/// <summary>AccessToken and RefreshToken are what POST /auth/login returns for the new account. They are null for a federated signup and when the sign-in fails. The account exists either way.</summary>
		public string? AccessToken { get; set; }

		/// <summary>PendingChallenge is set only when k-ID answered signup with a challenge instead of a session -- most often CHALLENGE_PARENTAL_CONSENT, a minor whose account needs a parent's consent before it unlocks. Type says which, since each needs a different screen: a parental-consent challenge is the parent's to complete, any other kind (e.g. CHALLENGE_AGE_GATE_AGE_ASSURANCE) the player's own. Surfacing it here lets the client drive the challenge immediately instead of waiting for GET /users/me/age-gate.</summary>
		public SignupChallengeInfo? PendingChallenge { get; set; }

		public string? RefreshToken { get; set; }

		public string? Username { get; set; }
	}

	/// <summary>Part of CurrentUserSessionResponse.</summary>
	public sealed class Standing
	{
		public DocumentState? Dev { get; set; }

		public DocumentState? Privacy { get; set; }

		public DocumentState? User { get; set; }
	}

	/// <summary>Returned by POST /users/me/sign-in-methods/sso/{provider}.</summary>
	public sealed class StartFederatedLinkResponse
	{
		public string? RedirectUrl { get; set; }
	}

	/// <summary>Returned by POST /users/me/presence/status. Part of PresenceMessage.</summary>
	public sealed class Status
	{
		/// <summary>Emoji is null when the status has none.</summary>
		public Emoji? Emoji { get; set; }

		public string? ExpiresAt { get; set; }

		public string? Text { get; set; }
	}

	/// <summary>Returned by GET /apps/{app_id}.</summary>
	public sealed class StoreApp
	{
		/// <summary>Archived apps keep their page, for players who have them, but are no longer listed or sold.</summary>
		public bool? Archived { get; set; }

		/// <summary>Art is the portrait store art, null until one has passed moderation.</summary>
		public string? Art { get; set; }

		/// <summary>Featured is whether the app is in the store's hero right now.</summary>
		public bool? Featured { get; set; }

		/// <summary>Following is whether the caller follows the app for its news.</summary>
		public bool? Following { get; set; }

		public string? Id { get; set; }

		public bool? IsEarlyAccess { get; set; }

		public List<ExternalLink>? Links { get; set; }

		public string? LongDescription { get; set; }

		public AppMedia? Media { get; set; }

		public string? Name { get; set; }

		/// <summary>PublishedAt is when the app first went live on Haiven.</summary>
		public string? PublishedAt { get; set; }

		public List<string>? Publishers { get; set; }

		public string? ReleaseDate { get; set; }

		/// <summary>ReleaseKind says what ReleaseDate means: tba and coming_soon have no date, year and month are estimates dated the first of their period, and day is the launch date. Only a day that has passed means the game is out.</summary>
		public string? ReleaseKind { get; set; }

		public string? ShortDescription { get; set; }

		public long? SteamId { get; set; }

		public StoreStudio? Studio { get; set; }

		public Dictionary<string, SystemRequirements>? SystemRequirements { get; set; }

		public List<Tag>? Tags { get; set; }

		/// <summary>Unlisted apps are not yet published. No list, shelf or search shows them, and only operator-allowlisted drafts have a public page.</summary>
		public bool? Unlisted { get; set; }

		/// <summary>Wishlisted is whether the app is on the caller's wishlist.</summary>
		public bool? Wishlisted { get; set; }
	}

	/// <summary>Part of AppMedia.</summary>
	public sealed class StoreArtItem
	{
		public string? FullPath { get; set; }

		public string? Id { get; set; }
	}

	/// <summary>Part of AppPage, Shelf.</summary>
	public sealed class StoreCard
	{
		/// <summary>Art is the portrait store art, null until one has passed moderation.</summary>
		public string? Art { get; set; }

		/// <summary>Featured is whether the app is in the store's hero right now.</summary>
		public bool? Featured { get; set; }

		public string? Id { get; set; }

		public bool? IsEarlyAccess { get; set; }

		public string? Name { get; set; }

		/// <summary>PublishedAt is when the app first went live on Haiven.</summary>
		public string? PublishedAt { get; set; }

		public string? ReleaseDate { get; set; }

		/// <summary>ReleaseKind says what ReleaseDate means: tba and coming_soon have no date, year and month are estimates dated the first of their period, and day is the launch date. Only a day that has passed means the game is out.</summary>
		public string? ReleaseKind { get; set; }

		public string? ShortDescription { get; set; }

		public List<Tag>? Tags { get; set; }
	}

	/// <summary>Returned by GET /store.</summary>
	public sealed class StoreFront
	{
		public List<FeaturedApp>? Featured { get; set; }

		/// <summary>RotatesAt is when the auto-filled featured apps next change. Null when nothing is featured.</summary>
		public string? RotatesAt { get; set; }

		/// <summary>Shelves come in display order. A shelf with nothing on it is left out.</summary>
		public List<Shelf>? Shelves { get; set; }
	}

	/// <summary>Part of StoreApp.</summary>
	public sealed class StoreStudio
	{
		public string? Id { get; set; }

		public string? Name { get; set; }

		public string? Slug { get; set; }
	}

	/// <summary>Part of StudioProfileResponse.</summary>
	public sealed class StudioMemberResponse
	{
		public string? AvatarFrame { get; set; }

		public string? DisplayName { get; set; }

		public string? ProfileImageUrl { get; set; }

		public string? Username { get; set; }
	}

	/// <summary>Part of DisablePreviewResponse.</summary>
	public sealed class StudioOutcome
	{
		public string? Id { get; set; }

		public string? Name { get; set; }

		/// <summary>NewOwner takes the studio over. Null means the studio is frozen, and deleted with the account.</summary>
		public StudioSuccessor? NewOwner { get; set; }

		public string? Slug { get; set; }
	}

	/// <summary>Returned by GET /public/studios/{slug}.</summary>
	public sealed class StudioProfileResponse
	{
		public string? About { get; set; }

		public Dictionary<string, PublicStudioApp>? Apps { get; set; }

		public string? BackgroundImageUrl { get; set; }

		public string? CreatedAt { get; set; }

		public string? Email { get; set; }

		public List<ListExternalLinks>? Links { get; set; }

		public List<StudioMemberResponse>? Members { get; set; }

		public string? Name { get; set; }

		public string? ProfileImageUrl { get; set; }
	}

	/// <summary>Part of StudioOutcome.</summary>
	public sealed class StudioSuccessor
	{
		public string? DisplayName { get; set; }

		public string? Id { get; set; }

		public string? Username { get; set; }
	}

	public sealed class SubmitRequest
	{
		public string? Id { get; set; }

		public string? Message { get; set; }
	}

	/// <summary>Returned by GET /subscriptions/me.</summary>
	public sealed class SubscriptionState
	{
		public string? AccessUntil { get; set; }

		public Purchase? OpenPurchase { get; set; }

		public long? PurchaseRevision { get; set; }

		public string? Status { get; set; }
	}

	/// <summary>Part of CommunitiesListResponse, CommunityGroupMembersPage, CommunityJoinRequest, and 4 more.</summary>
	public sealed class Summary
	{
		public string? AvatarFrame { get; set; }

		public string? DisplayName { get; set; }

		public string? Id { get; set; }

		public string? ProfileImageUrl { get; set; }

		public string? Username { get; set; }
	}

	/// <summary>Part of StoreApp.</summary>
	public sealed class SystemRequirements
	{
		public Requirements? Minimum { get; set; }

		public Requirements? Recommended { get; set; }
	}

	/// <summary>Returned by GET /apps/tags. Part of FeaturedApp, StoreApp, StoreCard.</summary>
	public sealed class Tag
	{
		public string? Id { get; set; }

		public string? Name { get; set; }
	}

	/// <summary>Part of ReportTelemetryErrorRequest.</summary>
	public sealed class TelemetryAnnotation
	{
		public string Context { get; set; } = null!;

		public string Provenance { get; set; } = null!;
	}

	/// <summary>Part of ReportTelemetryErrorRequest.</summary>
	public sealed class TelemetryError
	{
		public string? Code { get; set; }

		public string? Message { get; set; }

		public string? Operation { get; set; }

		public string? Type { get; set; }
	}

	/// <summary>Sent by PUT /chat/communities/{community_id}/owner.</summary>
	public sealed class TransferCommunityRequest
	{
		public string UserId { get; set; } = null!;
	}

	/// <summary>Sent by POST /users/me/age-gate/verification/trusted-adult.</summary>
	public sealed class TrustedAdultVerificationRequest
	{
		public VerificationOptions? Options { get; set; }

		public string? SubjectEmail { get; set; }
	}

	/// <summary>Returned by GET /announcements/unread.</summary>
	public sealed class UnreadCount
	{
		public long? Count { get; set; }
	}

	/// <summary>Sent by PATCH /chat/communities/{community_id}/channels/{channel_id}.</summary>
	public sealed class UpdateChannelRequest
	{
		public string? Category { get; set; }

		public string? Name { get; set; }

		public long? Position { get; set; }
	}

	/// <summary>Returned by PATCH /chat/communities/{community_id}/channels/{channel_id}.</summary>
	public sealed class UpdateChannelRow
	{
		public string? Category { get; set; }

		public string? ChannelType { get; set; }

		public string? CreatedByUserId { get; set; }

		public string? Id { get; set; }

		public string? Name { get; set; }

		public long? Position { get; set; }
	}

	/// <summary>Sent by PATCH /chat/communities/{community_id}.</summary>
	public sealed class UpdateCommunityRequest
	{
		/// <summary>AppID links a player's community to a published game, and null unlinks it. Leaving it out keeps the link. A studio's community, or any game's official community, is linked through the studio routes, never here.</summary>
		public string? AppId { get; set; }

		public string? JoinPolicy { get; set; }

		public string? Name { get; set; }

		/// <summary>Visibility and JoinPolicy can be changed by the owner alone. Private without a join policy makes the community invite only.</summary>
		public string? Visibility { get; set; }
	}

	/// <summary>Sent by PATCH /games/{game_id}/sessions/{session_id}.</summary>
	public sealed class UpdateRequest
	{
		public bool? Locked { get; set; }

		public Dictionary<string, string>? Metadata { get; set; }

		public string? Visibility { get; set; }
	}

	/// <summary>Sent by PATCH /permissions/{resource_id}/roles/{role_id}.</summary>
	public sealed class UpdateRoleRequest
	{
		public string? Color { get; set; }

		/// <summary>Icon replaces the role's icon; "" removes it, and null or absent leaves it as it is.</summary>
		public string? Icon { get; set; }

		public string? Name { get; set; }

		public List<string>? Permissions { get; set; }
	}

	/// <summary>Sent by PATCH /users/me/profile.</summary>
	public sealed class UpdateUserProfileRequest
	{
		public string? AvatarFrame { get; set; }

		public string? Bio { get; set; }

		public string? Headline { get; set; }

		public string? Visibility { get; set; }
	}

	/// <summary>Returned by PATCH /users/me/profile.</summary>
	public sealed class UpdateUserProfileResponse
	{
		public string? AvatarFrame { get; set; }

		public string? Bio { get; set; }

		public string? Headline { get; set; }

		public string? UpdatedAt { get; set; }

		public string? Visibility { get; set; }
	}

	/// <summary>Sent by PATCH /users/me.</summary>
	public sealed class UpdateUserRequest
	{
		public string? DisplayName { get; set; }
	}

	/// <summary>Returned by POST /users/me/block/{user_id}.</summary>
	public sealed class UserBlock
	{
		public string? BlockedId { get; set; }

		public string? BlockerId { get; set; }

		public string? CreatedAt { get; set; }
	}

	/// <summary>Sent by POST /users/me/feedback.</summary>
	public sealed class UserFeedbackRequest
	{
		public string? Body { get; set; }

		public List<string>? Categories { get; set; }

		public string? RelatedRequestId { get; set; }

		public List<FeedbackScreenshot>? Screenshots { get; set; }

		public string? Title { get; set; }
	}

	/// <summary>Returned by PATCH /users/me/friends/{relationship_id}/settings.</summary>
	public sealed class UserFriendSetting
	{
		public string? FriendId { get; set; }

		public bool? IsFavorite { get; set; }

		public long? SortOrder { get; set; }

		public string? UserId { get; set; }
	}

	/// <summary>Part of InviteResponse.</summary>
	public sealed class UserInfo
	{
		public string? AvatarFrame { get; set; }

		public string? DisplayName { get; set; }

		public string? Id { get; set; }

		public string? ProfileImageUrl { get; set; }

		public string? Username { get; set; }
	}

	/// <summary>Returned by GET /users/me/profile.</summary>
	public sealed class UserProfileResponse
	{
		public string? AvatarFrame { get; set; }

		public string? Bio { get; set; }

		public long? CheevosCount { get; set; }

		public string? CreatedAt { get; set; }

		public string? DisplayName { get; set; }

		public long? FriendsCount { get; set; }

		public long? GamesCount { get; set; }

		public string? Headline { get; set; }

		public List<string>? OwnedAvatarFrames { get; set; }

		public long? PlayStreak { get; set; }

		public string? ProfileBannerUrl { get; set; }

		public string? ProfileImageUrl { get; set; }

		public long? TotalTimePlayedMS { get; set; }

		public string? UpdatedAt { get; set; }

		public string? Visibility { get; set; }
	}

	/// <summary>Returned by POST /users/me/friends/requests/{user_id}, POST /users/me/friends/{relationship_id}/requests/accept.</summary>
	public sealed class UserRelationship
	{
		public string? AvatarFrame { get; set; }

		public string? CreatedAt { get; set; }

		public string? DisplayName { get; set; }

		public bool? Favorite { get; set; }

		public string? FriendId { get; set; }

		public string? Id { get; set; }

		public PresenceMessage? Presence { get; set; }

		public string? ProfileImageUrl { get; set; }

		public long? SortOrder { get; set; }

		public string? Username { get; set; }
	}

	/// <summary>Returned by GET /users/me/settings.</summary>
	public sealed class UserSettingsData
	{
		public AccountSettings? Account { get; set; }

		public AppearanceSettings? Appearance { get; set; }

		public NotificationsSettings? Notifications { get; set; }

		public PreferenceSettings? Preferences { get; set; }

		public PrivacySettings? Privacy { get; set; }
	}

	/// <summary>Sent by POST /auth/signup/validate-email.</summary>
	public sealed class ValidateEmailRequest
	{
		public string? Email { get; set; }
	}

	/// <summary>Returned by POST /auth/signup/validate-email.</summary>
	public sealed class ValidateEmailResponse
	{
		public string? Secret { get; set; }
	}

	/// <summary>Part of AccessAgeVerificationRequest, AgeAppealRequest, AgeKeyVerificationRequest, and 5 more.</summary>
	public sealed class VerificationCriteria
	{
		public long? Age { get; set; }

		public string? AgeCategory { get; set; }
	}

	/// <summary>Returned by POST /users/me/age-gate/verification/access-age-verification, POST /users/me/age-gate/verification/age-appeal, POST /users/me/age-gate/verification/age-key, and 7 more.</summary>
	public sealed class VerificationHandleResponse
	{
		public string? ShortUrl { get; set; }

		public string? Url { get; set; }
	}

	/// <summary>Part of AccessAgeVerificationRequest, AgeAppealRequest, AgeKeyVerificationRequest, and 7 more.</summary>
	public sealed class VerificationOptions
	{
		public FacialAgeEstimationOptions? FacialAgeEstimation { get; set; }

		public string? Locale { get; set; }

		public string? RedirectUrl { get; set; }

		public bool? SendEmail { get; set; }
	}

	/// <summary>Part of AccessAgeVerificationRequest, AgeAppealRequest, CustomAgeVerificationRequest.</summary>
	public sealed class VerificationSubject
	{
		public long? ClaimedAge { get; set; }

		public string? ClaimedDateOfBirth { get; set; }

		public string? Email { get; set; }
	}

	/// <summary>Part of AppMedia.</summary>
	public sealed class VideoItem
	{
		public long? DisplayOrder { get; set; }

		public string? FullPath { get; set; }

		public string? Id { get; set; }

		/// <summary>StreamURL is the HLS playlist, or null until packaging is done. The player falls back to FullPath.</summary>
		public string? StreamUrl { get; set; }

		public string? ThumbnailID { get; set; }

		public string? ThumbnailPath { get; set; }

		public string? VideoTitle { get; set; }
	}

	/// <summary>Returned by POST /hooks/{name}.</summary>
	public sealed class WebhookResponse
	{
		public string? Id { get; set; }

		public string? Status { get; set; }
	}

	/// <summary>Returned by POST /users/me/age-gate/widgets/age-gate, POST /users/me/age-gate/widgets/direct-notices, POST /users/me/age-gate/widgets/e2e.</summary>
	public sealed class WidgetURLResponse
	{
		public string? Url { get; set; }
	}

	public sealed class PostAuthHandoffExchangeBody
	{
		/// <summary>one-use handoff code</summary>
		public string Code { get; set; } = null!;

		/// <summary>PKCE verifier</summary>
		public string CodeVerifier { get; set; } = null!;

		/// <summary>Public Environment ID. Send this or integration_id.</summary>
		public string? EnvironmentId { get; set; }

		/// <summary>Deprecated name for environment_id.</summary>
		public string? IntegrationId { get; set; }

		/// <summary>exact callback used at creation</summary>
		public string RedirectUri { get; set; } = null!;
	}

	/// <summary>Read and Write for every REST type, with no reflection.</summary>
	internal static class RestJson
	{
		internal static AcceptRequest ReadAcceptRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AcceptRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("type", out member))
				value.Type = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AcceptRequest.type");
			if (node.TryGetProperty("version", out member))
				value.Version = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AcceptRequest.version");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AcceptRequest value)
		{
			writer.WriteStartObject();
			if (value.Type != null)
			{
				writer.WritePropertyName("type");
				writer.WriteString(value.Type);
			}
			if (value.Version != null)
			{
				writer.WritePropertyName("version");
				writer.WriteString(value.Version);
			}
			writer.WriteEndObject();
		}

		internal static AccessAgeVerificationRequest ReadAccessAgeVerificationRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AccessAgeVerificationRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("criteria", out member))
				value.Criteria = HaivenJsonRead.IsNull(member) ? null : ReadVerificationCriteria(member, "AccessAgeVerificationRequest.criteria");
			if (node.TryGetProperty("options", out member))
				value.Options = HaivenJsonRead.IsNull(member) ? null : ReadVerificationOptions(member, "AccessAgeVerificationRequest.options");
			if (node.TryGetProperty("subject", out member))
				value.Subject = HaivenJsonRead.IsNull(member) ? null : ReadVerificationSubject(member, "AccessAgeVerificationRequest.subject");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AccessAgeVerificationRequest value)
		{
			writer.WriteStartObject();
			if (value.Criteria != null)
			{
				writer.WritePropertyName("criteria");
				RestJson.Write(writer, value.Criteria);
			}
			if (value.Options != null)
			{
				writer.WritePropertyName("options");
				RestJson.Write(writer, value.Options);
			}
			if (value.Subject != null)
			{
				writer.WritePropertyName("subject");
				RestJson.Write(writer, value.Subject);
			}
			writer.WriteEndObject();
		}

		internal static AccountBan ReadAccountBan(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AccountBan();
			IHaivenJsonNode member;
			if (node.TryGetProperty("appealDeadline", out member))
				value.AppealDeadline = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AccountBan.appealDeadline");
			if (node.TryGetProperty("appealResolution", out member))
				value.AppealResolution = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AccountBan.appealResolution");
			if (node.TryGetProperty("appealable", out member))
				value.Appealable = HaivenJsonRead.NullableBoolean(member, "AccountBan.appealable");
			if (node.TryGetProperty("appealed", out member))
				value.Appealed = HaivenJsonRead.NullableBoolean(member, "AccountBan.appealed");
			if (node.TryGetProperty("bannedAt", out member))
				value.BannedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AccountBan.bannedAt");
			if (node.TryGetProperty("bannedUntil", out member))
				value.BannedUntil = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AccountBan.bannedUntil");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AccountBan.id");
			if (node.TryGetProperty("reason", out member))
				value.Reason = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AccountBan.reason");
			if (node.TryGetProperty("tosSection", out member))
				value.TosSection = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AccountBan.tosSection");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AccountBan value)
		{
			writer.WriteStartObject();
			if (value.AppealDeadline != null)
			{
				writer.WritePropertyName("appealDeadline");
				writer.WriteString(value.AppealDeadline);
			}
			if (value.AppealResolution != null)
			{
				writer.WritePropertyName("appealResolution");
				writer.WriteString(value.AppealResolution);
			}
			if (value.Appealable != null)
			{
				writer.WritePropertyName("appealable");
				writer.WriteBoolean(value.Appealable.Value);
			}
			if (value.Appealed != null)
			{
				writer.WritePropertyName("appealed");
				writer.WriteBoolean(value.Appealed.Value);
			}
			if (value.BannedAt != null)
			{
				writer.WritePropertyName("bannedAt");
				writer.WriteString(value.BannedAt);
			}
			if (value.BannedUntil != null)
			{
				writer.WritePropertyName("bannedUntil");
				writer.WriteString(value.BannedUntil);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Reason != null)
			{
				writer.WritePropertyName("reason");
				writer.WriteString(value.Reason);
			}
			if (value.TosSection != null)
			{
				writer.WritePropertyName("tosSection");
				writer.WriteString(value.TosSection);
			}
			writer.WriteEndObject();
		}

		internal static AccountBanAppealRequest ReadAccountBanAppealRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AccountBanAppealRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("banId", out member))
				value.BanId = HaivenJsonRead.String(member, "AccountBanAppealRequest.banId");
			else
				throw HaivenJsonRead.Missing("AccountBanAppealRequest.banId");
			if (node.TryGetProperty("message", out member))
				value.Message = HaivenJsonRead.String(member, "AccountBanAppealRequest.message");
			else
				throw HaivenJsonRead.Missing("AccountBanAppealRequest.message");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AccountBanAppealRequest value)
		{
			writer.WriteStartObject();
			if (value.BanId != null)
			{
				writer.WritePropertyName("banId");
				writer.WriteString(value.BanId);
			}
			if (value.Message != null)
			{
				writer.WritePropertyName("message");
				writer.WriteString(value.Message);
			}
			writer.WriteEndObject();
		}

		internal static AccountBanResponse ReadAccountBanResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AccountBanResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("ban", out member))
				value.Ban = HaivenJsonRead.IsNull(member) ? null : ReadAccountBan(member, "AccountBanResponse.ban");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AccountBanResponse value)
		{
			writer.WriteStartObject();
			if (value.Ban != null)
			{
				writer.WritePropertyName("ban");
				RestJson.Write(writer, value.Ban);
			}
			writer.WriteEndObject();
		}

		internal static AccountEntitlementsResponse ReadAccountEntitlementsResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AccountEntitlementsResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("asOf", out member))
				value.AsOf = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AccountEntitlementsResponse.asOf");
			if (node.TryGetProperty("entitlements", out member))
				value.Entitlements = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<EntitlementResponse>(member, "AccountEntitlementsResponse.entitlements", (node, path) => ReadEntitlementResponse(node, path));
			if (node.TryGetProperty("projectionVersion", out member))
				value.ProjectionVersion = HaivenJsonRead.NullableInt64(member, "AccountEntitlementsResponse.projectionVersion");
			if (node.TryGetProperty("revision", out member))
				value.Revision = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AccountEntitlementsResponse.revision");
			if (node.TryGetProperty("snapshot", out member))
				value.Snapshot = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AccountEntitlementsResponse.snapshot");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AccountEntitlementsResponse value)
		{
			writer.WriteStartObject();
			if (value.AsOf != null)
			{
				writer.WritePropertyName("asOf");
				writer.WriteString(value.AsOf);
			}
			if (value.Entitlements != null)
			{
				writer.WritePropertyName("entitlements");
				writer.WriteStartArray();
				foreach (var item0 in value.Entitlements)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.ProjectionVersion != null)
			{
				writer.WritePropertyName("projectionVersion");
				writer.WriteNumber(value.ProjectionVersion.Value);
			}
			if (value.Revision != null)
			{
				writer.WritePropertyName("revision");
				writer.WriteString(value.Revision);
			}
			if (value.Snapshot != null)
			{
				writer.WritePropertyName("snapshot");
				writer.WriteString(value.Snapshot);
			}
			writer.WriteEndObject();
		}

		internal static AccountSettings ReadAccountSettings(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AccountSettings();
			IHaivenJsonNode member;
			if (node.TryGetProperty("display_name", out member))
				value.DisplayName = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AccountSettings.display_name");
			if (node.TryGetProperty("real_name", out member))
				value.RealName = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AccountSettings.real_name");
			if (node.TryGetProperty("use_display_name", out member))
				value.UseDisplayName = HaivenJsonRead.NullableBoolean(member, "AccountSettings.use_display_name");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AccountSettings value)
		{
			writer.WriteStartObject();
			if (value.DisplayName != null)
			{
				writer.WritePropertyName("display_name");
				writer.WriteString(value.DisplayName);
			}
			if (value.RealName != null)
			{
				writer.WritePropertyName("real_name");
				writer.WriteString(value.RealName);
			}
			if (value.UseDisplayName != null)
			{
				writer.WritePropertyName("use_display_name");
				writer.WriteBoolean(value.UseDisplayName.Value);
			}
			writer.WriteEndObject();
		}

		internal static AgeAppealRequest ReadAgeAppealRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AgeAppealRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("criteria", out member))
				value.Criteria = HaivenJsonRead.IsNull(member) ? null : ReadVerificationCriteria(member, "AgeAppealRequest.criteria");
			if (node.TryGetProperty("locale", out member))
				value.Locale = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AgeAppealRequest.locale");
			if (node.TryGetProperty("options", out member))
				value.Options = HaivenJsonRead.IsNull(member) ? null : ReadVerificationOptions(member, "AgeAppealRequest.options");
			if (node.TryGetProperty("subject", out member))
				value.Subject = HaivenJsonRead.IsNull(member) ? null : ReadVerificationSubject(member, "AgeAppealRequest.subject");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AgeAppealRequest value)
		{
			writer.WriteStartObject();
			if (value.Criteria != null)
			{
				writer.WritePropertyName("criteria");
				RestJson.Write(writer, value.Criteria);
			}
			if (value.Locale != null)
			{
				writer.WritePropertyName("locale");
				writer.WriteString(value.Locale);
			}
			if (value.Options != null)
			{
				writer.WritePropertyName("options");
				RestJson.Write(writer, value.Options);
			}
			if (value.Subject != null)
			{
				writer.WritePropertyName("subject");
				RestJson.Write(writer, value.Subject);
			}
			writer.WriteEndObject();
		}

		internal static AgeCheckRequest ReadAgeCheckRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AgeCheckRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("dateOfBirth", out member))
				value.DateOfBirth = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AgeCheckRequest.dateOfBirth");
			if (node.TryGetProperty("jurisdiction", out member))
				value.Jurisdiction = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AgeCheckRequest.jurisdiction");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AgeCheckRequest value)
		{
			writer.WriteStartObject();
			if (value.DateOfBirth != null)
			{
				writer.WritePropertyName("dateOfBirth");
				writer.WriteString(value.DateOfBirth);
			}
			if (value.Jurisdiction != null)
			{
				writer.WritePropertyName("jurisdiction");
				writer.WriteString(value.Jurisdiction);
			}
			writer.WriteEndObject();
		}

		internal static AgeCheckResponse ReadAgeCheckResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AgeCheckResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("assuranceState", out member))
				value.AssuranceState = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AgeCheckResponse.assuranceState");
			if (node.TryGetProperty("band", out member))
				value.Band = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AgeCheckResponse.band");
			if (node.TryGetProperty("pendingChallenge", out member))
				value.PendingChallenge = HaivenJsonRead.IsNull(member) ? null : ReadAgeGateChallengeInfo(member, "AgeCheckResponse.pendingChallenge");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AgeCheckResponse value)
		{
			writer.WriteStartObject();
			if (value.AssuranceState != null)
			{
				writer.WritePropertyName("assuranceState");
				writer.WriteString(value.AssuranceState);
			}
			if (value.Band != null)
			{
				writer.WritePropertyName("band");
				writer.WriteString(value.Band);
			}
			if (value.PendingChallenge != null)
			{
				writer.WritePropertyName("pendingChallenge");
				RestJson.Write(writer, value.PendingChallenge);
			}
			writer.WriteEndObject();
		}

		internal static AgeGateChallengeInfo ReadAgeGateChallengeInfo(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AgeGateChallengeInfo();
			IHaivenJsonNode member;
			if (node.TryGetProperty("childLiteAccessEnabled", out member))
				value.ChildLiteAccessEnabled = HaivenJsonRead.NullableBoolean(member, "AgeGateChallengeInfo.childLiteAccessEnabled");
			if (node.TryGetProperty("oneTimePassword", out member))
				value.OneTimePassword = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AgeGateChallengeInfo.oneTimePassword");
			if (node.TryGetProperty("otpExpiresAt", out member))
				value.OtpExpiresAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AgeGateChallengeInfo.otpExpiresAt");
			if (node.TryGetProperty("type", out member))
				value.Type = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AgeGateChallengeInfo.type");
			if (node.TryGetProperty("url", out member))
				value.Url = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AgeGateChallengeInfo.url");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AgeGateChallengeInfo value)
		{
			writer.WriteStartObject();
			if (value.ChildLiteAccessEnabled != null)
			{
				writer.WritePropertyName("childLiteAccessEnabled");
				writer.WriteBoolean(value.ChildLiteAccessEnabled.Value);
			}
			if (value.OneTimePassword != null)
			{
				writer.WritePropertyName("oneTimePassword");
				writer.WriteString(value.OneTimePassword);
			}
			if (value.OtpExpiresAt != null)
			{
				writer.WritePropertyName("otpExpiresAt");
				writer.WriteString(value.OtpExpiresAt);
			}
			if (value.Type != null)
			{
				writer.WritePropertyName("type");
				writer.WriteString(value.Type);
			}
			if (value.Url != null)
			{
				writer.WritePropertyName("url");
				writer.WriteString(value.Url);
			}
			writer.WriteEndObject();
		}

		internal static AgeGateRequirementsResponse ReadAgeGateRequirementsResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AgeGateRequirementsResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("ageAssuranceRequired", out member))
				value.AgeAssuranceRequired = HaivenJsonRead.NullableBoolean(member, "AgeGateRequirementsResponse.ageAssuranceRequired");
			if (node.TryGetProperty("approvedAgeCollectionMethods", out member))
				value.ApprovedAgeCollectionMethods = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<string>(member, "AgeGateRequirementsResponse.approvedAgeCollectionMethods", (node, path) => HaivenJsonRead.String(node, path));
			if (node.TryGetProperty("civilAge", out member))
				value.CivilAge = HaivenJsonRead.NullableInt64(member, "AgeGateRequirementsResponse.civilAge");
			if (node.TryGetProperty("digitalConsentAge", out member))
				value.DigitalConsentAge = HaivenJsonRead.NullableInt64(member, "AgeGateRequirementsResponse.digitalConsentAge");
			if (node.TryGetProperty("minimumAge", out member))
				value.MinimumAge = HaivenJsonRead.NullableInt64(member, "AgeGateRequirementsResponse.minimumAge");
			if (node.TryGetProperty("shouldDisplay", out member))
				value.ShouldDisplay = HaivenJsonRead.NullableBoolean(member, "AgeGateRequirementsResponse.shouldDisplay");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AgeGateRequirementsResponse value)
		{
			writer.WriteStartObject();
			if (value.AgeAssuranceRequired != null)
			{
				writer.WritePropertyName("ageAssuranceRequired");
				writer.WriteBoolean(value.AgeAssuranceRequired.Value);
			}
			if (value.ApprovedAgeCollectionMethods != null)
			{
				writer.WritePropertyName("approvedAgeCollectionMethods");
				writer.WriteStartArray();
				foreach (var item0 in value.ApprovedAgeCollectionMethods)
				{
					writer.WriteString(item0);
				}
				writer.WriteEndArray();
			}
			if (value.CivilAge != null)
			{
				writer.WritePropertyName("civilAge");
				writer.WriteNumber(value.CivilAge.Value);
			}
			if (value.DigitalConsentAge != null)
			{
				writer.WritePropertyName("digitalConsentAge");
				writer.WriteNumber(value.DigitalConsentAge.Value);
			}
			if (value.MinimumAge != null)
			{
				writer.WritePropertyName("minimumAge");
				writer.WriteNumber(value.MinimumAge.Value);
			}
			if (value.ShouldDisplay != null)
			{
				writer.WritePropertyName("shouldDisplay");
				writer.WriteBoolean(value.ShouldDisplay.Value);
			}
			writer.WriteEndObject();
		}

		internal static AgeGateStatus ReadAgeGateStatus(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AgeGateStatus();
			IHaivenJsonNode member;
			if (node.TryGetProperty("assuranceState", out member))
				value.AssuranceState = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AgeGateStatus.assuranceState");
			if (node.TryGetProperty("band", out member))
				value.Band = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AgeGateStatus.band");
			if (node.TryGetProperty("consentRetryAt", out member))
				value.ConsentRetryAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AgeGateStatus.consentRetryAt");
			if (node.TryGetProperty("countryCode", out member))
				value.CountryCode = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AgeGateStatus.countryCode");
			if (node.TryGetProperty("dateOfBirth", out member))
				value.DateOfBirth = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AgeGateStatus.dateOfBirth");
			if (node.TryGetProperty("lockedFeatures", out member))
				value.LockedFeatures = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<LockedFeature>(member, "AgeGateStatus.lockedFeatures", (node, path) => ReadLockedFeature(node, path));
			if (node.TryGetProperty("pendingChallenge", out member))
				value.PendingChallenge = HaivenJsonRead.IsNull(member) ? null : ReadAgeGateChallengeInfo(member, "AgeGateStatus.pendingChallenge");
			if (node.TryGetProperty("pendingUpgrade", out member))
				value.PendingUpgrade = HaivenJsonRead.IsNull(member) ? null : ReadAgeGateChallengeInfo(member, "AgeGateStatus.pendingUpgrade");
			if (node.TryGetProperty("session", out member))
				value.Session = HaivenJsonRead.IsNull(member) ? null : ReadSessionInfo(member, "AgeGateStatus.session");
			if (node.TryGetProperty("verifiedAt", out member))
				value.VerifiedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AgeGateStatus.verifiedAt");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AgeGateStatus value)
		{
			writer.WriteStartObject();
			if (value.AssuranceState != null)
			{
				writer.WritePropertyName("assuranceState");
				writer.WriteString(value.AssuranceState);
			}
			if (value.Band != null)
			{
				writer.WritePropertyName("band");
				writer.WriteString(value.Band);
			}
			if (value.ConsentRetryAt != null)
			{
				writer.WritePropertyName("consentRetryAt");
				writer.WriteString(value.ConsentRetryAt);
			}
			if (value.CountryCode != null)
			{
				writer.WritePropertyName("countryCode");
				writer.WriteString(value.CountryCode);
			}
			if (value.DateOfBirth != null)
			{
				writer.WritePropertyName("dateOfBirth");
				writer.WriteString(value.DateOfBirth);
			}
			if (value.LockedFeatures != null)
			{
				writer.WritePropertyName("lockedFeatures");
				writer.WriteStartArray();
				foreach (var item0 in value.LockedFeatures)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.PendingChallenge != null)
			{
				writer.WritePropertyName("pendingChallenge");
				RestJson.Write(writer, value.PendingChallenge);
			}
			if (value.PendingUpgrade != null)
			{
				writer.WritePropertyName("pendingUpgrade");
				RestJson.Write(writer, value.PendingUpgrade);
			}
			if (value.Session != null)
			{
				writer.WritePropertyName("session");
				RestJson.Write(writer, value.Session);
			}
			if (value.VerifiedAt != null)
			{
				writer.WritePropertyName("verifiedAt");
				writer.WriteString(value.VerifiedAt);
			}
			writer.WriteEndObject();
		}

		internal static AgeGateUpgradeResponse ReadAgeGateUpgradeResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AgeGateUpgradeResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("challenge", out member))
				value.Challenge = HaivenJsonRead.IsNull(member) ? null : ReadAgeGateChallengeInfo(member, "AgeGateUpgradeResponse.challenge");
			if (node.TryGetProperty("status", out member))
				value.Status = HaivenJsonRead.String(member, "AgeGateUpgradeResponse.status");
			else
				throw HaivenJsonRead.Missing("AgeGateUpgradeResponse.status");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AgeGateUpgradeResponse value)
		{
			writer.WriteStartObject();
			if (value.Challenge != null)
			{
				writer.WritePropertyName("challenge");
				RestJson.Write(writer, value.Challenge);
			}
			if (value.Status != null)
			{
				writer.WritePropertyName("status");
				writer.WriteString(value.Status);
			}
			writer.WriteEndObject();
		}

		internal static AgeKeyVerificationRequest ReadAgeKeyVerificationRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AgeKeyVerificationRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("criteria", out member))
				value.Criteria = HaivenJsonRead.IsNull(member) ? null : ReadVerificationCriteria(member, "AgeKeyVerificationRequest.criteria");
			if (node.TryGetProperty("options", out member))
				value.Options = HaivenJsonRead.IsNull(member) ? null : ReadVerificationOptions(member, "AgeKeyVerificationRequest.options");
			if (node.TryGetProperty("subjectEmail", out member))
				value.SubjectEmail = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AgeKeyVerificationRequest.subjectEmail");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AgeKeyVerificationRequest value)
		{
			writer.WriteStartObject();
			if (value.Criteria != null)
			{
				writer.WritePropertyName("criteria");
				RestJson.Write(writer, value.Criteria);
			}
			if (value.Options != null)
			{
				writer.WritePropertyName("options");
				RestJson.Write(writer, value.Options);
			}
			if (value.SubjectEmail != null)
			{
				writer.WritePropertyName("subjectEmail");
				writer.WriteString(value.SubjectEmail);
			}
			writer.WriteEndObject();
		}

		internal static AnalyticsContext ReadAnalyticsContext(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AnalyticsContext();
			IHaivenJsonNode member;
			if (node.TryGetProperty("environment", out member))
				value.Environment = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AnalyticsContext.environment");
			if (node.TryGetProperty("integrationId", out member))
				value.IntegrationId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AnalyticsContext.integrationId");
			if (node.TryGetProperty("platform", out member))
				value.Platform = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AnalyticsContext.platform");
			if (node.TryGetProperty("sdk", out member))
				value.Sdk = HaivenJsonRead.IsNull(member) ? null : ReadAnalyticsSDK(member, "AnalyticsContext.sdk");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AnalyticsContext value)
		{
			writer.WriteStartObject();
			if (value.Environment != null)
			{
				writer.WritePropertyName("environment");
				writer.WriteString(value.Environment);
			}
			if (value.IntegrationId != null)
			{
				writer.WritePropertyName("integrationId");
				writer.WriteString(value.IntegrationId);
			}
			if (value.Platform != null)
			{
				writer.WritePropertyName("platform");
				writer.WriteString(value.Platform);
			}
			if (value.Sdk != null)
			{
				writer.WritePropertyName("sdk");
				RestJson.Write(writer, value.Sdk);
			}
			writer.WriteEndObject();
		}

		internal static AnalyticsEvent ReadAnalyticsEvent(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AnalyticsEvent();
			IHaivenJsonNode member;
			if (node.TryGetProperty("analyticsSessionId", out member))
				value.AnalyticsSessionId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AnalyticsEvent.analyticsSessionId");
			if (node.TryGetProperty("eventId", out member))
				value.EventId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AnalyticsEvent.eventId");
			if (node.TryGetProperty("occurredAt", out member))
				value.OccurredAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AnalyticsEvent.occurredAt");
			if (node.TryGetProperty("properties", out member))
				value.Properties = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.Map<IHaivenJsonNode>(member, "AnalyticsEvent.properties", (node, path) => node);
			if (node.TryGetProperty("type", out member))
				value.Type = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AnalyticsEvent.type");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AnalyticsEvent value)
		{
			writer.WriteStartObject();
			if (value.AnalyticsSessionId != null)
			{
				writer.WritePropertyName("analyticsSessionId");
				writer.WriteString(value.AnalyticsSessionId);
			}
			if (value.EventId != null)
			{
				writer.WritePropertyName("eventId");
				writer.WriteString(value.EventId);
			}
			if (value.OccurredAt != null)
			{
				writer.WritePropertyName("occurredAt");
				writer.WriteString(value.OccurredAt);
			}
			if (value.Properties != null)
			{
				writer.WritePropertyName("properties");
				writer.WriteStartObject();
				foreach (var entry0 in value.Properties)
				{
					writer.WritePropertyName(entry0.Key);
					writer.WriteNode(entry0.Value);
				}
				writer.WriteEndObject();
			}
			if (value.Type != null)
			{
				writer.WritePropertyName("type");
				writer.WriteString(value.Type);
			}
			writer.WriteEndObject();
		}

		internal static AnalyticsRejection ReadAnalyticsRejection(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AnalyticsRejection();
			IHaivenJsonNode member;
			if (node.TryGetProperty("index", out member))
				value.Index = HaivenJsonRead.NullableInt64(member, "AnalyticsRejection.index");
			if (node.TryGetProperty("reason", out member))
				value.Reason = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AnalyticsRejection.reason");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AnalyticsRejection value)
		{
			writer.WriteStartObject();
			if (value.Index != null)
			{
				writer.WritePropertyName("index");
				writer.WriteNumber(value.Index.Value);
			}
			if (value.Reason != null)
			{
				writer.WritePropertyName("reason");
				writer.WriteString(value.Reason);
			}
			writer.WriteEndObject();
		}

		internal static AnalyticsSDK ReadAnalyticsSDK(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AnalyticsSDK();
			IHaivenJsonNode member;
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AnalyticsSDK.name");
			if (node.TryGetProperty("version", out member))
				value.Version = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AnalyticsSDK.version");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AnalyticsSDK value)
		{
			writer.WriteStartObject();
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.Version != null)
			{
				writer.WritePropertyName("version");
				writer.WriteString(value.Version);
			}
			writer.WriteEndObject();
		}

		internal static Announcement ReadAnnouncement(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new Announcement();
			IHaivenJsonNode member;
			if (node.TryGetProperty("body", out member))
				value.Body = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Announcement.body");
			if (node.TryGetProperty("category", out member))
				value.Category = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Announcement.category");
			if (node.TryGetProperty("coverImageUrl", out member))
				value.CoverImageUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Announcement.coverImageUrl");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Announcement.id");
			if (node.TryGetProperty("publishedAt", out member))
				value.PublishedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Announcement.publishedAt");
			if (node.TryGetProperty("read", out member))
				value.Read = HaivenJsonRead.NullableBoolean(member, "Announcement.read");
			if (node.TryGetProperty("title", out member))
				value.Title = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Announcement.title");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, Announcement value)
		{
			writer.WriteStartObject();
			if (value.Body != null)
			{
				writer.WritePropertyName("body");
				writer.WriteString(value.Body);
			}
			if (value.Category != null)
			{
				writer.WritePropertyName("category");
				writer.WriteString(value.Category);
			}
			if (value.CoverImageUrl != null)
			{
				writer.WritePropertyName("coverImageUrl");
				writer.WriteString(value.CoverImageUrl);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.PublishedAt != null)
			{
				writer.WritePropertyName("publishedAt");
				writer.WriteString(value.PublishedAt);
			}
			if (value.Read != null)
			{
				writer.WritePropertyName("read");
				writer.WriteBoolean(value.Read.Value);
			}
			if (value.Title != null)
			{
				writer.WritePropertyName("title");
				writer.WriteString(value.Title);
			}
			writer.WriteEndObject();
		}

		internal static AnnouncementPage ReadAnnouncementPage(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AnnouncementPage();
			IHaivenJsonNode member;
			if (node.TryGetProperty("items", out member))
				value.Items = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<Announcement>(member, "AnnouncementPage.items", (node, path) => ReadAnnouncement(node, path));
			if (node.TryGetProperty("total", out member))
				value.Total = HaivenJsonRead.NullableInt64(member, "AnnouncementPage.total");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AnnouncementPage value)
		{
			writer.WriteStartObject();
			if (value.Items != null)
			{
				writer.WritePropertyName("items");
				writer.WriteStartArray();
				foreach (var item0 in value.Items)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.Total != null)
			{
				writer.WritePropertyName("total");
				writer.WriteNumber(value.Total.Value);
			}
			writer.WriteEndObject();
		}

		internal static AppCommunitiesResponse ReadAppCommunitiesResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AppCommunitiesResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("communities", out member))
				value.Communities = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<AppCommunityCard>(member, "AppCommunitiesResponse.communities", (node, path) => ReadAppCommunityCard(node, path));
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AppCommunitiesResponse value)
		{
			writer.WriteStartObject();
			if (value.Communities != null)
			{
				writer.WritePropertyName("communities");
				writer.WriteStartArray();
				foreach (var item0 in value.Communities)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static AppCommunityCard ReadAppCommunityCard(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AppCommunityCard();
			IHaivenJsonNode member;
			if (node.TryGetProperty("coverUrl", out member))
				value.CoverUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AppCommunityCard.coverUrl");
			if (node.TryGetProperty("iconUrl", out member))
				value.IconUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AppCommunityCard.iconUrl");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AppCommunityCard.id");
			if (node.TryGetProperty("isOfficial", out member))
				value.IsOfficial = HaivenJsonRead.NullableBoolean(member, "AppCommunityCard.isOfficial");
			if (node.TryGetProperty("memberCount", out member))
				value.MemberCount = HaivenJsonRead.NullableInt64(member, "AppCommunityCard.memberCount");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AppCommunityCard.name");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AppCommunityCard value)
		{
			writer.WriteStartObject();
			if (value.CoverUrl != null)
			{
				writer.WritePropertyName("coverUrl");
				writer.WriteString(value.CoverUrl);
			}
			if (value.IconUrl != null)
			{
				writer.WritePropertyName("iconUrl");
				writer.WriteString(value.IconUrl);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.IsOfficial != null)
			{
				writer.WritePropertyName("isOfficial");
				writer.WriteBoolean(value.IsOfficial.Value);
			}
			if (value.MemberCount != null)
			{
				writer.WritePropertyName("memberCount");
				writer.WriteNumber(value.MemberCount.Value);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			writer.WriteEndObject();
		}

		internal static AppMedia ReadAppMedia(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AppMedia();
			IHaivenJsonNode member;
			if (node.TryGetProperty("heroImage", out member))
				value.HeroImage = HaivenJsonRead.IsNull(member) ? null : ReadStoreArtItem(member, "AppMedia.heroImage");
			if (node.TryGetProperty("landscape", out member))
				value.Landscape = HaivenJsonRead.IsNull(member) ? null : ReadStoreArtItem(member, "AppMedia.landscape");
			if (node.TryGetProperty("portrait", out member))
				value.Portrait = HaivenJsonRead.IsNull(member) ? null : ReadStoreArtItem(member, "AppMedia.portrait");
			if (node.TryGetProperty("screenshots", out member))
				value.Screenshots = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<ScreenshotItem>(member, "AppMedia.screenshots", (node, path) => ReadScreenshotItem(node, path));
			if (node.TryGetProperty("square", out member))
				value.Square = HaivenJsonRead.IsNull(member) ? null : ReadStoreArtItem(member, "AppMedia.square");
			if (node.TryGetProperty("videos", out member))
				value.Videos = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<VideoItem>(member, "AppMedia.videos", (node, path) => ReadVideoItem(node, path));
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AppMedia value)
		{
			writer.WriteStartObject();
			if (value.HeroImage != null)
			{
				writer.WritePropertyName("heroImage");
				RestJson.Write(writer, value.HeroImage);
			}
			if (value.Landscape != null)
			{
				writer.WritePropertyName("landscape");
				RestJson.Write(writer, value.Landscape);
			}
			if (value.Portrait != null)
			{
				writer.WritePropertyName("portrait");
				RestJson.Write(writer, value.Portrait);
			}
			if (value.Screenshots != null)
			{
				writer.WritePropertyName("screenshots");
				writer.WriteStartArray();
				foreach (var item0 in value.Screenshots)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.Square != null)
			{
				writer.WritePropertyName("square");
				RestJson.Write(writer, value.Square);
			}
			if (value.Videos != null)
			{
				writer.WritePropertyName("videos");
				writer.WriteStartArray();
				foreach (var item0 in value.Videos)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static AppPage ReadAppPage(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AppPage();
			IHaivenJsonNode member;
			if (node.TryGetProperty("items", out member))
				value.Items = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<StoreCard>(member, "AppPage.items", (node, path) => ReadStoreCard(node, path));
			if (node.TryGetProperty("total", out member))
				value.Total = HaivenJsonRead.NullableInt64(member, "AppPage.total");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AppPage value)
		{
			writer.WriteStartObject();
			if (value.Items != null)
			{
				writer.WritePropertyName("items");
				writer.WriteStartArray();
				foreach (var item0 in value.Items)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.Total != null)
			{
				writer.WritePropertyName("total");
				writer.WriteNumber(value.Total.Value);
			}
			writer.WriteEndObject();
		}

		internal static AppReportRequest ReadAppReportRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AppReportRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("details", out member))
				value.Details = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AppReportRequest.details");
			if (node.TryGetProperty("reason", out member))
				value.Reason = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AppReportRequest.reason");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AppReportRequest value)
		{
			writer.WriteStartObject();
			if (value.Details != null)
			{
				writer.WritePropertyName("details");
				writer.WriteString(value.Details);
			}
			if (value.Reason != null)
			{
				writer.WritePropertyName("reason");
				writer.WriteString(value.Reason);
			}
			writer.WriteEndObject();
		}

		internal static AppearanceSettings ReadAppearanceSettings(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AppearanceSettings();
			IHaivenJsonNode member;
			if (node.TryGetProperty("language", out member))
				value.Language = HaivenJsonRead.String(member, "AppearanceSettings.language");
			else
				throw HaivenJsonRead.Missing("AppearanceSettings.language");
			if (node.TryGetProperty("text_size", out member))
				value.TextSize = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AppearanceSettings.text_size");
			if (node.TryGetProperty("theme", out member))
				value.Theme = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AppearanceSettings.theme");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AppearanceSettings value)
		{
			writer.WriteStartObject();
			if (value.Language != null)
			{
				writer.WritePropertyName("language");
				writer.WriteString(value.Language);
			}
			if (value.TextSize != null)
			{
				writer.WritePropertyName("text_size");
				writer.WriteString(value.TextSize);
			}
			if (value.Theme != null)
			{
				writer.WritePropertyName("theme");
				writer.WriteString(value.Theme);
			}
			writer.WriteEndObject();
		}

		internal static AudienceSetting ReadAudienceSetting(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AudienceSetting();
			IHaivenJsonNode member;
			if (node.TryGetProperty("groupIds", out member))
				value.GroupIds = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<string>(member, "AudienceSetting.groupIds", (node, path) => HaivenJsonRead.String(node, path));
			if (node.TryGetProperty("mode", out member))
				value.Mode = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AudienceSetting.mode");
			if (node.TryGetProperty("roleIds", out member))
				value.RoleIds = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<string>(member, "AudienceSetting.roleIds", (node, path) => HaivenJsonRead.String(node, path));
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AudienceSetting value)
		{
			writer.WriteStartObject();
			if (value.GroupIds != null)
			{
				writer.WritePropertyName("groupIds");
				writer.WriteStartArray();
				foreach (var item0 in value.GroupIds)
				{
					writer.WriteString(item0);
				}
				writer.WriteEndArray();
			}
			if (value.Mode != null)
			{
				writer.WritePropertyName("mode");
				writer.WriteString(value.Mode);
			}
			if (value.RoleIds != null)
			{
				writer.WritePropertyName("roleIds");
				writer.WriteStartArray();
				foreach (var item0 in value.RoleIds)
				{
					writer.WriteString(item0);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static Availability ReadAvailability(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new Availability();
			IHaivenJsonNode member;
			if (node.TryGetProperty("expiresAt", out member))
				value.ExpiresAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Availability.expiresAt");
			if (node.TryGetProperty("state", out member))
				value.State = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Availability.state");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, Availability value)
		{
			writer.WriteStartObject();
			if (value.ExpiresAt != null)
			{
				writer.WritePropertyName("expiresAt");
				writer.WriteString(value.ExpiresAt);
			}
			if (value.State != null)
			{
				writer.WritePropertyName("state");
				writer.WriteString(value.State);
			}
			writer.WriteEndObject();
		}

		internal static AvatarFrame ReadAvatarFrame(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AvatarFrame();
			IHaivenJsonNode member;
			if (node.TryGetProperty("ref", out member))
				value.Ref = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AvatarFrame.ref");
			if (node.TryGetProperty("url", out member))
				value.Url = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "AvatarFrame.url");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AvatarFrame value)
		{
			writer.WriteStartObject();
			if (value.Ref != null)
			{
				writer.WritePropertyName("ref");
				writer.WriteString(value.Ref);
			}
			if (value.Url != null)
			{
				writer.WritePropertyName("url");
				writer.WriteString(value.Url);
			}
			writer.WriteEndObject();
		}

		internal static AvatarFramesResponse ReadAvatarFramesResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AvatarFramesResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("frames", out member))
				value.Frames = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<AvatarFrame>(member, "AvatarFramesResponse.frames", (node, path) => ReadAvatarFrame(node, path));
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AvatarFramesResponse value)
		{
			writer.WriteStartObject();
			if (value.Frames != null)
			{
				writer.WritePropertyName("frames");
				writer.WriteStartArray();
				foreach (var item0 in value.Frames)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static BanAppealRequest ReadBanAppealRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new BanAppealRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("message", out member))
				value.Message = HaivenJsonRead.String(member, "BanAppealRequest.message");
			else
				throw HaivenJsonRead.Missing("BanAppealRequest.message");
			if (node.TryGetProperty("ticket", out member))
				value.Ticket = HaivenJsonRead.String(member, "BanAppealRequest.ticket");
			else
				throw HaivenJsonRead.Missing("BanAppealRequest.ticket");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, BanAppealRequest value)
		{
			writer.WriteStartObject();
			if (value.Message != null)
			{
				writer.WritePropertyName("message");
				writer.WriteString(value.Message);
			}
			if (value.Ticket != null)
			{
				writer.WritePropertyName("ticket");
				writer.WriteString(value.Ticket);
			}
			writer.WriteEndObject();
		}

		internal static BlockedUser ReadBlockedUser(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new BlockedUser();
			IHaivenJsonNode member;
			if (node.TryGetProperty("avatarFrame", out member))
				value.AvatarFrame = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "BlockedUser.avatarFrame");
			if (node.TryGetProperty("blockedId", out member))
				value.BlockedId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "BlockedUser.blockedId");
			if (node.TryGetProperty("blockerId", out member))
				value.BlockerId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "BlockedUser.blockerId");
			if (node.TryGetProperty("createdAt", out member))
				value.CreatedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "BlockedUser.createdAt");
			if (node.TryGetProperty("displayName", out member))
				value.DisplayName = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "BlockedUser.displayName");
			if (node.TryGetProperty("profileImageUrl", out member))
				value.ProfileImageUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "BlockedUser.profileImageUrl");
			if (node.TryGetProperty("username", out member))
				value.Username = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "BlockedUser.username");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, BlockedUser value)
		{
			writer.WriteStartObject();
			if (value.AvatarFrame != null)
			{
				writer.WritePropertyName("avatarFrame");
				writer.WriteString(value.AvatarFrame);
			}
			if (value.BlockedId != null)
			{
				writer.WritePropertyName("blockedId");
				writer.WriteString(value.BlockedId);
			}
			if (value.BlockerId != null)
			{
				writer.WritePropertyName("blockerId");
				writer.WriteString(value.BlockerId);
			}
			if (value.CreatedAt != null)
			{
				writer.WritePropertyName("createdAt");
				writer.WriteString(value.CreatedAt);
			}
			if (value.DisplayName != null)
			{
				writer.WritePropertyName("displayName");
				writer.WriteString(value.DisplayName);
			}
			if (value.ProfileImageUrl != null)
			{
				writer.WritePropertyName("profileImageUrl");
				writer.WriteString(value.ProfileImageUrl);
			}
			if (value.Username != null)
			{
				writer.WritePropertyName("username");
				writer.WriteString(value.Username);
			}
			writer.WriteEndObject();
		}

		internal static CatalogOffer ReadCatalogOffer(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CatalogOffer();
			IHaivenJsonNode member;
			if (node.TryGetProperty("displayName", out member))
				value.DisplayName = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CatalogOffer.displayName");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CatalogOffer.id");
			if (node.TryGetProperty("imageUrl", out member))
				value.ImageUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CatalogOffer.imageUrl");
			if (node.TryGetProperty("itemKind", out member))
				value.ItemKind = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CatalogOffer.itemKind");
			if (node.TryGetProperty("offerCode", out member))
				value.OfferCode = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CatalogOffer.offerCode");
			if (node.TryGetProperty("version", out member))
				value.Version = HaivenJsonRead.NullableInt64(member, "CatalogOffer.version");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CatalogOffer value)
		{
			writer.WriteStartObject();
			if (value.DisplayName != null)
			{
				writer.WritePropertyName("displayName");
				writer.WriteString(value.DisplayName);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.ImageUrl != null)
			{
				writer.WritePropertyName("imageUrl");
				writer.WriteString(value.ImageUrl);
			}
			if (value.ItemKind != null)
			{
				writer.WritePropertyName("itemKind");
				writer.WriteString(value.ItemKind);
			}
			if (value.OfferCode != null)
			{
				writer.WritePropertyName("offerCode");
				writer.WriteString(value.OfferCode);
			}
			if (value.Version != null)
			{
				writer.WritePropertyName("version");
				writer.WriteNumber(value.Version.Value);
			}
			writer.WriteEndObject();
		}

		internal static CatalogPage ReadCatalogPage(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CatalogPage();
			IHaivenJsonNode member;
			if (node.TryGetProperty("nextCursor", out member))
				value.NextCursor = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CatalogPage.nextCursor");
			if (node.TryGetProperty("offers", out member))
				value.Offers = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<CatalogOffer>(member, "CatalogPage.offers", (node, path) => ReadCatalogOffer(node, path));
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CatalogPage value)
		{
			writer.WriteStartObject();
			if (value.NextCursor != null)
			{
				writer.WritePropertyName("nextCursor");
				writer.WriteString(value.NextCursor);
			}
			if (value.Offers != null)
			{
				writer.WritePropertyName("offers");
				writer.WriteStartArray();
				foreach (var item0 in value.Offers)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static ChallengeInfo ReadChallengeInfo(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChallengeInfo();
			IHaivenJsonNode member;
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ChallengeInfo.name");
			if (node.TryGetProperty("parameters", out member))
				value.Parameters = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.Map<string>(member, "ChallengeInfo.parameters", (node, path) => HaivenJsonRead.String(node, path));
			if (node.TryGetProperty("session", out member))
				value.Session = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ChallengeInfo.session");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChallengeInfo value)
		{
			writer.WriteStartObject();
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.Parameters != null)
			{
				writer.WritePropertyName("parameters");
				writer.WriteStartObject();
				foreach (var entry0 in value.Parameters)
				{
					writer.WritePropertyName(entry0.Key);
					writer.WriteString(entry0.Value);
				}
				writer.WriteEndObject();
			}
			if (value.Session != null)
			{
				writer.WritePropertyName("session");
				writer.WriteString(value.Session);
			}
			writer.WriteEndObject();
		}

		internal static ChangePasswordRequest ReadChangePasswordRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChangePasswordRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("previous", out member))
				value.Previous = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ChangePasswordRequest.previous");
			if (node.TryGetProperty("proposed", out member))
				value.Proposed = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ChangePasswordRequest.proposed");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChangePasswordRequest value)
		{
			writer.WriteStartObject();
			if (value.Previous != null)
			{
				writer.WritePropertyName("previous");
				writer.WriteString(value.Previous);
			}
			if (value.Proposed != null)
			{
				writer.WritePropertyName("proposed");
				writer.WriteString(value.Proposed);
			}
			writer.WriteEndObject();
		}

		internal static Channel ReadChannel(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new Channel();
			IHaivenJsonNode member;
			if (node.TryGetProperty("canSend", out member))
				value.CanSend = HaivenJsonRead.NullableBoolean(member, "Channel.canSend");
			if (node.TryGetProperty("hasUnread", out member))
				value.HasUnread = HaivenJsonRead.NullableBoolean(member, "Channel.hasUnread");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Channel.id");
			if (node.TryGetProperty("lastReadId", out member))
				value.LastReadId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Channel.lastReadId");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Channel.name");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, Channel value)
		{
			writer.WriteStartObject();
			if (value.CanSend != null)
			{
				writer.WritePropertyName("canSend");
				writer.WriteBoolean(value.CanSend.Value);
			}
			if (value.HasUnread != null)
			{
				writer.WritePropertyName("hasUnread");
				writer.WriteBoolean(value.HasUnread.Value);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.LastReadId != null)
			{
				writer.WritePropertyName("lastReadId");
				writer.WriteString(value.LastReadId);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			writer.WriteEndObject();
		}

		internal static ChannelAudience ReadChannelAudience(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChannelAudience();
			IHaivenJsonNode member;
			if (node.TryGetProperty("send", out member))
				value.Send = HaivenJsonRead.IsNull(member) ? null : ReadAudienceSetting(member, "ChannelAudience.send");
			if (node.TryGetProperty("view", out member))
				value.View = HaivenJsonRead.IsNull(member) ? null : ReadAudienceSetting(member, "ChannelAudience.view");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChannelAudience value)
		{
			writer.WriteStartObject();
			if (value.Send != null)
			{
				writer.WritePropertyName("send");
				RestJson.Write(writer, value.Send);
			}
			if (value.View != null)
			{
				writer.WritePropertyName("view");
				RestJson.Write(writer, value.View);
			}
			writer.WriteEndObject();
		}

		internal static ChannelResponse ReadChannelResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChannelResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("audience", out member))
				value.Audience = HaivenJsonRead.IsNull(member) ? null : ReadChannelAudience(member, "ChannelResponse.audience");
			if (node.TryGetProperty("canSend", out member))
				value.CanSend = HaivenJsonRead.NullableBoolean(member, "ChannelResponse.canSend");
			if (node.TryGetProperty("category", out member))
				value.Category = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ChannelResponse.category");
			if (node.TryGetProperty("channelType", out member))
				value.ChannelType = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ChannelResponse.channelType");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ChannelResponse.id");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ChannelResponse.name");
			if (node.TryGetProperty("position", out member))
				value.Position = HaivenJsonRead.NullableInt64(member, "ChannelResponse.position");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChannelResponse value)
		{
			writer.WriteStartObject();
			if (value.Audience != null)
			{
				writer.WritePropertyName("audience");
				RestJson.Write(writer, value.Audience);
			}
			if (value.CanSend != null)
			{
				writer.WritePropertyName("canSend");
				writer.WriteBoolean(value.CanSend.Value);
			}
			if (value.Category != null)
			{
				writer.WritePropertyName("category");
				writer.WriteString(value.Category);
			}
			if (value.ChannelType != null)
			{
				writer.WritePropertyName("channelType");
				writer.WriteString(value.ChannelType);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.Position != null)
			{
				writer.WritePropertyName("position");
				writer.WriteNumber(value.Position.Value);
			}
			writer.WriteEndObject();
		}

		internal static ClaimRewardRequest ReadClaimRewardRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ClaimRewardRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("claimId", out member))
				value.ClaimId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ClaimRewardRequest.claimId");
			if (node.TryGetProperty("integrationId", out member))
				value.IntegrationId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ClaimRewardRequest.integrationId");
			if (node.TryGetProperty("rewardRef", out member))
				value.RewardRef = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ClaimRewardRequest.rewardRef");
			if (node.TryGetProperty("status", out member))
				value.Status = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ClaimRewardRequest.status");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ClaimRewardRequest value)
		{
			writer.WriteStartObject();
			if (value.ClaimId != null)
			{
				writer.WritePropertyName("claimId");
				writer.WriteString(value.ClaimId);
			}
			if (value.IntegrationId != null)
			{
				writer.WritePropertyName("integrationId");
				writer.WriteString(value.IntegrationId);
			}
			if (value.RewardRef != null)
			{
				writer.WritePropertyName("rewardRef");
				writer.WriteString(value.RewardRef);
			}
			if (value.Status != null)
			{
				writer.WritePropertyName("status");
				writer.WriteString(value.Status);
			}
			writer.WriteEndObject();
		}

		internal static CommunitiesListResponse ReadCommunitiesListResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CommunitiesListResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("activeNowCount", out member))
				value.ActiveNowCount = HaivenJsonRead.NullableInt64(member, "CommunitiesListResponse.activeNowCount");
			if (node.TryGetProperty("appId", out member))
				value.AppId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunitiesListResponse.appId");
			if (node.TryGetProperty("channels", out member))
				value.Channels = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<Channel>(member, "CommunitiesListResponse.channels", (node, path) => ReadChannel(node, path));
			if (node.TryGetProperty("coverUrl", out member))
				value.CoverUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunitiesListResponse.coverUrl");
			if (node.TryGetProperty("iconUrl", out member))
				value.IconUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunitiesListResponse.iconUrl");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunitiesListResponse.id");
			if (node.TryGetProperty("isOfficial", out member))
				value.IsOfficial = HaivenJsonRead.NullableBoolean(member, "CommunitiesListResponse.isOfficial");
			if (node.TryGetProperty("joinPolicy", out member))
				value.JoinPolicy = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunitiesListResponse.joinPolicy");
			if (node.TryGetProperty("lastActiveAt", out member))
				value.LastActiveAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunitiesListResponse.lastActiveAt");
			if (node.TryGetProperty("memberCount", out member))
				value.MemberCount = HaivenJsonRead.NullableInt64(member, "CommunitiesListResponse.memberCount");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunitiesListResponse.name");
			if (node.TryGetProperty("owner", out member))
				value.Owner = HaivenJsonRead.IsNull(member) ? null : ReadSummary(member, "CommunitiesListResponse.owner");
			if (node.TryGetProperty("ownerId", out member))
				value.OwnerId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunitiesListResponse.ownerId");
			if (node.TryGetProperty("ownerType", out member))
				value.OwnerType = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunitiesListResponse.ownerType");
			if (node.TryGetProperty("visibility", out member))
				value.Visibility = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunitiesListResponse.visibility");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CommunitiesListResponse value)
		{
			writer.WriteStartObject();
			if (value.ActiveNowCount != null)
			{
				writer.WritePropertyName("activeNowCount");
				writer.WriteNumber(value.ActiveNowCount.Value);
			}
			if (value.AppId != null)
			{
				writer.WritePropertyName("appId");
				writer.WriteString(value.AppId);
			}
			if (value.Channels != null)
			{
				writer.WritePropertyName("channels");
				writer.WriteStartArray();
				foreach (var item0 in value.Channels)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.CoverUrl != null)
			{
				writer.WritePropertyName("coverUrl");
				writer.WriteString(value.CoverUrl);
			}
			if (value.IconUrl != null)
			{
				writer.WritePropertyName("iconUrl");
				writer.WriteString(value.IconUrl);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.IsOfficial != null)
			{
				writer.WritePropertyName("isOfficial");
				writer.WriteBoolean(value.IsOfficial.Value);
			}
			if (value.JoinPolicy != null)
			{
				writer.WritePropertyName("joinPolicy");
				writer.WriteString(value.JoinPolicy);
			}
			if (value.LastActiveAt != null)
			{
				writer.WritePropertyName("lastActiveAt");
				writer.WriteString(value.LastActiveAt);
			}
			if (value.MemberCount != null)
			{
				writer.WritePropertyName("memberCount");
				writer.WriteNumber(value.MemberCount.Value);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.Owner != null)
			{
				writer.WritePropertyName("owner");
				RestJson.Write(writer, value.Owner);
			}
			if (value.OwnerId != null)
			{
				writer.WritePropertyName("ownerId");
				writer.WriteString(value.OwnerId);
			}
			if (value.OwnerType != null)
			{
				writer.WritePropertyName("ownerType");
				writer.WriteString(value.OwnerType);
			}
			if (value.Visibility != null)
			{
				writer.WritePropertyName("visibility");
				writer.WriteString(value.Visibility);
			}
			writer.WriteEndObject();
		}

		internal static CommunityGroupMembersPage ReadCommunityGroupMembersPage(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CommunityGroupMembersPage();
			IHaivenJsonNode member;
			if (node.TryGetProperty("count", out member))
				value.Count = HaivenJsonRead.NullableInt64(member, "CommunityGroupMembersPage.count");
			if (node.TryGetProperty("members", out member))
				value.Members = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<Summary>(member, "CommunityGroupMembersPage.members", (node, path) => ReadSummary(node, path));
			if (node.TryGetProperty("nextCursor", out member))
				value.NextCursor = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunityGroupMembersPage.nextCursor");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CommunityGroupMembersPage value)
		{
			writer.WriteStartObject();
			if (value.Count != null)
			{
				writer.WritePropertyName("count");
				writer.WriteNumber(value.Count.Value);
			}
			if (value.Members != null)
			{
				writer.WritePropertyName("members");
				writer.WriteStartArray();
				foreach (var item0 in value.Members)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.NextCursor != null)
			{
				writer.WritePropertyName("nextCursor");
				writer.WriteString(value.NextCursor);
			}
			writer.WriteEndObject();
		}

		internal static CommunityGroupSummary ReadCommunityGroupSummary(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CommunityGroupSummary();
			IHaivenJsonNode member;
			if (node.TryGetProperty("color", out member))
				value.Color = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunityGroupSummary.color");
			if (node.TryGetProperty("icon", out member))
				value.Icon = HaivenJsonRead.IsNull(member) ? null : ReadEmoji(member, "CommunityGroupSummary.icon");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunityGroupSummary.id");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunityGroupSummary.name");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CommunityGroupSummary value)
		{
			writer.WriteStartObject();
			if (value.Color != null)
			{
				writer.WritePropertyName("color");
				writer.WriteString(value.Color);
			}
			if (value.Icon != null)
			{
				writer.WritePropertyName("icon");
				RestJson.Write(writer, value.Icon);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			writer.WriteEndObject();
		}

		internal static CommunityJoinRequest ReadCommunityJoinRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CommunityJoinRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("createdAt", out member))
				value.CreatedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunityJoinRequest.createdAt");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunityJoinRequest.id");
			if (node.TryGetProperty("user", out member))
				value.User = HaivenJsonRead.IsNull(member) ? null : ReadSummary(member, "CommunityJoinRequest.user");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CommunityJoinRequest value)
		{
			writer.WriteStartObject();
			if (value.CreatedAt != null)
			{
				writer.WritePropertyName("createdAt");
				writer.WriteString(value.CreatedAt);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.User != null)
			{
				writer.WritePropertyName("user");
				RestJson.Write(writer, value.User);
			}
			writer.WriteEndObject();
		}

		internal static CommunityJoinRequestsPage ReadCommunityJoinRequestsPage(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CommunityJoinRequestsPage();
			IHaivenJsonNode member;
			if (node.TryGetProperty("count", out member))
				value.Count = HaivenJsonRead.NullableInt64(member, "CommunityJoinRequestsPage.count");
			if (node.TryGetProperty("nextCursor", out member))
				value.NextCursor = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunityJoinRequestsPage.nextCursor");
			if (node.TryGetProperty("requests", out member))
				value.Requests = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<CommunityJoinRequest>(member, "CommunityJoinRequestsPage.requests", (node, path) => ReadCommunityJoinRequest(node, path));
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CommunityJoinRequestsPage value)
		{
			writer.WriteStartObject();
			if (value.Count != null)
			{
				writer.WritePropertyName("count");
				writer.WriteNumber(value.Count.Value);
			}
			if (value.NextCursor != null)
			{
				writer.WritePropertyName("nextCursor");
				writer.WriteString(value.NextCursor);
			}
			if (value.Requests != null)
			{
				writer.WritePropertyName("requests");
				writer.WriteStartArray();
				foreach (var item0 in value.Requests)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static CommunityMembersPage ReadCommunityMembersPage(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CommunityMembersPage();
			IHaivenJsonNode member;
			if (node.TryGetProperty("count", out member))
				value.Count = HaivenJsonRead.NullableInt64(member, "CommunityMembersPage.count");
			if (node.TryGetProperty("members", out member))
				value.Members = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<ListCommunityMembersResponse>(member, "CommunityMembersPage.members", (node, path) => ReadListCommunityMembersResponse(node, path));
			if (node.TryGetProperty("nextCursor", out member))
				value.NextCursor = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunityMembersPage.nextCursor");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CommunityMembersPage value)
		{
			writer.WriteStartObject();
			if (value.Count != null)
			{
				writer.WritePropertyName("count");
				writer.WriteNumber(value.Count.Value);
			}
			if (value.Members != null)
			{
				writer.WritePropertyName("members");
				writer.WriteStartArray();
				foreach (var item0 in value.Members)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.NextCursor != null)
			{
				writer.WritePropertyName("nextCursor");
				writer.WriteString(value.NextCursor);
			}
			writer.WriteEndObject();
		}

		internal static CommunityReportRequest ReadCommunityReportRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CommunityReportRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("details", out member))
				value.Details = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunityReportRequest.details");
			if (node.TryGetProperty("reason", out member))
				value.Reason = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunityReportRequest.reason");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CommunityReportRequest value)
		{
			writer.WriteStartObject();
			if (value.Details != null)
			{
				writer.WritePropertyName("details");
				writer.WriteString(value.Details);
			}
			if (value.Reason != null)
			{
				writer.WritePropertyName("reason");
				writer.WriteString(value.Reason);
			}
			writer.WriteEndObject();
		}

		internal static CommunityResponse ReadCommunityResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CommunityResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("appId", out member))
				value.AppId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunityResponse.appId");
			if (node.TryGetProperty("coverUrl", out member))
				value.CoverUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunityResponse.coverUrl");
			if (node.TryGetProperty("iconUrl", out member))
				value.IconUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunityResponse.iconUrl");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunityResponse.id");
			if (node.TryGetProperty("isOfficial", out member))
				value.IsOfficial = HaivenJsonRead.NullableBoolean(member, "CommunityResponse.isOfficial");
			if (node.TryGetProperty("joinPolicy", out member))
				value.JoinPolicy = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunityResponse.joinPolicy");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunityResponse.name");
			if (node.TryGetProperty("ownerUserId", out member))
				value.OwnerUserId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunityResponse.ownerUserId");
			if (node.TryGetProperty("visibility", out member))
				value.Visibility = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunityResponse.visibility");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CommunityResponse value)
		{
			writer.WriteStartObject();
			if (value.AppId != null)
			{
				writer.WritePropertyName("appId");
				writer.WriteString(value.AppId);
			}
			if (value.CoverUrl != null)
			{
				writer.WritePropertyName("coverUrl");
				writer.WriteString(value.CoverUrl);
			}
			if (value.IconUrl != null)
			{
				writer.WritePropertyName("iconUrl");
				writer.WriteString(value.IconUrl);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.IsOfficial != null)
			{
				writer.WritePropertyName("isOfficial");
				writer.WriteBoolean(value.IsOfficial.Value);
			}
			if (value.JoinPolicy != null)
			{
				writer.WritePropertyName("joinPolicy");
				writer.WriteString(value.JoinPolicy);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.OwnerUserId != null)
			{
				writer.WritePropertyName("ownerUserId");
				writer.WriteString(value.OwnerUserId);
			}
			if (value.Visibility != null)
			{
				writer.WritePropertyName("visibility");
				writer.WriteString(value.Visibility);
			}
			writer.WriteEndObject();
		}

		internal static CommunityRoleSummary ReadCommunityRoleSummary(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CommunityRoleSummary();
			IHaivenJsonNode member;
			if (node.TryGetProperty("color", out member))
				value.Color = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunityRoleSummary.color");
			if (node.TryGetProperty("icon", out member))
				value.Icon = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunityRoleSummary.icon");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunityRoleSummary.id");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunityRoleSummary.name");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CommunityRoleSummary value)
		{
			writer.WriteStartObject();
			if (value.Color != null)
			{
				writer.WritePropertyName("color");
				writer.WriteString(value.Color);
			}
			if (value.Icon != null)
			{
				writer.WritePropertyName("icon");
				writer.WriteString(value.Icon);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			writer.WriteEndObject();
		}

		internal static CommunityStatsResponse ReadCommunityStatsResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CommunityStatsResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("lastActiveAt", out member))
				value.LastActiveAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CommunityStatsResponse.lastActiveAt");
			if (node.TryGetProperty("messagesPerDay", out member))
				value.MessagesPerDay = HaivenJsonRead.NullableDouble(member, "CommunityStatsResponse.messagesPerDay");
			if (node.TryGetProperty("previousMessagesPerDay", out member))
				value.PreviousMessagesPerDay = HaivenJsonRead.NullableDouble(member, "CommunityStatsResponse.previousMessagesPerDay");
			if (node.TryGetProperty("reportsCount", out member))
				value.ReportsCount = HaivenJsonRead.NullableInt64(member, "CommunityStatsResponse.reportsCount");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CommunityStatsResponse value)
		{
			writer.WriteStartObject();
			if (value.LastActiveAt != null)
			{
				writer.WritePropertyName("lastActiveAt");
				writer.WriteString(value.LastActiveAt);
			}
			if (value.MessagesPerDay != null)
			{
				writer.WritePropertyName("messagesPerDay");
				writer.WriteNumber(value.MessagesPerDay.Value);
			}
			if (value.PreviousMessagesPerDay != null)
			{
				writer.WritePropertyName("previousMessagesPerDay");
				writer.WriteNumber(value.PreviousMessagesPerDay.Value);
			}
			if (value.ReportsCount != null)
			{
				writer.WritePropertyName("reportsCount");
				writer.WriteNumber(value.ReportsCount.Value);
			}
			writer.WriteEndObject();
		}

		internal static CompleteCommunityImageRequest ReadCompleteCommunityImageRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CompleteCommunityImageRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("imageId", out member))
				value.ImageId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CompleteCommunityImageRequest.imageId");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CompleteCommunityImageRequest value)
		{
			writer.WriteStartObject();
			if (value.ImageId != null)
			{
				writer.WritePropertyName("imageId");
				writer.WriteString(value.ImageId);
			}
			writer.WriteEndObject();
		}

		internal static CompleteUserImageRequest ReadCompleteUserImageRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CompleteUserImageRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("imageId", out member))
				value.ImageId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CompleteUserImageRequest.imageId");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CompleteUserImageRequest value)
		{
			writer.WriteStartObject();
			if (value.ImageId != null)
			{
				writer.WritePropertyName("imageId");
				writer.WriteString(value.ImageId);
			}
			writer.WriteEndObject();
		}

		internal static ConfirmForgotPasswordRequest ReadConfirmForgotPasswordRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ConfirmForgotPasswordRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("confirmationCode", out member))
				value.ConfirmationCode = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ConfirmForgotPasswordRequest.confirmationCode");
			if (node.TryGetProperty("newPassword", out member))
				value.NewPassword = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ConfirmForgotPasswordRequest.newPassword");
			if (node.TryGetProperty("username", out member))
				value.Username = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ConfirmForgotPasswordRequest.username");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ConfirmForgotPasswordRequest value)
		{
			writer.WriteStartObject();
			if (value.ConfirmationCode != null)
			{
				writer.WritePropertyName("confirmationCode");
				writer.WriteString(value.ConfirmationCode);
			}
			if (value.NewPassword != null)
			{
				writer.WritePropertyName("newPassword");
				writer.WriteString(value.NewPassword);
			}
			if (value.Username != null)
			{
				writer.WritePropertyName("username");
				writer.WriteString(value.Username);
			}
			writer.WriteEndObject();
		}

		internal static ConfirmReenableRequest ReadConfirmReenableRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ConfirmReenableRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("code", out member))
				value.Code = HaivenJsonRead.String(member, "ConfirmReenableRequest.code");
			else
				throw HaivenJsonRead.Missing("ConfirmReenableRequest.code");
			if (node.TryGetProperty("ticket", out member))
				value.Ticket = HaivenJsonRead.String(member, "ConfirmReenableRequest.ticket");
			else
				throw HaivenJsonRead.Missing("ConfirmReenableRequest.ticket");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ConfirmReenableRequest value)
		{
			writer.WriteStartObject();
			if (value.Code != null)
			{
				writer.WritePropertyName("code");
				writer.WriteString(value.Code);
			}
			if (value.Ticket != null)
			{
				writer.WritePropertyName("ticket");
				writer.WriteString(value.Ticket);
			}
			writer.WriteEndObject();
		}

		internal static ConfirmValidationCodeRequest ReadConfirmValidationCodeRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ConfirmValidationCodeRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("email", out member))
				value.Email = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ConfirmValidationCodeRequest.email");
			if (node.TryGetProperty("secret", out member))
				value.Secret = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ConfirmValidationCodeRequest.secret");
			if (node.TryGetProperty("token", out member))
				value.Token = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ConfirmValidationCodeRequest.token");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ConfirmValidationCodeRequest value)
		{
			writer.WriteStartObject();
			if (value.Email != null)
			{
				writer.WritePropertyName("email");
				writer.WriteString(value.Email);
			}
			if (value.Secret != null)
			{
				writer.WritePropertyName("secret");
				writer.WriteString(value.Secret);
			}
			if (value.Token != null)
			{
				writer.WritePropertyName("token");
				writer.WriteString(value.Token);
			}
			writer.WriteEndObject();
		}

		internal static ConnectIDVerificationRequest ReadConnectIDVerificationRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ConnectIDVerificationRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("criteria", out member))
				value.Criteria = HaivenJsonRead.IsNull(member) ? null : ReadVerificationCriteria(member, "ConnectIDVerificationRequest.criteria");
			if (node.TryGetProperty("options", out member))
				value.Options = HaivenJsonRead.IsNull(member) ? null : ReadVerificationOptions(member, "ConnectIDVerificationRequest.options");
			if (node.TryGetProperty("subjectEmail", out member))
				value.SubjectEmail = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ConnectIDVerificationRequest.subjectEmail");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ConnectIDVerificationRequest value)
		{
			writer.WriteStartObject();
			if (value.Criteria != null)
			{
				writer.WritePropertyName("criteria");
				RestJson.Write(writer, value.Criteria);
			}
			if (value.Options != null)
			{
				writer.WritePropertyName("options");
				RestJson.Write(writer, value.Options);
			}
			if (value.SubjectEmail != null)
			{
				writer.WritePropertyName("subjectEmail");
				writer.WriteString(value.SubjectEmail);
			}
			writer.WriteEndObject();
		}

		internal static ConsumeItemResponse ReadConsumeItemResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ConsumeItemResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("eventId", out member))
				value.EventId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ConsumeItemResponse.eventId");
			if (node.TryGetProperty("itemRef", out member))
				value.ItemRef = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ConsumeItemResponse.itemRef");
			if (node.TryGetProperty("remaining", out member))
				value.Remaining = HaivenJsonRead.NullableInt64(member, "ConsumeItemResponse.remaining");
			if (node.TryGetProperty("revision", out member))
				value.Revision = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ConsumeItemResponse.revision");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ConsumeItemResponse value)
		{
			writer.WriteStartObject();
			if (value.EventId != null)
			{
				writer.WritePropertyName("eventId");
				writer.WriteString(value.EventId);
			}
			if (value.ItemRef != null)
			{
				writer.WritePropertyName("itemRef");
				writer.WriteString(value.ItemRef);
			}
			if (value.Remaining != null)
			{
				writer.WritePropertyName("remaining");
				writer.WriteNumber(value.Remaining.Value);
			}
			if (value.Revision != null)
			{
				writer.WritePropertyName("revision");
				writer.WriteString(value.Revision);
			}
			writer.WriteEndObject();
		}

		internal static CreateChannelRequest ReadCreateChannelRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CreateChannelRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("category", out member))
				value.Category = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateChannelRequest.category");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateChannelRequest.name");
			if (node.TryGetProperty("position", out member))
				value.Position = HaivenJsonRead.NullableInt64(member, "CreateChannelRequest.position");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CreateChannelRequest value)
		{
			writer.WriteStartObject();
			if (value.Category != null)
			{
				writer.WritePropertyName("category");
				writer.WriteString(value.Category);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.Position != null)
			{
				writer.WritePropertyName("position");
				writer.WriteNumber(value.Position.Value);
			}
			writer.WriteEndObject();
		}

		internal static CreateChannelRow ReadCreateChannelRow(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CreateChannelRow();
			IHaivenJsonNode member;
			if (node.TryGetProperty("category", out member))
				value.Category = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateChannelRow.category");
			if (node.TryGetProperty("channelType", out member))
				value.ChannelType = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateChannelRow.channelType");
			if (node.TryGetProperty("createdByUserId", out member))
				value.CreatedByUserId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateChannelRow.createdByUserId");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateChannelRow.id");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateChannelRow.name");
			if (node.TryGetProperty("position", out member))
				value.Position = HaivenJsonRead.NullableInt64(member, "CreateChannelRow.position");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CreateChannelRow value)
		{
			writer.WriteStartObject();
			if (value.Category != null)
			{
				writer.WritePropertyName("category");
				writer.WriteString(value.Category);
			}
			if (value.ChannelType != null)
			{
				writer.WritePropertyName("channelType");
				writer.WriteString(value.ChannelType);
			}
			if (value.CreatedByUserId != null)
			{
				writer.WritePropertyName("createdByUserId");
				writer.WriteString(value.CreatedByUserId);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.Position != null)
			{
				writer.WritePropertyName("position");
				writer.WriteNumber(value.Position.Value);
			}
			writer.WriteEndObject();
		}

		internal static CreateCommunityImageRequest ReadCreateCommunityImageRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CreateCommunityImageRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("contentType", out member))
				value.ContentType = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateCommunityImageRequest.contentType");
			if (node.TryGetProperty("fileExt", out member))
				value.FileExt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateCommunityImageRequest.fileExt");
			if (node.TryGetProperty("imageType", out member))
				value.ImageType = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateCommunityImageRequest.imageType");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CreateCommunityImageRequest value)
		{
			writer.WriteStartObject();
			if (value.ContentType != null)
			{
				writer.WritePropertyName("contentType");
				writer.WriteString(value.ContentType);
			}
			if (value.FileExt != null)
			{
				writer.WritePropertyName("fileExt");
				writer.WriteString(value.FileExt);
			}
			if (value.ImageType != null)
			{
				writer.WritePropertyName("imageType");
				writer.WriteString(value.ImageType);
			}
			writer.WriteEndObject();
		}

		internal static CreateCommunityInviteRequest ReadCreateCommunityInviteRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CreateCommunityInviteRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("assignedRoles", out member))
				value.AssignedRoles = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<string>(member, "CreateCommunityInviteRequest.assignedRoles", (node, path) => HaivenJsonRead.String(node, path));
			if (node.TryGetProperty("expiresAt", out member))
				value.ExpiresAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateCommunityInviteRequest.expiresAt");
			if (node.TryGetProperty("targetUserId", out member))
				value.TargetUserId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateCommunityInviteRequest.targetUserId");
			if (node.TryGetProperty("usesAllowed", out member))
				value.UsesAllowed = HaivenJsonRead.NullableInt64(member, "CreateCommunityInviteRequest.usesAllowed");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CreateCommunityInviteRequest value)
		{
			writer.WriteStartObject();
			if (value.AssignedRoles != null)
			{
				writer.WritePropertyName("assignedRoles");
				writer.WriteStartArray();
				foreach (var item0 in value.AssignedRoles)
				{
					writer.WriteString(item0);
				}
				writer.WriteEndArray();
			}
			if (value.ExpiresAt != null)
			{
				writer.WritePropertyName("expiresAt");
				writer.WriteString(value.ExpiresAt);
			}
			if (value.TargetUserId != null)
			{
				writer.WritePropertyName("targetUserId");
				writer.WriteString(value.TargetUserId);
			}
			if (value.UsesAllowed != null)
			{
				writer.WritePropertyName("usesAllowed");
				writer.WriteNumber(value.UsesAllowed.Value);
			}
			writer.WriteEndObject();
		}

		internal static CreateCommunityRequest ReadCreateCommunityRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CreateCommunityRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("appId", out member))
				value.AppId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateCommunityRequest.appId");
			if (node.TryGetProperty("joinPolicy", out member))
				value.JoinPolicy = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateCommunityRequest.joinPolicy");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateCommunityRequest.name");
			if (node.TryGetProperty("visibility", out member))
				value.Visibility = HaivenJsonRead.String(member, "CreateCommunityRequest.visibility");
			else
				throw HaivenJsonRead.Missing("CreateCommunityRequest.visibility");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CreateCommunityRequest value)
		{
			writer.WriteStartObject();
			if (value.AppId != null)
			{
				writer.WritePropertyName("appId");
				writer.WriteString(value.AppId);
			}
			if (value.JoinPolicy != null)
			{
				writer.WritePropertyName("joinPolicy");
				writer.WriteString(value.JoinPolicy);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.Visibility != null)
			{
				writer.WritePropertyName("visibility");
				writer.WriteString(value.Visibility);
			}
			writer.WriteEndObject();
		}

		internal static CreateGroupRequest ReadCreateGroupRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CreateGroupRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("color", out member))
				value.Color = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateGroupRequest.color");
			if (node.TryGetProperty("icon", out member))
				value.Icon = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateGroupRequest.icon");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateGroupRequest.name");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CreateGroupRequest value)
		{
			writer.WriteStartObject();
			if (value.Color != null)
			{
				writer.WritePropertyName("color");
				writer.WriteString(value.Color);
			}
			if (value.Icon != null)
			{
				writer.WritePropertyName("icon");
				writer.WriteString(value.Icon);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			writer.WriteEndObject();
		}

		internal static CreateHandoffRequest ReadCreateHandoffRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CreateHandoffRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("codeChallenge", out member))
				value.CodeChallenge = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateHandoffRequest.codeChallenge");
			if (node.TryGetProperty("codeChallengeMethod", out member))
				value.CodeChallengeMethod = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateHandoffRequest.codeChallengeMethod");
			if (node.TryGetProperty("environmentId", out member))
				value.EnvironmentId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateHandoffRequest.environmentId");
			if (node.TryGetProperty("integrationId", out member))
				value.IntegrationId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateHandoffRequest.integrationId");
			if (node.TryGetProperty("redirectUri", out member))
				value.RedirectUri = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateHandoffRequest.redirectUri");
			if (node.TryGetProperty("state", out member))
				value.State = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateHandoffRequest.state");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CreateHandoffRequest value)
		{
			writer.WriteStartObject();
			if (value.CodeChallenge != null)
			{
				writer.WritePropertyName("codeChallenge");
				writer.WriteString(value.CodeChallenge);
			}
			if (value.CodeChallengeMethod != null)
			{
				writer.WritePropertyName("codeChallengeMethod");
				writer.WriteString(value.CodeChallengeMethod);
			}
			if (value.EnvironmentId != null)
			{
				writer.WritePropertyName("environmentId");
				writer.WriteString(value.EnvironmentId);
			}
			if (value.IntegrationId != null)
			{
				writer.WritePropertyName("integrationId");
				writer.WriteString(value.IntegrationId);
			}
			if (value.RedirectUri != null)
			{
				writer.WritePropertyName("redirectUri");
				writer.WriteString(value.RedirectUri);
			}
			if (value.State != null)
			{
				writer.WritePropertyName("state");
				writer.WriteString(value.State);
			}
			writer.WriteEndObject();
		}

		internal static CreateHandoffResponse ReadCreateHandoffResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CreateHandoffResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("code", out member))
				value.Code = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateHandoffResponse.code");
			if (node.TryGetProperty("expiresAt", out member))
				value.ExpiresAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateHandoffResponse.expiresAt");
			if (node.TryGetProperty("redirectUri", out member))
				value.RedirectUri = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateHandoffResponse.redirectUri");
			if (node.TryGetProperty("state", out member))
				value.State = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateHandoffResponse.state");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CreateHandoffResponse value)
		{
			writer.WriteStartObject();
			if (value.Code != null)
			{
				writer.WritePropertyName("code");
				writer.WriteString(value.Code);
			}
			if (value.ExpiresAt != null)
			{
				writer.WritePropertyName("expiresAt");
				writer.WriteString(value.ExpiresAt);
			}
			if (value.RedirectUri != null)
			{
				writer.WritePropertyName("redirectUri");
				writer.WriteString(value.RedirectUri);
			}
			if (value.State != null)
			{
				writer.WritePropertyName("state");
				writer.WriteString(value.State);
			}
			writer.WriteEndObject();
		}

		internal static CreateImageItemResponse ReadCreateImageItemResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CreateImageItemResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("contentDisposition", out member))
				value.ContentDisposition = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateImageItemResponse.contentDisposition");
			if (node.TryGetProperty("contentType", out member))
				value.ContentType = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateImageItemResponse.contentType");
			if (node.TryGetProperty("fileName", out member))
				value.FileName = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateImageItemResponse.fileName");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateImageItemResponse.id");
			if (node.TryGetProperty("presignedUrl", out member))
				value.PresignedUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateImageItemResponse.presignedUrl");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CreateImageItemResponse value)
		{
			writer.WriteStartObject();
			if (value.ContentDisposition != null)
			{
				writer.WritePropertyName("contentDisposition");
				writer.WriteString(value.ContentDisposition);
			}
			if (value.ContentType != null)
			{
				writer.WritePropertyName("contentType");
				writer.WriteString(value.ContentType);
			}
			if (value.FileName != null)
			{
				writer.WritePropertyName("fileName");
				writer.WriteString(value.FileName);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.PresignedUrl != null)
			{
				writer.WritePropertyName("presignedUrl");
				writer.WriteString(value.PresignedUrl);
			}
			writer.WriteEndObject();
		}

		internal static CreateRequest ReadCreateRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CreateRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("admissionId", out member))
				value.AdmissionId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateRequest.admissionId");
			if (node.TryGetProperty("allowMixedAges", out member))
				value.AllowMixedAges = HaivenJsonRead.NullableBoolean(member, "CreateRequest.allowMixedAges");
			if (node.TryGetProperty("connectionId", out member))
				value.ConnectionId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateRequest.connectionId");
			if (node.TryGetProperty("joinPayload", out member))
				value.JoinPayload = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateRequest.joinPayload");
			if (node.TryGetProperty("maxMembers", out member))
				value.MaxMembers = HaivenJsonRead.NullableInt64(member, "CreateRequest.maxMembers");
			if (node.TryGetProperty("metadata", out member))
				value.Metadata = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.Map<string>(member, "CreateRequest.metadata", (node, path) => HaivenJsonRead.String(node, path));
			if (node.TryGetProperty("requireRelay", out member))
				value.RequireRelay = HaivenJsonRead.NullableBoolean(member, "CreateRequest.requireRelay");
			if (node.TryGetProperty("resumeToken", out member))
				value.ResumeToken = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateRequest.resumeToken");
			if (node.TryGetProperty("visibility", out member))
				value.Visibility = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateRequest.visibility");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CreateRequest value)
		{
			writer.WriteStartObject();
			if (value.AdmissionId != null)
			{
				writer.WritePropertyName("admissionId");
				writer.WriteString(value.AdmissionId);
			}
			if (value.AllowMixedAges != null)
			{
				writer.WritePropertyName("allowMixedAges");
				writer.WriteBoolean(value.AllowMixedAges.Value);
			}
			if (value.ConnectionId != null)
			{
				writer.WritePropertyName("connectionId");
				writer.WriteString(value.ConnectionId);
			}
			if (value.JoinPayload != null)
			{
				writer.WritePropertyName("joinPayload");
				writer.WriteString(value.JoinPayload);
			}
			if (value.MaxMembers != null)
			{
				writer.WritePropertyName("maxMembers");
				writer.WriteNumber(value.MaxMembers.Value);
			}
			if (value.Metadata != null)
			{
				writer.WritePropertyName("metadata");
				writer.WriteStartObject();
				foreach (var entry0 in value.Metadata)
				{
					writer.WritePropertyName(entry0.Key);
					writer.WriteString(entry0.Value);
				}
				writer.WriteEndObject();
			}
			if (value.RequireRelay != null)
			{
				writer.WritePropertyName("requireRelay");
				writer.WriteBoolean(value.RequireRelay.Value);
			}
			if (value.ResumeToken != null)
			{
				writer.WritePropertyName("resumeToken");
				writer.WriteString(value.ResumeToken);
			}
			if (value.Visibility != null)
			{
				writer.WritePropertyName("visibility");
				writer.WriteString(value.Visibility);
			}
			writer.WriteEndObject();
		}

		internal static CreateResponse ReadCreateResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CreateResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("chatChannelId", out member))
				value.ChatChannelId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateResponse.chatChannelId");
			if (node.TryGetProperty("joinCode", out member))
				value.JoinCode = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateResponse.joinCode");
			if (node.TryGetProperty("participationId", out member))
				value.ParticipationId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateResponse.participationId");
			if (node.TryGetProperty("relayPolicy", out member))
				value.RelayPolicy = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateResponse.relayPolicy");
			if (node.TryGetProperty("sessionId", out member))
				value.SessionId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateResponse.sessionId");
			if (node.TryGetProperty("state", out member))
				value.State = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateResponse.state");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CreateResponse value)
		{
			writer.WriteStartObject();
			if (value.ChatChannelId != null)
			{
				writer.WritePropertyName("chatChannelId");
				writer.WriteString(value.ChatChannelId);
			}
			if (value.JoinCode != null)
			{
				writer.WritePropertyName("joinCode");
				writer.WriteString(value.JoinCode);
			}
			if (value.ParticipationId != null)
			{
				writer.WritePropertyName("participationId");
				writer.WriteString(value.ParticipationId);
			}
			if (value.RelayPolicy != null)
			{
				writer.WritePropertyName("relayPolicy");
				writer.WriteString(value.RelayPolicy);
			}
			if (value.SessionId != null)
			{
				writer.WritePropertyName("sessionId");
				writer.WriteString(value.SessionId);
			}
			if (value.State != null)
			{
				writer.WritePropertyName("state");
				writer.WriteString(value.State);
			}
			writer.WriteEndObject();
		}

		internal static CreateRoleRequest ReadCreateRoleRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CreateRoleRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("color", out member))
				value.Color = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateRoleRequest.color");
			if (node.TryGetProperty("icon", out member))
				value.Icon = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateRoleRequest.icon");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateRoleRequest.name");
			if (node.TryGetProperty("permissions", out member))
				value.Permissions = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<string>(member, "CreateRoleRequest.permissions", (node, path) => HaivenJsonRead.String(node, path));
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CreateRoleRequest value)
		{
			writer.WriteStartObject();
			if (value.Color != null)
			{
				writer.WritePropertyName("color");
				writer.WriteString(value.Color);
			}
			if (value.Icon != null)
			{
				writer.WritePropertyName("icon");
				writer.WriteString(value.Icon);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.Permissions != null)
			{
				writer.WritePropertyName("permissions");
				writer.WriteStartArray();
				foreach (var item0 in value.Permissions)
				{
					writer.WriteString(item0);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static CreateUserImageRequest ReadCreateUserImageRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CreateUserImageRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("contentType", out member))
				value.ContentType = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateUserImageRequest.contentType");
			if (node.TryGetProperty("fileExt", out member))
				value.FileExt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateUserImageRequest.fileExt");
			if (node.TryGetProperty("imageType", out member))
				value.ImageType = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreateUserImageRequest.imageType");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CreateUserImageRequest value)
		{
			writer.WriteStartObject();
			if (value.ContentType != null)
			{
				writer.WritePropertyName("contentType");
				writer.WriteString(value.ContentType);
			}
			if (value.FileExt != null)
			{
				writer.WritePropertyName("fileExt");
				writer.WriteString(value.FileExt);
			}
			if (value.ImageType != null)
			{
				writer.WritePropertyName("imageType");
				writer.WriteString(value.ImageType);
			}
			writer.WriteEndObject();
		}

		internal static CreditCardVerificationRequest ReadCreditCardVerificationRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CreditCardVerificationRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("criteria", out member))
				value.Criteria = HaivenJsonRead.IsNull(member) ? null : ReadVerificationCriteria(member, "CreditCardVerificationRequest.criteria");
			if (node.TryGetProperty("options", out member))
				value.Options = HaivenJsonRead.IsNull(member) ? null : ReadVerificationOptions(member, "CreditCardVerificationRequest.options");
			if (node.TryGetProperty("subjectEmail", out member))
				value.SubjectEmail = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CreditCardVerificationRequest.subjectEmail");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CreditCardVerificationRequest value)
		{
			writer.WriteStartObject();
			if (value.Criteria != null)
			{
				writer.WritePropertyName("criteria");
				RestJson.Write(writer, value.Criteria);
			}
			if (value.Options != null)
			{
				writer.WritePropertyName("options");
				RestJson.Write(writer, value.Options);
			}
			if (value.SubjectEmail != null)
			{
				writer.WritePropertyName("subjectEmail");
				writer.WriteString(value.SubjectEmail);
			}
			writer.WriteEndObject();
		}

		internal static CurrentUserSessionResponse ReadCurrentUserSessionResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CurrentUserSessionResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("consentRetryAt", out member))
				value.ConsentRetryAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CurrentUserSessionResponse.consentRetryAt");
			if (node.TryGetProperty("displayName", out member))
				value.DisplayName = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CurrentUserSessionResponse.displayName");
			if (node.TryGetProperty("email", out member))
				value.Email = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CurrentUserSessionResponse.email");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CurrentUserSessionResponse.id");
			if (node.TryGetProperty("legal", out member))
				value.Legal = HaivenJsonRead.IsNull(member) ? null : ReadStanding(member, "CurrentUserSessionResponse.legal");
			if (node.TryGetProperty("profileImageUrl", out member))
				value.ProfileImageUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CurrentUserSessionResponse.profileImageUrl");
			if (node.TryGetProperty("username", out member))
				value.Username = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CurrentUserSessionResponse.username");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CurrentUserSessionResponse value)
		{
			writer.WriteStartObject();
			if (value.ConsentRetryAt != null)
			{
				writer.WritePropertyName("consentRetryAt");
				writer.WriteString(value.ConsentRetryAt);
			}
			if (value.DisplayName != null)
			{
				writer.WritePropertyName("displayName");
				writer.WriteString(value.DisplayName);
			}
			if (value.Email != null)
			{
				writer.WritePropertyName("email");
				writer.WriteString(value.Email);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Legal != null)
			{
				writer.WritePropertyName("legal");
				RestJson.Write(writer, value.Legal);
			}
			if (value.ProfileImageUrl != null)
			{
				writer.WritePropertyName("profileImageUrl");
				writer.WriteString(value.ProfileImageUrl);
			}
			if (value.Username != null)
			{
				writer.WritePropertyName("username");
				writer.WriteString(value.Username);
			}
			writer.WriteEndObject();
		}

		internal static CustomAgeVerificationRequest ReadCustomAgeVerificationRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CustomAgeVerificationRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("criteria", out member))
				value.Criteria = HaivenJsonRead.IsNull(member) ? null : ReadVerificationCriteria(member, "CustomAgeVerificationRequest.criteria");
			if (node.TryGetProperty("options", out member))
				value.Options = HaivenJsonRead.IsNull(member) ? null : ReadVerificationOptions(member, "CustomAgeVerificationRequest.options");
			if (node.TryGetProperty("scenarioId", out member))
				value.ScenarioId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "CustomAgeVerificationRequest.scenarioId");
			if (node.TryGetProperty("subject", out member))
				value.Subject = HaivenJsonRead.IsNull(member) ? null : ReadVerificationSubject(member, "CustomAgeVerificationRequest.subject");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CustomAgeVerificationRequest value)
		{
			writer.WriteStartObject();
			if (value.Criteria != null)
			{
				writer.WritePropertyName("criteria");
				RestJson.Write(writer, value.Criteria);
			}
			if (value.Options != null)
			{
				writer.WritePropertyName("options");
				RestJson.Write(writer, value.Options);
			}
			if (value.ScenarioId != null)
			{
				writer.WritePropertyName("scenarioId");
				writer.WriteString(value.ScenarioId);
			}
			if (value.Subject != null)
			{
				writer.WritePropertyName("subject");
				RestJson.Write(writer, value.Subject);
			}
			writer.WriteEndObject();
		}

		internal static CustomEmoji ReadCustomEmoji(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new CustomEmoji();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "CustomEmoji.id");
			else
				throw HaivenJsonRead.Missing("CustomEmoji.id");
			if (node.TryGetProperty("imageUrl", out member))
				value.ImageUrl = HaivenJsonRead.String(member, "CustomEmoji.imageUrl");
			else
				throw HaivenJsonRead.Missing("CustomEmoji.imageUrl");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.String(member, "CustomEmoji.name");
			else
				throw HaivenJsonRead.Missing("CustomEmoji.name");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, CustomEmoji value)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.ImageUrl != null)
			{
				writer.WritePropertyName("imageUrl");
				writer.WriteString(value.ImageUrl);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			writer.WriteEndObject();
		}

		internal static DM ReadDM(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new DM();
			IHaivenJsonNode member;
			if (node.TryGetProperty("channelId", out member))
				value.ChannelId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DM.channelId");
			if (node.TryGetProperty("friend", out member))
				value.Friend = HaivenJsonRead.IsNull(member) ? null : ReadDMMember(member, "DM.friend");
			if (node.TryGetProperty("readOnly", out member))
				value.ReadOnly = HaivenJsonRead.NullableBoolean(member, "DM.readOnly");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, DM value)
		{
			writer.WriteStartObject();
			if (value.ChannelId != null)
			{
				writer.WritePropertyName("channelId");
				writer.WriteString(value.ChannelId);
			}
			if (value.Friend != null)
			{
				writer.WritePropertyName("friend");
				RestJson.Write(writer, value.Friend);
			}
			if (value.ReadOnly != null)
			{
				writer.WritePropertyName("readOnly");
				writer.WriteBoolean(value.ReadOnly.Value);
			}
			writer.WriteEndObject();
		}

		internal static DMListing ReadDMListing(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new DMListing();
			IHaivenJsonNode member;
			if (node.TryGetProperty("channelId", out member))
				value.ChannelId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DMListing.channelId");
			if (node.TryGetProperty("friend", out member))
				value.Friend = HaivenJsonRead.IsNull(member) ? null : ReadDMMember(member, "DMListing.friend");
			if (node.TryGetProperty("hasUnread", out member))
				value.HasUnread = HaivenJsonRead.NullableBoolean(member, "DMListing.hasUnread");
			if (node.TryGetProperty("lastMessageAt", out member))
				value.LastMessageAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DMListing.lastMessageAt");
			if (node.TryGetProperty("readOnly", out member))
				value.ReadOnly = HaivenJsonRead.NullableBoolean(member, "DMListing.readOnly");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, DMListing value)
		{
			writer.WriteStartObject();
			if (value.ChannelId != null)
			{
				writer.WritePropertyName("channelId");
				writer.WriteString(value.ChannelId);
			}
			if (value.Friend != null)
			{
				writer.WritePropertyName("friend");
				RestJson.Write(writer, value.Friend);
			}
			if (value.HasUnread != null)
			{
				writer.WritePropertyName("hasUnread");
				writer.WriteBoolean(value.HasUnread.Value);
			}
			if (value.LastMessageAt != null)
			{
				writer.WritePropertyName("lastMessageAt");
				writer.WriteString(value.LastMessageAt);
			}
			if (value.ReadOnly != null)
			{
				writer.WritePropertyName("readOnly");
				writer.WriteBoolean(value.ReadOnly.Value);
			}
			writer.WriteEndObject();
		}

		internal static DMMember ReadDMMember(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new DMMember();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DMMember.id");
			if (node.TryGetProperty("leftAt", out member))
				value.LeftAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DMMember.leftAt");
			if (node.TryGetProperty("user", out member))
				value.User = HaivenJsonRead.IsNull(member) ? null : ReadSummary(member, "DMMember.user");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, DMMember value)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.LeftAt != null)
			{
				writer.WritePropertyName("leftAt");
				writer.WriteString(value.LeftAt);
			}
			if (value.User != null)
			{
				writer.WritePropertyName("user");
				RestJson.Write(writer, value.User);
			}
			writer.WriteEndObject();
		}

		internal static DataExportDownloadResponse ReadDataExportDownloadResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new DataExportDownloadResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("expiresAt", out member))
				value.ExpiresAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DataExportDownloadResponse.expiresAt");
			if (node.TryGetProperty("url", out member))
				value.Url = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DataExportDownloadResponse.url");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, DataExportDownloadResponse value)
		{
			writer.WriteStartObject();
			if (value.ExpiresAt != null)
			{
				writer.WritePropertyName("expiresAt");
				writer.WriteString(value.ExpiresAt);
			}
			if (value.Url != null)
			{
				writer.WritePropertyName("url");
				writer.WriteString(value.Url);
			}
			writer.WriteEndObject();
		}

		internal static DataExportResponse ReadDataExportResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new DataExportResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("expiresAt", out member))
				value.ExpiresAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DataExportResponse.expiresAt");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DataExportResponse.id");
			if (node.TryGetProperty("readyAt", out member))
				value.ReadyAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DataExportResponse.readyAt");
			if (node.TryGetProperty("requestedAt", out member))
				value.RequestedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DataExportResponse.requestedAt");
			if (node.TryGetProperty("sizeBytes", out member))
				value.SizeBytes = HaivenJsonRead.NullableInt64(member, "DataExportResponse.sizeBytes");
			if (node.TryGetProperty("status", out member))
				value.Status = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DataExportResponse.status");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, DataExportResponse value)
		{
			writer.WriteStartObject();
			if (value.ExpiresAt != null)
			{
				writer.WritePropertyName("expiresAt");
				writer.WriteString(value.ExpiresAt);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.ReadyAt != null)
			{
				writer.WritePropertyName("readyAt");
				writer.WriteString(value.ReadyAt);
			}
			if (value.RequestedAt != null)
			{
				writer.WritePropertyName("requestedAt");
				writer.WriteString(value.RequestedAt);
			}
			if (value.SizeBytes != null)
			{
				writer.WritePropertyName("sizeBytes");
				writer.WriteNumber(value.SizeBytes.Value);
			}
			if (value.Status != null)
			{
				writer.WritePropertyName("status");
				writer.WriteString(value.Status);
			}
			writer.WriteEndObject();
		}

		internal static DataExportStatusResponse ReadDataExportStatusResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new DataExportStatusResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("downloadable", out member))
				value.Downloadable = HaivenJsonRead.IsNull(member) ? null : ReadDataExportResponse(member, "DataExportStatusResponse.downloadable");
			if (node.TryGetProperty("export", out member))
				value.Export = HaivenJsonRead.IsNull(member) ? null : ReadDataExportResponse(member, "DataExportStatusResponse.export");
			if (node.TryGetProperty("nextAllowedAt", out member))
				value.NextAllowedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DataExportStatusResponse.nextAllowedAt");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, DataExportStatusResponse value)
		{
			writer.WriteStartObject();
			if (value.Downloadable != null)
			{
				writer.WritePropertyName("downloadable");
				RestJson.Write(writer, value.Downloadable);
			}
			if (value.Export != null)
			{
				writer.WritePropertyName("export");
				RestJson.Write(writer, value.Export);
			}
			if (value.NextAllowedAt != null)
			{
				writer.WritePropertyName("nextAllowedAt");
				writer.WriteString(value.NextAllowedAt);
			}
			writer.WriteEndObject();
		}

		internal static DataExportTooSoonErrorResponse ReadDataExportTooSoonErrorResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new DataExportTooSoonErrorResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("code", out member))
				value.Code = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DataExportTooSoonErrorResponse.code");
			if (node.TryGetProperty("message", out member))
				value.Message = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DataExportTooSoonErrorResponse.message");
			if (node.TryGetProperty("nextAllowedAt", out member))
				value.NextAllowedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DataExportTooSoonErrorResponse.nextAllowedAt");
			if (node.TryGetProperty("permission", out member))
				value.Permission = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DataExportTooSoonErrorResponse.permission");
			if (node.TryGetProperty("reason", out member))
				value.Reason = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DataExportTooSoonErrorResponse.reason");
			if (node.TryGetProperty("requestId", out member))
				value.RequestId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DataExportTooSoonErrorResponse.requestId");
			if (node.TryGetProperty("status", out member))
				value.Status = HaivenJsonRead.NullableInt64(member, "DataExportTooSoonErrorResponse.status");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, DataExportTooSoonErrorResponse value)
		{
			writer.WriteStartObject();
			if (value.Code != null)
			{
				writer.WritePropertyName("code");
				writer.WriteString(value.Code);
			}
			if (value.Message != null)
			{
				writer.WritePropertyName("message");
				writer.WriteString(value.Message);
			}
			if (value.NextAllowedAt != null)
			{
				writer.WritePropertyName("nextAllowedAt");
				writer.WriteString(value.NextAllowedAt);
			}
			if (value.Permission != null)
			{
				writer.WritePropertyName("permission");
				writer.WriteString(value.Permission);
			}
			if (value.Reason != null)
			{
				writer.WritePropertyName("reason");
				writer.WriteString(value.Reason);
			}
			if (value.RequestId != null)
			{
				writer.WritePropertyName("requestId");
				writer.WriteString(value.RequestId);
			}
			if (value.Status != null)
			{
				writer.WritePropertyName("status");
				writer.WriteNumber(value.Status.Value);
			}
			writer.WriteEndObject();
		}

		internal static DeclareChatRequest ReadDeclareChatRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new DeclareChatRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("key", out member))
				value.Key = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DeclareChatRequest.key");
			if (node.TryGetProperty("kind", out member))
				value.Kind = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DeclareChatRequest.kind");
			if (node.TryGetProperty("memberUserIds", out member))
				value.MemberUserIds = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<string>(member, "DeclareChatRequest.memberUserIds", (node, path) => HaivenJsonRead.String(node, path));
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, DeclareChatRequest value)
		{
			writer.WriteStartObject();
			if (value.Key != null)
			{
				writer.WritePropertyName("key");
				writer.WriteString(value.Key);
			}
			if (value.Kind != null)
			{
				writer.WritePropertyName("kind");
				writer.WriteString(value.Kind);
			}
			if (value.MemberUserIds != null)
			{
				writer.WritePropertyName("memberUserIds");
				writer.WriteStartArray();
				foreach (var item0 in value.MemberUserIds)
				{
					writer.WriteString(item0);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static DeclareChatResponse ReadDeclareChatResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new DeclareChatResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("chatChannelId", out member))
				value.ChatChannelId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DeclareChatResponse.chatChannelId");
			if (node.TryGetProperty("key", out member))
				value.Key = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DeclareChatResponse.key");
			if (node.TryGetProperty("kind", out member))
				value.Kind = HaivenJsonRead.String(member, "DeclareChatResponse.kind");
			else
				throw HaivenJsonRead.Missing("DeclareChatResponse.kind");
			if (node.TryGetProperty("memberUserIds", out member))
				value.MemberUserIds = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<string>(member, "DeclareChatResponse.memberUserIds", (node, path) => HaivenJsonRead.String(node, path));
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, DeclareChatResponse value)
		{
			writer.WriteStartObject();
			if (value.ChatChannelId != null)
			{
				writer.WritePropertyName("chatChannelId");
				writer.WriteString(value.ChatChannelId);
			}
			if (value.Key != null)
			{
				writer.WritePropertyName("key");
				writer.WriteString(value.Key);
			}
			if (value.Kind != null)
			{
				writer.WritePropertyName("kind");
				writer.WriteString(value.Kind);
			}
			if (value.MemberUserIds != null)
			{
				writer.WritePropertyName("memberUserIds");
				writer.WriteStartArray();
				foreach (var item0 in value.MemberUserIds)
				{
					writer.WriteString(item0);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static Definition ReadDefinition(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new Definition();
			IHaivenJsonNode member;
			if (node.TryGetProperty("description", out member))
				value.Description = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Definition.description");
			if (node.TryGetProperty("permission", out member))
				value.Permission = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Definition.permission");
			if (node.TryGetProperty("scope", out member))
				value.Scope = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Definition.scope");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, Definition value)
		{
			writer.WriteStartObject();
			if (value.Description != null)
			{
				writer.WritePropertyName("description");
				writer.WriteString(value.Description);
			}
			if (value.Permission != null)
			{
				writer.WritePropertyName("permission");
				writer.WriteString(value.Permission);
			}
			if (value.Scope != null)
			{
				writer.WritePropertyName("scope");
				writer.WriteString(value.Scope);
			}
			writer.WriteEndObject();
		}

		internal static DisableAccountResponse ReadDisableAccountResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new DisableAccountResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("deleteAfter", out member))
				value.DeleteAfter = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DisableAccountResponse.deleteAfter");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, DisableAccountResponse value)
		{
			writer.WriteStartObject();
			if (value.DeleteAfter != null)
			{
				writer.WritePropertyName("deleteAfter");
				writer.WriteString(value.DeleteAfter);
			}
			writer.WriteEndObject();
		}

		internal static DisablePreviewResponse ReadDisablePreviewResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new DisablePreviewResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("studios", out member))
				value.Studios = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<StudioOutcome>(member, "DisablePreviewResponse.studios", (node, path) => ReadStudioOutcome(node, path));
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, DisablePreviewResponse value)
		{
			writer.WriteStartObject();
			if (value.Studios != null)
			{
				writer.WritePropertyName("studios");
				writer.WriteStartArray();
				foreach (var item0 in value.Studios)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static DocumentResponse ReadDocumentResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new DocumentResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("publishedAt", out member))
				value.PublishedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DocumentResponse.publishedAt");
			if (node.TryGetProperty("type", out member))
				value.Type = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DocumentResponse.type");
			if (node.TryGetProperty("url", out member))
				value.Url = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DocumentResponse.url");
			if (node.TryGetProperty("version", out member))
				value.Version = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DocumentResponse.version");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, DocumentResponse value)
		{
			writer.WriteStartObject();
			if (value.PublishedAt != null)
			{
				writer.WritePropertyName("publishedAt");
				writer.WriteString(value.PublishedAt);
			}
			if (value.Type != null)
			{
				writer.WritePropertyName("type");
				writer.WriteString(value.Type);
			}
			if (value.Url != null)
			{
				writer.WritePropertyName("url");
				writer.WriteString(value.Url);
			}
			if (value.Version != null)
			{
				writer.WritePropertyName("version");
				writer.WriteString(value.Version);
			}
			writer.WriteEndObject();
		}

		internal static DocumentState ReadDocumentState(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new DocumentState();
			IHaivenJsonNode member;
			if (node.TryGetProperty("accepted", out member))
				value.Accepted = HaivenJsonRead.NullableBoolean(member, "DocumentState.accepted");
			if (node.TryGetProperty("acceptedVersion", out member))
				value.AcceptedVersion = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DocumentState.acceptedVersion");
			if (node.TryGetProperty("currentVersion", out member))
				value.CurrentVersion = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DocumentState.currentVersion");
			if (node.TryGetProperty("url", out member))
				value.Url = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "DocumentState.url");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, DocumentState value)
		{
			writer.WriteStartObject();
			if (value.Accepted != null)
			{
				writer.WritePropertyName("accepted");
				writer.WriteBoolean(value.Accepted.Value);
			}
			if (value.AcceptedVersion != null)
			{
				writer.WritePropertyName("acceptedVersion");
				writer.WriteString(value.AcceptedVersion);
			}
			if (value.CurrentVersion != null)
			{
				writer.WritePropertyName("currentVersion");
				writer.WriteString(value.CurrentVersion);
			}
			if (value.Url != null)
			{
				writer.WritePropertyName("url");
				writer.WriteString(value.Url);
			}
			writer.WriteEndObject();
		}

		internal static EditMessageRequest ReadEditMessageRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new EditMessageRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("content", out member))
				value.Content = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "EditMessageRequest.content");
			if (node.TryGetProperty("messageId", out member))
				value.MessageId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "EditMessageRequest.messageId");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, EditMessageRequest value)
		{
			writer.WriteStartObject();
			if (value.Content != null)
			{
				writer.WritePropertyName("content");
				writer.WriteString(value.Content);
			}
			if (value.MessageId != null)
			{
				writer.WritePropertyName("messageId");
				writer.WriteString(value.MessageId);
			}
			writer.WriteEndObject();
		}

		internal static EmailNotifications ReadEmailNotifications(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new EmailNotifications();
			IHaivenJsonNode member;
			if (node.TryGetProperty("marketing_opt_in", out member))
				value.MarketingOptIn = HaivenJsonRead.NullableBoolean(member, "EmailNotifications.marketing_opt_in");
			if (node.TryGetProperty("security_alerts", out member))
				value.SecurityAlerts = HaivenJsonRead.NullableBoolean(member, "EmailNotifications.security_alerts");
			if (node.TryGetProperty("weekly_active_summary", out member))
				value.WeeklyActiveSummary = HaivenJsonRead.NullableBoolean(member, "EmailNotifications.weekly_active_summary");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, EmailNotifications value)
		{
			writer.WriteStartObject();
			if (value.MarketingOptIn != null)
			{
				writer.WritePropertyName("marketing_opt_in");
				writer.WriteBoolean(value.MarketingOptIn.Value);
			}
			if (value.SecurityAlerts != null)
			{
				writer.WritePropertyName("security_alerts");
				writer.WriteBoolean(value.SecurityAlerts.Value);
			}
			if (value.WeeklyActiveSummary != null)
			{
				writer.WritePropertyName("weekly_active_summary");
				writer.WriteBoolean(value.WeeklyActiveSummary.Value);
			}
			writer.WriteEndObject();
		}

		internal static Emoji ReadEmoji(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new Emoji();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Emoji.id");
			if (node.TryGetProperty("imageUrl", out member))
				value.ImageUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Emoji.imageUrl");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Emoji.name");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, Emoji value)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.ImageUrl != null)
			{
				writer.WritePropertyName("imageUrl");
				writer.WriteString(value.ImageUrl);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			writer.WriteEndObject();
		}

		internal static EnableFeatureRequest ReadEnableFeatureRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new EnableFeatureRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("permission", out member))
				value.Permission = HaivenJsonRead.String(member, "EnableFeatureRequest.permission");
			else
				throw HaivenJsonRead.Missing("EnableFeatureRequest.permission");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, EnableFeatureRequest value)
		{
			writer.WriteStartObject();
			if (value.Permission != null)
			{
				writer.WritePropertyName("permission");
				writer.WriteString(value.Permission);
			}
			writer.WriteEndObject();
		}

		internal static EngineSnapshot ReadEngineSnapshot(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new EngineSnapshot();
			IHaivenJsonNode member;
			if (node.TryGetProperty("adapter", out member))
				value.Adapter = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "EngineSnapshot.adapter");
			if (node.TryGetProperty("category", out member))
				value.Category = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "EngineSnapshot.category");
			if (node.TryGetProperty("confidence", out member))
				value.Confidence = HaivenJsonRead.NullableDouble(member, "EngineSnapshot.confidence");
			if (node.TryGetProperty("matchedIndicators", out member))
				value.MatchedIndicators = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<string>(member, "EngineSnapshot.matchedIndicators", (node, path) => HaivenJsonRead.String(node, path));
			if (node.TryGetProperty("mode", out member))
				value.Mode = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "EngineSnapshot.mode");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "EngineSnapshot.name");
			if (node.TryGetProperty("rationale", out member))
				value.Rationale = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "EngineSnapshot.rationale");
			if (node.TryGetProperty("severity", out member))
				value.Severity = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "EngineSnapshot.severity");
			if (node.TryGetProperty("signalSummary", out member))
				value.SignalSummary = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "EngineSnapshot.signalSummary");
			if (node.TryGetProperty("version", out member))
				value.Version = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "EngineSnapshot.version");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, EngineSnapshot value)
		{
			writer.WriteStartObject();
			if (value.Adapter != null)
			{
				writer.WritePropertyName("adapter");
				writer.WriteString(value.Adapter);
			}
			if (value.Category != null)
			{
				writer.WritePropertyName("category");
				writer.WriteString(value.Category);
			}
			if (value.Confidence != null)
			{
				writer.WritePropertyName("confidence");
				writer.WriteNumber(value.Confidence.Value);
			}
			if (value.MatchedIndicators != null)
			{
				writer.WritePropertyName("matchedIndicators");
				writer.WriteStartArray();
				foreach (var item0 in value.MatchedIndicators)
				{
					writer.WriteString(item0);
				}
				writer.WriteEndArray();
			}
			if (value.Mode != null)
			{
				writer.WritePropertyName("mode");
				writer.WriteString(value.Mode);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.Rationale != null)
			{
				writer.WritePropertyName("rationale");
				writer.WriteString(value.Rationale);
			}
			if (value.Severity != null)
			{
				writer.WritePropertyName("severity");
				writer.WriteString(value.Severity);
			}
			if (value.SignalSummary != null)
			{
				writer.WritePropertyName("signalSummary");
				writer.WriteString(value.SignalSummary);
			}
			if (value.Version != null)
			{
				writer.WritePropertyName("version");
				writer.WriteString(value.Version);
			}
			writer.WriteEndObject();
		}

		internal static EntitlementResponse ReadEntitlementResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new EntitlementResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("code", out member))
				value.Code = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "EntitlementResponse.code");
			if (node.TryGetProperty("founderNumber", out member))
				value.FounderNumber = HaivenJsonRead.NullableInt64(member, "EntitlementResponse.founderNumber");
			if (node.TryGetProperty("kind", out member))
				value.Kind = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "EntitlementResponse.kind");
			if (node.TryGetProperty("source", out member))
				value.Source = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "EntitlementResponse.source");
			if (node.TryGetProperty("state", out member))
				value.State = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "EntitlementResponse.state");
			if (node.TryGetProperty("validFrom", out member))
				value.ValidFrom = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "EntitlementResponse.validFrom");
			if (node.TryGetProperty("validTo", out member))
				value.ValidTo = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "EntitlementResponse.validTo");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, EntitlementResponse value)
		{
			writer.WriteStartObject();
			if (value.Code != null)
			{
				writer.WritePropertyName("code");
				writer.WriteString(value.Code);
			}
			if (value.FounderNumber != null)
			{
				writer.WritePropertyName("founderNumber");
				writer.WriteNumber(value.FounderNumber.Value);
			}
			if (value.Kind != null)
			{
				writer.WritePropertyName("kind");
				writer.WriteString(value.Kind);
			}
			if (value.Source != null)
			{
				writer.WritePropertyName("source");
				writer.WriteString(value.Source);
			}
			if (value.State != null)
			{
				writer.WritePropertyName("state");
				writer.WriteString(value.State);
			}
			if (value.ValidFrom != null)
			{
				writer.WritePropertyName("validFrom");
				writer.WriteString(value.ValidFrom);
			}
			if (value.ValidTo != null)
			{
				writer.WritePropertyName("validTo");
				writer.WriteString(value.ValidTo);
			}
			writer.WriteEndObject();
		}

		internal static EntityInfo ReadEntityInfo(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new EntityInfo();
			IHaivenJsonNode member;
			if (node.TryGetProperty("about", out member))
				value.About = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "EntityInfo.about");
			if (node.TryGetProperty("backgroundImageUrl", out member))
				value.BackgroundImageUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "EntityInfo.backgroundImageUrl");
			if (node.TryGetProperty("createdAt", out member))
				value.CreatedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "EntityInfo.createdAt");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "EntityInfo.id");
			if (node.TryGetProperty("isOfficial", out member))
				value.IsOfficial = HaivenJsonRead.NullableBoolean(member, "EntityInfo.isOfficial");
			if (node.TryGetProperty("memberCount", out member))
				value.MemberCount = HaivenJsonRead.NullableInt64(member, "EntityInfo.memberCount");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "EntityInfo.name");
			if (node.TryGetProperty("profileImageUrl", out member))
				value.ProfileImageUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "EntityInfo.profileImageUrl");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, EntityInfo value)
		{
			writer.WriteStartObject();
			if (value.About != null)
			{
				writer.WritePropertyName("about");
				writer.WriteString(value.About);
			}
			if (value.BackgroundImageUrl != null)
			{
				writer.WritePropertyName("backgroundImageUrl");
				writer.WriteString(value.BackgroundImageUrl);
			}
			if (value.CreatedAt != null)
			{
				writer.WritePropertyName("createdAt");
				writer.WriteString(value.CreatedAt);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.IsOfficial != null)
			{
				writer.WritePropertyName("isOfficial");
				writer.WriteBoolean(value.IsOfficial.Value);
			}
			if (value.MemberCount != null)
			{
				writer.WritePropertyName("memberCount");
				writer.WriteNumber(value.MemberCount.Value);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.ProfileImageUrl != null)
			{
				writer.WritePropertyName("profileImageUrl");
				writer.WriteString(value.ProfileImageUrl);
			}
			writer.WriteEndObject();
		}

		internal static ErrorResponse ReadErrorResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ErrorResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("code", out member))
				value.Code = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ErrorResponse.code");
			if (node.TryGetProperty("message", out member))
				value.Message = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ErrorResponse.message");
			if (node.TryGetProperty("permission", out member))
				value.Permission = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ErrorResponse.permission");
			if (node.TryGetProperty("reason", out member))
				value.Reason = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ErrorResponse.reason");
			if (node.TryGetProperty("requestId", out member))
				value.RequestId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ErrorResponse.requestId");
			if (node.TryGetProperty("status", out member))
				value.Status = HaivenJsonRead.NullableInt64(member, "ErrorResponse.status");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ErrorResponse value)
		{
			writer.WriteStartObject();
			if (value.Code != null)
			{
				writer.WritePropertyName("code");
				writer.WriteString(value.Code);
			}
			if (value.Message != null)
			{
				writer.WritePropertyName("message");
				writer.WriteString(value.Message);
			}
			if (value.Permission != null)
			{
				writer.WritePropertyName("permission");
				writer.WriteString(value.Permission);
			}
			if (value.Reason != null)
			{
				writer.WritePropertyName("reason");
				writer.WriteString(value.Reason);
			}
			if (value.RequestId != null)
			{
				writer.WritePropertyName("requestId");
				writer.WriteString(value.RequestId);
			}
			if (value.Status != null)
			{
				writer.WritePropertyName("status");
				writer.WriteNumber(value.Status.Value);
			}
			writer.WriteEndObject();
		}

		internal static ExchangeHandoffResponse ReadExchangeHandoffResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ExchangeHandoffResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("access_token", out member))
				value.AccessToken = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ExchangeHandoffResponse.access_token");
			if (node.TryGetProperty("chat", out member))
				value.Chat = HaivenJsonRead.IsNull(member) ? null : ReadGameChatBootstrap(member, "ExchangeHandoffResponse.chat");
			if (node.TryGetProperty("expires_in", out member))
				value.ExpiresIn = HaivenJsonRead.NullableInt64(member, "ExchangeHandoffResponse.expires_in");
			if (node.TryGetProperty("token_type", out member))
				value.TokenType = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ExchangeHandoffResponse.token_type");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ExchangeHandoffResponse value)
		{
			writer.WriteStartObject();
			if (value.AccessToken != null)
			{
				writer.WritePropertyName("access_token");
				writer.WriteString(value.AccessToken);
			}
			if (value.Chat != null)
			{
				writer.WritePropertyName("chat");
				RestJson.Write(writer, value.Chat);
			}
			if (value.ExpiresIn != null)
			{
				writer.WritePropertyName("expires_in");
				writer.WriteNumber(value.ExpiresIn.Value);
			}
			if (value.TokenType != null)
			{
				writer.WritePropertyName("token_type");
				writer.WriteString(value.TokenType);
			}
			writer.WriteEndObject();
		}

		internal static ExternalLink ReadExternalLink(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ExternalLink();
			IHaivenJsonNode member;
			if (node.TryGetProperty("label", out member))
				value.Label = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ExternalLink.label");
			if (node.TryGetProperty("link", out member))
				value.Link = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ExternalLink.link");
			if (node.TryGetProperty("type", out member))
				value.Type = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ExternalLink.type");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ExternalLink value)
		{
			writer.WriteStartObject();
			if (value.Label != null)
			{
				writer.WritePropertyName("label");
				writer.WriteString(value.Label);
			}
			if (value.Link != null)
			{
				writer.WritePropertyName("link");
				writer.WriteString(value.Link);
			}
			if (value.Type != null)
			{
				writer.WritePropertyName("type");
				writer.WriteString(value.Type);
			}
			writer.WriteEndObject();
		}

		internal static FacialAgeEstimationOptions ReadFacialAgeEstimationOptions(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new FacialAgeEstimationOptions();
			IHaivenJsonNode member;
			if (node.TryGetProperty("failIfUnder", out member))
				value.FailIfUnder = HaivenJsonRead.NullableInt64(member, "FacialAgeEstimationOptions.failIfUnder");
			if (node.TryGetProperty("passIfOver", out member))
				value.PassIfOver = HaivenJsonRead.NullableInt64(member, "FacialAgeEstimationOptions.passIfOver");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, FacialAgeEstimationOptions value)
		{
			writer.WriteStartObject();
			if (value.FailIfUnder != null)
			{
				writer.WritePropertyName("failIfUnder");
				writer.WriteNumber(value.FailIfUnder.Value);
			}
			if (value.PassIfOver != null)
			{
				writer.WritePropertyName("passIfOver");
				writer.WriteNumber(value.PassIfOver.Value);
			}
			writer.WriteEndObject();
		}

		internal static FacialAgeEstimationRequest ReadFacialAgeEstimationRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new FacialAgeEstimationRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("criteria", out member))
				value.Criteria = HaivenJsonRead.IsNull(member) ? null : ReadVerificationCriteria(member, "FacialAgeEstimationRequest.criteria");
			if (node.TryGetProperty("options", out member))
				value.Options = HaivenJsonRead.IsNull(member) ? null : ReadVerificationOptions(member, "FacialAgeEstimationRequest.options");
			if (node.TryGetProperty("subjectEmail", out member))
				value.SubjectEmail = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FacialAgeEstimationRequest.subjectEmail");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, FacialAgeEstimationRequest value)
		{
			writer.WriteStartObject();
			if (value.Criteria != null)
			{
				writer.WritePropertyName("criteria");
				RestJson.Write(writer, value.Criteria);
			}
			if (value.Options != null)
			{
				writer.WritePropertyName("options");
				RestJson.Write(writer, value.Options);
			}
			if (value.SubjectEmail != null)
			{
				writer.WritePropertyName("subjectEmail");
				writer.WriteString(value.SubjectEmail);
			}
			writer.WriteEndObject();
		}

		internal static FeaturedApp ReadFeaturedApp(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new FeaturedApp();
			IHaivenJsonNode member;
			if (node.TryGetProperty("art", out member))
				value.Art = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FeaturedApp.art");
			if (node.TryGetProperty("featured", out member))
				value.Featured = HaivenJsonRead.NullableBoolean(member, "FeaturedApp.featured");
			if (node.TryGetProperty("heroImage", out member))
				value.HeroImage = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FeaturedApp.heroImage");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FeaturedApp.id");
			if (node.TryGetProperty("isEarlyAccess", out member))
				value.IsEarlyAccess = HaivenJsonRead.NullableBoolean(member, "FeaturedApp.isEarlyAccess");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FeaturedApp.name");
			if (node.TryGetProperty("publishedAt", out member))
				value.PublishedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FeaturedApp.publishedAt");
			if (node.TryGetProperty("releaseDate", out member))
				value.ReleaseDate = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FeaturedApp.releaseDate");
			if (node.TryGetProperty("releaseKind", out member))
				value.ReleaseKind = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FeaturedApp.releaseKind");
			if (node.TryGetProperty("shortDescription", out member))
				value.ShortDescription = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FeaturedApp.shortDescription");
			if (node.TryGetProperty("tags", out member))
				value.Tags = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<Tag>(member, "FeaturedApp.tags", (node, path) => ReadTag(node, path));
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, FeaturedApp value)
		{
			writer.WriteStartObject();
			if (value.Art != null)
			{
				writer.WritePropertyName("art");
				writer.WriteString(value.Art);
			}
			if (value.Featured != null)
			{
				writer.WritePropertyName("featured");
				writer.WriteBoolean(value.Featured.Value);
			}
			if (value.HeroImage != null)
			{
				writer.WritePropertyName("heroImage");
				writer.WriteString(value.HeroImage);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.IsEarlyAccess != null)
			{
				writer.WritePropertyName("isEarlyAccess");
				writer.WriteBoolean(value.IsEarlyAccess.Value);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.PublishedAt != null)
			{
				writer.WritePropertyName("publishedAt");
				writer.WriteString(value.PublishedAt);
			}
			if (value.ReleaseDate != null)
			{
				writer.WritePropertyName("releaseDate");
				writer.WriteString(value.ReleaseDate);
			}
			if (value.ReleaseKind != null)
			{
				writer.WritePropertyName("releaseKind");
				writer.WriteString(value.ReleaseKind);
			}
			if (value.ShortDescription != null)
			{
				writer.WritePropertyName("shortDescription");
				writer.WriteString(value.ShortDescription);
			}
			if (value.Tags != null)
			{
				writer.WritePropertyName("tags");
				writer.WriteStartArray();
				foreach (var item0 in value.Tags)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static FederatedResultRequest ReadFederatedResultRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new FederatedResultRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("code", out member))
				value.Code = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FederatedResultRequest.code");
			if (node.TryGetProperty("verifier", out member))
				value.Verifier = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FederatedResultRequest.verifier");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, FederatedResultRequest value)
		{
			writer.WriteStartObject();
			if (value.Code != null)
			{
				writer.WritePropertyName("code");
				writer.WriteString(value.Code);
			}
			if (value.Verifier != null)
			{
				writer.WritePropertyName("verifier");
				writer.WriteString(value.Verifier);
			}
			writer.WriteEndObject();
		}

		internal static FederatedResultResponse ReadFederatedResultResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new FederatedResultResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("accessToken", out member))
				value.AccessToken = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FederatedResultResponse.accessToken");
			if (node.TryGetProperty("continuationToken", out member))
				value.ContinuationToken = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FederatedResultResponse.continuationToken");
			if (node.TryGetProperty("email", out member))
				value.Email = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FederatedResultResponse.email");
			if (node.TryGetProperty("outcome", out member))
				value.Outcome = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FederatedResultResponse.outcome");
			if (node.TryGetProperty("provider", out member))
				value.Provider = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FederatedResultResponse.provider");
			if (node.TryGetProperty("refreshToken", out member))
				value.RefreshToken = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FederatedResultResponse.refreshToken");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, FederatedResultResponse value)
		{
			writer.WriteStartObject();
			if (value.AccessToken != null)
			{
				writer.WritePropertyName("accessToken");
				writer.WriteString(value.AccessToken);
			}
			if (value.ContinuationToken != null)
			{
				writer.WritePropertyName("continuationToken");
				writer.WriteString(value.ContinuationToken);
			}
			if (value.Email != null)
			{
				writer.WritePropertyName("email");
				writer.WriteString(value.Email);
			}
			if (value.Outcome != null)
			{
				writer.WritePropertyName("outcome");
				writer.WriteString(value.Outcome);
			}
			if (value.Provider != null)
			{
				writer.WritePropertyName("provider");
				writer.WriteString(value.Provider);
			}
			if (value.RefreshToken != null)
			{
				writer.WritePropertyName("refreshToken");
				writer.WriteString(value.RefreshToken);
			}
			writer.WriteEndObject();
		}

		internal static FeedbackRequest ReadFeedbackRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new FeedbackRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("label", out member))
				value.Label = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FeedbackRequest.label");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, FeedbackRequest value)
		{
			writer.WriteStartObject();
			if (value.Label != null)
			{
				writer.WritePropertyName("label");
				writer.WriteString(value.Label);
			}
			writer.WriteEndObject();
		}

		internal static FeedbackResult ReadFeedbackResult(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new FeedbackResult();
			IHaivenJsonNode member;
			if (node.TryGetProperty("label", out member))
				value.Label = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FeedbackResult.label");
			if (node.TryGetProperty("runId", out member))
				value.RunId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FeedbackResult.runId");
			if (node.TryGetProperty("saved", out member))
				value.Saved = HaivenJsonRead.NullableBoolean(member, "FeedbackResult.saved");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, FeedbackResult value)
		{
			writer.WriteStartObject();
			if (value.Label != null)
			{
				writer.WritePropertyName("label");
				writer.WriteString(value.Label);
			}
			if (value.RunId != null)
			{
				writer.WritePropertyName("runId");
				writer.WriteString(value.RunId);
			}
			if (value.Saved != null)
			{
				writer.WritePropertyName("saved");
				writer.WriteBoolean(value.Saved.Value);
			}
			writer.WriteEndObject();
		}

		internal static FeedbackScreenshot ReadFeedbackScreenshot(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new FeedbackScreenshot();
			IHaivenJsonNode member;
			if (node.TryGetProperty("fileName", out member))
				value.FileName = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FeedbackScreenshot.fileName");
			if (node.TryGetProperty("rawContent", out member))
				value.RawContent = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FeedbackScreenshot.rawContent");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, FeedbackScreenshot value)
		{
			writer.WriteStartObject();
			if (value.FileName != null)
			{
				writer.WritePropertyName("fileName");
				writer.WriteString(value.FileName);
			}
			if (value.RawContent != null)
			{
				writer.WritePropertyName("rawContent");
				writer.WriteString(value.RawContent);
			}
			writer.WriteEndObject();
		}

		internal static FetchMessagesResponse ReadFetchMessagesResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new FetchMessagesResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("count", out member))
				value.Count = HaivenJsonRead.NullableInt64(member, "FetchMessagesResponse.count");
			if (node.TryGetProperty("messages", out member))
				value.Messages = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<MessageResponse>(member, "FetchMessagesResponse.messages", (node, path) => ReadMessageResponse(node, path));
			if (node.TryGetProperty("nextCursor", out member))
				value.NextCursor = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FetchMessagesResponse.nextCursor");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, FetchMessagesResponse value)
		{
			writer.WriteStartObject();
			if (value.Count != null)
			{
				writer.WritePropertyName("count");
				writer.WriteNumber(value.Count.Value);
			}
			if (value.Messages != null)
			{
				writer.WritePropertyName("messages");
				writer.WriteStartArray();
				foreach (var item0 in value.Messages)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.NextCursor != null)
			{
				writer.WritePropertyName("nextCursor");
				writer.WriteString(value.NextCursor);
			}
			writer.WriteEndObject();
		}

		internal static ForgotPasswordRequest ReadForgotPasswordRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ForgotPasswordRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("username", out member))
				value.Username = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ForgotPasswordRequest.username");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ForgotPasswordRequest value)
		{
			writer.WriteStartObject();
			if (value.Username != null)
			{
				writer.WritePropertyName("username");
				writer.WriteString(value.Username);
			}
			writer.WriteEndObject();
		}

		internal static FriendListing ReadFriendListing(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new FriendListing();
			IHaivenJsonNode member;
			if (node.TryGetProperty("avatarFrame", out member))
				value.AvatarFrame = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FriendListing.avatarFrame");
			if (node.TryGetProperty("createdAt", out member))
				value.CreatedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FriendListing.createdAt");
			if (node.TryGetProperty("displayName", out member))
				value.DisplayName = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FriendListing.displayName");
			if (node.TryGetProperty("favorite", out member))
				value.Favorite = HaivenJsonRead.NullableBoolean(member, "FriendListing.favorite");
			if (node.TryGetProperty("friendId", out member))
				value.FriendId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FriendListing.friendId");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FriendListing.id");
			if (node.TryGetProperty("lastSeenAt", out member))
				value.LastSeenAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FriendListing.lastSeenAt");
			if (node.TryGetProperty("presence", out member))
				value.Presence = HaivenJsonRead.IsNull(member) ? null : ReadPresenceMessage(member, "FriendListing.presence");
			if (node.TryGetProperty("profileImageUrl", out member))
				value.ProfileImageUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FriendListing.profileImageUrl");
			if (node.TryGetProperty("sortOrder", out member))
				value.SortOrder = HaivenJsonRead.NullableInt64(member, "FriendListing.sortOrder");
			if (node.TryGetProperty("username", out member))
				value.Username = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FriendListing.username");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, FriendListing value)
		{
			writer.WriteStartObject();
			if (value.AvatarFrame != null)
			{
				writer.WritePropertyName("avatarFrame");
				writer.WriteString(value.AvatarFrame);
			}
			if (value.CreatedAt != null)
			{
				writer.WritePropertyName("createdAt");
				writer.WriteString(value.CreatedAt);
			}
			if (value.DisplayName != null)
			{
				writer.WritePropertyName("displayName");
				writer.WriteString(value.DisplayName);
			}
			if (value.Favorite != null)
			{
				writer.WritePropertyName("favorite");
				writer.WriteBoolean(value.Favorite.Value);
			}
			if (value.FriendId != null)
			{
				writer.WritePropertyName("friendId");
				writer.WriteString(value.FriendId);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.LastSeenAt != null)
			{
				writer.WritePropertyName("lastSeenAt");
				writer.WriteString(value.LastSeenAt);
			}
			if (value.Presence != null)
			{
				writer.WritePropertyName("presence");
				RestJson.Write(writer, value.Presence);
			}
			if (value.ProfileImageUrl != null)
			{
				writer.WritePropertyName("profileImageUrl");
				writer.WriteString(value.ProfileImageUrl);
			}
			if (value.SortOrder != null)
			{
				writer.WritePropertyName("sortOrder");
				writer.WriteNumber(value.SortOrder.Value);
			}
			if (value.Username != null)
			{
				writer.WritePropertyName("username");
				writer.WriteString(value.Username);
			}
			writer.WriteEndObject();
		}

		internal static FriendOptions ReadFriendOptions(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new FriendOptions();
			IHaivenJsonNode member;
			if (node.TryGetProperty("favorite", out member))
				value.Favorite = HaivenJsonRead.NullableBoolean(member, "FriendOptions.favorite");
			if (node.TryGetProperty("sortOrder", out member))
				value.SortOrder = HaivenJsonRead.NullableInt64(member, "FriendOptions.sortOrder");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, FriendOptions value)
		{
			writer.WriteStartObject();
			if (value.Favorite != null)
			{
				writer.WritePropertyName("favorite");
				writer.WriteBoolean(value.Favorite.Value);
			}
			if (value.SortOrder != null)
			{
				writer.WritePropertyName("sortOrder");
				writer.WriteNumber(value.SortOrder.Value);
			}
			writer.WriteEndObject();
		}

		internal static FriendRequest ReadFriendRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new FriendRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("avatarFrame", out member))
				value.AvatarFrame = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FriendRequest.avatarFrame");
			if (node.TryGetProperty("createdAt", out member))
				value.CreatedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FriendRequest.createdAt");
			if (node.TryGetProperty("displayName", out member))
				value.DisplayName = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FriendRequest.displayName");
			if (node.TryGetProperty("friendId", out member))
				value.FriendId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FriendRequest.friendId");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FriendRequest.id");
			if (node.TryGetProperty("profileImageUrl", out member))
				value.ProfileImageUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FriendRequest.profileImageUrl");
			if (node.TryGetProperty("username", out member))
				value.Username = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "FriendRequest.username");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, FriendRequest value)
		{
			writer.WriteStartObject();
			if (value.AvatarFrame != null)
			{
				writer.WritePropertyName("avatarFrame");
				writer.WriteString(value.AvatarFrame);
			}
			if (value.CreatedAt != null)
			{
				writer.WritePropertyName("createdAt");
				writer.WriteString(value.CreatedAt);
			}
			if (value.DisplayName != null)
			{
				writer.WritePropertyName("displayName");
				writer.WriteString(value.DisplayName);
			}
			if (value.FriendId != null)
			{
				writer.WritePropertyName("friendId");
				writer.WriteString(value.FriendId);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.ProfileImageUrl != null)
			{
				writer.WritePropertyName("profileImageUrl");
				writer.WriteString(value.ProfileImageUrl);
			}
			if (value.Username != null)
			{
				writer.WritePropertyName("username");
				writer.WriteString(value.Username);
			}
			writer.WriteEndObject();
		}

		internal static GameAccessResponse ReadGameAccessResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new GameAccessResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("access", out member))
				value.Access = HaivenJsonRead.NullableBoolean(member, "GameAccessResponse.access");
			if (node.TryGetProperty("basis", out member))
				value.Basis = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GameAccessResponse.basis");
			if (node.TryGetProperty("permanent", out member))
				value.Permanent = HaivenJsonRead.NullableBoolean(member, "GameAccessResponse.permanent");
			if (node.TryGetProperty("refundHold", out member))
				value.RefundHold = HaivenJsonRead.NullableBoolean(member, "GameAccessResponse.refundHold");
			if (node.TryGetProperty("validTo", out member))
				value.ValidTo = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GameAccessResponse.validTo");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, GameAccessResponse value)
		{
			writer.WriteStartObject();
			if (value.Access != null)
			{
				writer.WritePropertyName("access");
				writer.WriteBoolean(value.Access.Value);
			}
			if (value.Basis != null)
			{
				writer.WritePropertyName("basis");
				writer.WriteString(value.Basis);
			}
			if (value.Permanent != null)
			{
				writer.WritePropertyName("permanent");
				writer.WriteBoolean(value.Permanent.Value);
			}
			if (value.RefundHold != null)
			{
				writer.WritePropertyName("refundHold");
				writer.WriteBoolean(value.RefundHold.Value);
			}
			if (value.ValidTo != null)
			{
				writer.WritePropertyName("validTo");
				writer.WriteString(value.ValidTo);
			}
			writer.WriteEndObject();
		}

		internal static GameChatBootstrap ReadGameChatBootstrap(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new GameChatBootstrap();
			IHaivenJsonNode member;
			if (node.TryGetProperty("channels", out member))
				value.Channels = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<GameChatChannel>(member, "GameChatBootstrap.channels", (node, path) => ReadGameChatChannel(node, path));
			if (node.TryGetProperty("communityId", out member))
				value.CommunityId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GameChatBootstrap.communityId");
			if (node.TryGetProperty("defaultChannelId", out member))
				value.DefaultChannelId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GameChatBootstrap.defaultChannelId");
			if (node.TryGetProperty("state", out member))
				value.State = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GameChatBootstrap.state");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, GameChatBootstrap value)
		{
			writer.WriteStartObject();
			if (value.Channels != null)
			{
				writer.WritePropertyName("channels");
				writer.WriteStartArray();
				foreach (var item0 in value.Channels)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.CommunityId != null)
			{
				writer.WritePropertyName("communityId");
				writer.WriteString(value.CommunityId);
			}
			if (value.DefaultChannelId != null)
			{
				writer.WritePropertyName("defaultChannelId");
				writer.WriteString(value.DefaultChannelId);
			}
			if (value.State != null)
			{
				writer.WritePropertyName("state");
				writer.WriteString(value.State);
			}
			writer.WriteEndObject();
		}

		internal static GameChatChannel ReadGameChatChannel(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new GameChatChannel();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GameChatChannel.id");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GameChatChannel.name");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, GameChatChannel value)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			writer.WriteEndObject();
		}

		internal static GameCredentialResponse ReadGameCredentialResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new GameCredentialResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("appId", out member))
				value.AppId = HaivenJsonRead.NullableInt64(member, "GameCredentialResponse.appId");
			if (node.TryGetProperty("credentialId", out member))
				value.CredentialId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GameCredentialResponse.credentialId");
			if (node.TryGetProperty("expiresAt", out member))
				value.ExpiresAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GameCredentialResponse.expiresAt");
			if (node.TryGetProperty("gameTitle", out member))
				value.GameTitle = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GameCredentialResponse.gameTitle");
			if (node.TryGetProperty("integrationId", out member))
				value.IntegrationId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GameCredentialResponse.integrationId");
			if (node.TryGetProperty("issuedAt", out member))
				value.IssuedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GameCredentialResponse.issuedAt");
			if (node.TryGetProperty("revokedAt", out member))
				value.RevokedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GameCredentialResponse.revokedAt");
			if (node.TryGetProperty("signedOutAt", out member))
				value.SignedOutAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GameCredentialResponse.signedOutAt");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, GameCredentialResponse value)
		{
			writer.WriteStartObject();
			if (value.AppId != null)
			{
				writer.WritePropertyName("appId");
				writer.WriteNumber(value.AppId.Value);
			}
			if (value.CredentialId != null)
			{
				writer.WritePropertyName("credentialId");
				writer.WriteString(value.CredentialId);
			}
			if (value.ExpiresAt != null)
			{
				writer.WritePropertyName("expiresAt");
				writer.WriteString(value.ExpiresAt);
			}
			if (value.GameTitle != null)
			{
				writer.WritePropertyName("gameTitle");
				writer.WriteString(value.GameTitle);
			}
			if (value.IntegrationId != null)
			{
				writer.WritePropertyName("integrationId");
				writer.WriteString(value.IntegrationId);
			}
			if (value.IssuedAt != null)
			{
				writer.WritePropertyName("issuedAt");
				writer.WriteString(value.IssuedAt);
			}
			if (value.RevokedAt != null)
			{
				writer.WritePropertyName("revokedAt");
				writer.WriteString(value.RevokedAt);
			}
			if (value.SignedOutAt != null)
			{
				writer.WritePropertyName("signedOutAt");
				writer.WriteString(value.SignedOutAt);
			}
			writer.WriteEndObject();
		}

		internal static GameCredentialsResponse ReadGameCredentialsResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new GameCredentialsResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("items", out member))
				value.Items = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<GameCredentialResponse>(member, "GameCredentialsResponse.items", (node, path) => ReadGameCredentialResponse(node, path));
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, GameCredentialsResponse value)
		{
			writer.WriteStartObject();
			if (value.Items != null)
			{
				writer.WritePropertyName("items");
				writer.WriteStartArray();
				foreach (var item0 in value.Items)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static GenerateOTPResponse ReadGenerateOTPResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new GenerateOTPResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("expiresAt", out member))
				value.ExpiresAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GenerateOTPResponse.expiresAt");
			if (node.TryGetProperty("otp", out member))
				value.Otp = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GenerateOTPResponse.otp");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, GenerateOTPResponse value)
		{
			writer.WriteStartObject();
			if (value.ExpiresAt != null)
			{
				writer.WritePropertyName("expiresAt");
				writer.WriteString(value.ExpiresAt);
			}
			if (value.Otp != null)
			{
				writer.WritePropertyName("otp");
				writer.WriteString(value.Otp);
			}
			writer.WriteEndObject();
		}

		internal static GlobalChat ReadGlobalChat(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new GlobalChat();
			IHaivenJsonNode member;
			if (node.TryGetProperty("chatChannelId", out member))
				value.ChatChannelId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GlobalChat.chatChannelId");
			if (node.TryGetProperty("key", out member))
				value.Key = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GlobalChat.key");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, GlobalChat value)
		{
			writer.WriteStartObject();
			if (value.ChatChannelId != null)
			{
				writer.WritePropertyName("chatChannelId");
				writer.WriteString(value.ChatChannelId);
			}
			if (value.Key != null)
			{
				writer.WritePropertyName("key");
				writer.WriteString(value.Key);
			}
			writer.WriteEndObject();
		}

		internal static GrantItemResponse ReadGrantItemResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new GrantItemResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("eventId", out member))
				value.EventId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GrantItemResponse.eventId");
			if (node.TryGetProperty("itemRef", out member))
				value.ItemRef = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GrantItemResponse.itemRef");
			if (node.TryGetProperty("quantity", out member))
				value.Quantity = HaivenJsonRead.NullableInt64(member, "GrantItemResponse.quantity");
			if (node.TryGetProperty("revision", out member))
				value.Revision = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GrantItemResponse.revision");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, GrantItemResponse value)
		{
			writer.WriteStartObject();
			if (value.EventId != null)
			{
				writer.WritePropertyName("eventId");
				writer.WriteString(value.EventId);
			}
			if (value.ItemRef != null)
			{
				writer.WritePropertyName("itemRef");
				writer.WriteString(value.ItemRef);
			}
			if (value.Quantity != null)
			{
				writer.WritePropertyName("quantity");
				writer.WriteNumber(value.Quantity.Value);
			}
			if (value.Revision != null)
			{
				writer.WritePropertyName("revision");
				writer.WriteString(value.Revision);
			}
			writer.WriteEndObject();
		}

		internal static GroupResponse ReadGroupResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new GroupResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("color", out member))
				value.Color = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GroupResponse.color");
			if (node.TryGetProperty("communityId", out member))
				value.CommunityId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GroupResponse.communityId");
			if (node.TryGetProperty("createdAt", out member))
				value.CreatedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GroupResponse.createdAt");
			if (node.TryGetProperty("icon", out member))
				value.Icon = HaivenJsonRead.IsNull(member) ? null : ReadEmoji(member, "GroupResponse.icon");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GroupResponse.id");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GroupResponse.name");
			if (node.TryGetProperty("updatedAt", out member))
				value.UpdatedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "GroupResponse.updatedAt");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, GroupResponse value)
		{
			writer.WriteStartObject();
			if (value.Color != null)
			{
				writer.WritePropertyName("color");
				writer.WriteString(value.Color);
			}
			if (value.CommunityId != null)
			{
				writer.WritePropertyName("communityId");
				writer.WriteString(value.CommunityId);
			}
			if (value.CreatedAt != null)
			{
				writer.WritePropertyName("createdAt");
				writer.WriteString(value.CreatedAt);
			}
			if (value.Icon != null)
			{
				writer.WritePropertyName("icon");
				RestJson.Write(writer, value.Icon);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.UpdatedAt != null)
			{
				writer.WritePropertyName("updatedAt");
				writer.WriteString(value.UpdatedAt);
			}
			writer.WriteEndObject();
		}

		internal static HandoffCredential ReadHandoffCredential(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new HandoffCredential();
			IHaivenJsonNode member;
			if (node.TryGetProperty("accessToken", out member))
				value.AccessToken = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "HandoffCredential.accessToken");
			if (node.TryGetProperty("chat", out member))
				value.Chat = HaivenJsonRead.IsNull(member) ? null : ReadGameChatBootstrap(member, "HandoffCredential.chat");
			if (node.TryGetProperty("expiresAt", out member))
				value.ExpiresAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "HandoffCredential.expiresAt");
			if (node.TryGetProperty("tokenType", out member))
				value.TokenType = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "HandoffCredential.tokenType");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, HandoffCredential value)
		{
			writer.WriteStartObject();
			if (value.AccessToken != null)
			{
				writer.WritePropertyName("accessToken");
				writer.WriteString(value.AccessToken);
			}
			if (value.Chat != null)
			{
				writer.WritePropertyName("chat");
				RestJson.Write(writer, value.Chat);
			}
			if (value.ExpiresAt != null)
			{
				writer.WritePropertyName("expiresAt");
				writer.WriteString(value.ExpiresAt);
			}
			if (value.TokenType != null)
			{
				writer.WritePropertyName("tokenType");
				writer.WriteString(value.TokenType);
			}
			writer.WriteEndObject();
		}

		internal static HandoffEntry ReadHandoffEntry(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new HandoffEntry();
			IHaivenJsonNode member;
			if (node.TryGetProperty("completion", out member))
				value.Completion = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "HandoffEntry.completion");
			if (node.TryGetProperty("displayName", out member))
				value.DisplayName = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "HandoffEntry.displayName");
			if (node.TryGetProperty("environmentId", out member))
				value.EnvironmentId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "HandoffEntry.environmentId");
			if (node.TryGetProperty("instructions", out member))
				value.Instructions = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "HandoffEntry.instructions");
			if (node.TryGetProperty("instructionsId", out member))
				value.InstructionsId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "HandoffEntry.instructionsId");
			if (node.TryGetProperty("integrationId", out member))
				value.IntegrationId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "HandoffEntry.integrationId");
			if (node.TryGetProperty("redirectUri", out member))
				value.RedirectUri = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "HandoffEntry.redirectUri");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, HandoffEntry value)
		{
			writer.WriteStartObject();
			if (value.Completion != null)
			{
				writer.WritePropertyName("completion");
				writer.WriteString(value.Completion);
			}
			if (value.DisplayName != null)
			{
				writer.WritePropertyName("displayName");
				writer.WriteString(value.DisplayName);
			}
			if (value.EnvironmentId != null)
			{
				writer.WritePropertyName("environmentId");
				writer.WriteString(value.EnvironmentId);
			}
			if (value.Instructions != null)
			{
				writer.WritePropertyName("instructions");
				writer.WriteString(value.Instructions);
			}
			if (value.InstructionsId != null)
			{
				writer.WritePropertyName("instructionsId");
				writer.WriteString(value.InstructionsId);
			}
			if (value.IntegrationId != null)
			{
				writer.WritePropertyName("integrationId");
				writer.WriteString(value.IntegrationId);
			}
			if (value.RedirectUri != null)
			{
				writer.WritePropertyName("redirectUri");
				writer.WriteString(value.RedirectUri);
			}
			writer.WriteEndObject();
		}

		internal static IDVerificationRequest ReadIDVerificationRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new IDVerificationRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("criteria", out member))
				value.Criteria = HaivenJsonRead.IsNull(member) ? null : ReadVerificationCriteria(member, "IDVerificationRequest.criteria");
			if (node.TryGetProperty("options", out member))
				value.Options = HaivenJsonRead.IsNull(member) ? null : ReadVerificationOptions(member, "IDVerificationRequest.options");
			if (node.TryGetProperty("subjectEmail", out member))
				value.SubjectEmail = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "IDVerificationRequest.subjectEmail");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, IDVerificationRequest value)
		{
			writer.WriteStartObject();
			if (value.Criteria != null)
			{
				writer.WritePropertyName("criteria");
				RestJson.Write(writer, value.Criteria);
			}
			if (value.Options != null)
			{
				writer.WritePropertyName("options");
				RestJson.Write(writer, value.Options);
			}
			if (value.SubjectEmail != null)
			{
				writer.WritePropertyName("subjectEmail");
				writer.WriteString(value.SubjectEmail);
			}
			writer.WriteEndObject();
		}

		internal static IngestAnalyticsRequest ReadIngestAnalyticsRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new IngestAnalyticsRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("context", out member))
				value.Context = HaivenJsonRead.IsNull(member) ? null : ReadAnalyticsContext(member, "IngestAnalyticsRequest.context");
			if (node.TryGetProperty("events", out member))
				value.Events = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<AnalyticsEvent>(member, "IngestAnalyticsRequest.events", (node, path) => ReadAnalyticsEvent(node, path));
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, IngestAnalyticsRequest value)
		{
			writer.WriteStartObject();
			if (value.Context != null)
			{
				writer.WritePropertyName("context");
				RestJson.Write(writer, value.Context);
			}
			if (value.Events != null)
			{
				writer.WritePropertyName("events");
				writer.WriteStartArray();
				foreach (var item0 in value.Events)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static IngestAnalyticsResponse ReadIngestAnalyticsResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new IngestAnalyticsResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("accepted", out member))
				value.Accepted = HaivenJsonRead.NullableInt64(member, "IngestAnalyticsResponse.accepted");
			if (node.TryGetProperty("duplicate", out member))
				value.Duplicate = HaivenJsonRead.NullableInt64(member, "IngestAnalyticsResponse.duplicate");
			if (node.TryGetProperty("rejected", out member))
				value.Rejected = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<AnalyticsRejection>(member, "IngestAnalyticsResponse.rejected", (node, path) => ReadAnalyticsRejection(node, path));
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, IngestAnalyticsResponse value)
		{
			writer.WriteStartObject();
			if (value.Accepted != null)
			{
				writer.WritePropertyName("accepted");
				writer.WriteNumber(value.Accepted.Value);
			}
			if (value.Duplicate != null)
			{
				writer.WritePropertyName("duplicate");
				writer.WriteNumber(value.Duplicate.Value);
			}
			if (value.Rejected != null)
			{
				writer.WritePropertyName("rejected");
				writer.WriteStartArray();
				foreach (var item0 in value.Rejected)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static Interests ReadInterests(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new Interests();
			IHaivenJsonNode member;
			if (node.TryGetProperty("community", out member))
				value.Community = HaivenJsonRead.NullableBoolean(member, "Interests.community");
			if (node.TryGetProperty("develop", out member))
				value.Develop = HaivenJsonRead.NullableBoolean(member, "Interests.develop");
			if (node.TryGetProperty("influence", out member))
				value.Influence = HaivenJsonRead.NullableBoolean(member, "Interests.influence");
			if (node.TryGetProperty("play", out member))
				value.Play = HaivenJsonRead.NullableBoolean(member, "Interests.play");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, Interests value)
		{
			writer.WriteStartObject();
			if (value.Community != null)
			{
				writer.WritePropertyName("community");
				writer.WriteBoolean(value.Community.Value);
			}
			if (value.Develop != null)
			{
				writer.WritePropertyName("develop");
				writer.WriteBoolean(value.Develop.Value);
			}
			if (value.Influence != null)
			{
				writer.WritePropertyName("influence");
				writer.WriteBoolean(value.Influence.Value);
			}
			if (value.Play != null)
			{
				writer.WritePropertyName("play");
				writer.WriteBoolean(value.Play.Value);
			}
			writer.WriteEndObject();
		}

		internal static InventoryItemResponse ReadInventoryItemResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new InventoryItemResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("appId", out member))
				value.AppId = HaivenJsonRead.NullableInt64(member, "InventoryItemResponse.appId");
			if (node.TryGetProperty("consumable", out member))
				value.Consumable = HaivenJsonRead.NullableBoolean(member, "InventoryItemResponse.consumable");
			if (node.TryGetProperty("consumeAccess", out member))
				value.ConsumeAccess = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "InventoryItemResponse.consumeAccess");
			if (node.TryGetProperty("kind", out member))
				value.Kind = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "InventoryItemResponse.kind");
			if (node.TryGetProperty("quantity", out member))
				value.Quantity = HaivenJsonRead.NullableInt64(member, "InventoryItemResponse.quantity");
			if (node.TryGetProperty("ref", out member))
				value.Ref = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "InventoryItemResponse.ref");
			if (node.TryGetProperty("source", out member))
				value.Source = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "InventoryItemResponse.source");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, InventoryItemResponse value)
		{
			writer.WriteStartObject();
			if (value.AppId != null)
			{
				writer.WritePropertyName("appId");
				writer.WriteNumber(value.AppId.Value);
			}
			if (value.Consumable != null)
			{
				writer.WritePropertyName("consumable");
				writer.WriteBoolean(value.Consumable.Value);
			}
			if (value.ConsumeAccess != null)
			{
				writer.WritePropertyName("consumeAccess");
				writer.WriteString(value.ConsumeAccess);
			}
			if (value.Kind != null)
			{
				writer.WritePropertyName("kind");
				writer.WriteString(value.Kind);
			}
			if (value.Quantity != null)
			{
				writer.WritePropertyName("quantity");
				writer.WriteNumber(value.Quantity.Value);
			}
			if (value.Ref != null)
			{
				writer.WritePropertyName("ref");
				writer.WriteString(value.Ref);
			}
			if (value.Source != null)
			{
				writer.WritePropertyName("source");
				writer.WriteString(value.Source);
			}
			writer.WriteEndObject();
		}

		internal static InventoryResponse ReadInventoryResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new InventoryResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("items", out member))
				value.Items = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<InventoryItemResponse>(member, "InventoryResponse.items", (node, path) => ReadInventoryItemResponse(node, path));
			if (node.TryGetProperty("revision", out member))
				value.Revision = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "InventoryResponse.revision");
			if (node.TryGetProperty("snapshot", out member))
				value.Snapshot = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "InventoryResponse.snapshot");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, InventoryResponse value)
		{
			writer.WriteStartObject();
			if (value.Items != null)
			{
				writer.WritePropertyName("items");
				writer.WriteStartArray();
				foreach (var item0 in value.Items)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.Revision != null)
			{
				writer.WritePropertyName("revision");
				writer.WriteString(value.Revision);
			}
			if (value.Snapshot != null)
			{
				writer.WritePropertyName("snapshot");
				writer.WriteString(value.Snapshot);
			}
			writer.WriteEndObject();
		}

		internal static InviteRequest ReadInviteRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new InviteRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("userId", out member))
				value.UserId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "InviteRequest.userId");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, InviteRequest value)
		{
			writer.WriteStartObject();
			if (value.UserId != null)
			{
				writer.WritePropertyName("userId");
				writer.WriteString(value.UserId);
			}
			writer.WriteEndObject();
		}

		internal static InviteResponse ReadInviteResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new InviteResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("assignedRoles", out member))
				value.AssignedRoles = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<string>(member, "InviteResponse.assignedRoles", (node, path) => HaivenJsonRead.String(node, path));
			if (node.TryGetProperty("code", out member))
				value.Code = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "InviteResponse.code");
			if (node.TryGetProperty("community", out member))
				value.Community = HaivenJsonRead.IsNull(member) ? null : ReadEntityInfo(member, "InviteResponse.community");
			if (node.TryGetProperty("createdAt", out member))
				value.CreatedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "InviteResponse.createdAt");
			if (node.TryGetProperty("createdBy", out member))
				value.CreatedBy = HaivenJsonRead.IsNull(member) ? null : ReadUserInfo(member, "InviteResponse.createdBy");
			if (node.TryGetProperty("expiresAt", out member))
				value.ExpiresAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "InviteResponse.expiresAt");
			if (node.TryGetProperty("issuedByPlatform", out member))
				value.IssuedByPlatform = HaivenJsonRead.NullableBoolean(member, "InviteResponse.issuedByPlatform");
			if (node.TryGetProperty("studio", out member))
				value.Studio = HaivenJsonRead.IsNull(member) ? null : ReadEntityInfo(member, "InviteResponse.studio");
			if (node.TryGetProperty("target", out member))
				value.Target = HaivenJsonRead.IsNull(member) ? null : ReadUserInfo(member, "InviteResponse.target");
			if (node.TryGetProperty("useCount", out member))
				value.UseCount = HaivenJsonRead.NullableInt64(member, "InviteResponse.useCount");
			if (node.TryGetProperty("usesAllowed", out member))
				value.UsesAllowed = HaivenJsonRead.NullableInt64(member, "InviteResponse.usesAllowed");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, InviteResponse value)
		{
			writer.WriteStartObject();
			if (value.AssignedRoles != null)
			{
				writer.WritePropertyName("assignedRoles");
				writer.WriteStartArray();
				foreach (var item0 in value.AssignedRoles)
				{
					writer.WriteString(item0);
				}
				writer.WriteEndArray();
			}
			if (value.Code != null)
			{
				writer.WritePropertyName("code");
				writer.WriteString(value.Code);
			}
			if (value.Community != null)
			{
				writer.WritePropertyName("community");
				RestJson.Write(writer, value.Community);
			}
			if (value.CreatedAt != null)
			{
				writer.WritePropertyName("createdAt");
				writer.WriteString(value.CreatedAt);
			}
			if (value.CreatedBy != null)
			{
				writer.WritePropertyName("createdBy");
				RestJson.Write(writer, value.CreatedBy);
			}
			if (value.ExpiresAt != null)
			{
				writer.WritePropertyName("expiresAt");
				writer.WriteString(value.ExpiresAt);
			}
			if (value.IssuedByPlatform != null)
			{
				writer.WritePropertyName("issuedByPlatform");
				writer.WriteBoolean(value.IssuedByPlatform.Value);
			}
			if (value.Studio != null)
			{
				writer.WritePropertyName("studio");
				RestJson.Write(writer, value.Studio);
			}
			if (value.Target != null)
			{
				writer.WritePropertyName("target");
				RestJson.Write(writer, value.Target);
			}
			if (value.UseCount != null)
			{
				writer.WritePropertyName("useCount");
				writer.WriteNumber(value.UseCount.Value);
			}
			if (value.UsesAllowed != null)
			{
				writer.WritePropertyName("usesAllowed");
				writer.WriteNumber(value.UsesAllowed.Value);
			}
			writer.WriteEndObject();
		}

		internal static ItemQuantityRequest ReadItemQuantityRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ItemQuantityRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("quantity", out member))
				value.Quantity = HaivenJsonRead.Int64(member, "ItemQuantityRequest.quantity");
			else
				throw HaivenJsonRead.Missing("ItemQuantityRequest.quantity");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ItemQuantityRequest value)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("quantity");
			writer.WriteNumber(value.Quantity);
			writer.WriteEndObject();
		}

		internal static JoinRequest ReadJoinRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new JoinRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("admissionId", out member))
				value.AdmissionId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "JoinRequest.admissionId");
			if (node.TryGetProperty("connectionId", out member))
				value.ConnectionId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "JoinRequest.connectionId");
			if (node.TryGetProperty("joinCode", out member))
				value.JoinCode = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "JoinRequest.joinCode");
			if (node.TryGetProperty("resumeToken", out member))
				value.ResumeToken = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "JoinRequest.resumeToken");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, JoinRequest value)
		{
			writer.WriteStartObject();
			if (value.AdmissionId != null)
			{
				writer.WritePropertyName("admissionId");
				writer.WriteString(value.AdmissionId);
			}
			if (value.ConnectionId != null)
			{
				writer.WritePropertyName("connectionId");
				writer.WriteString(value.ConnectionId);
			}
			if (value.JoinCode != null)
			{
				writer.WritePropertyName("joinCode");
				writer.WriteString(value.JoinCode);
			}
			if (value.ResumeToken != null)
			{
				writer.WritePropertyName("resumeToken");
				writer.WriteString(value.ResumeToken);
			}
			writer.WriteEndObject();
		}

		internal static JoinResponse ReadJoinResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new JoinResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("chatChannelId", out member))
				value.ChatChannelId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "JoinResponse.chatChannelId");
			if (node.TryGetProperty("hostUserId", out member))
				value.HostUserId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "JoinResponse.hostUserId");
			if (node.TryGetProperty("joinPayload", out member))
				value.JoinPayload = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "JoinResponse.joinPayload");
			if (node.TryGetProperty("participationId", out member))
				value.ParticipationId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "JoinResponse.participationId");
			if (node.TryGetProperty("relayPolicy", out member))
				value.RelayPolicy = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "JoinResponse.relayPolicy");
			if (node.TryGetProperty("sessionId", out member))
				value.SessionId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "JoinResponse.sessionId");
			if (node.TryGetProperty("state", out member))
				value.State = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "JoinResponse.state");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, JoinResponse value)
		{
			writer.WriteStartObject();
			if (value.ChatChannelId != null)
			{
				writer.WritePropertyName("chatChannelId");
				writer.WriteString(value.ChatChannelId);
			}
			if (value.HostUserId != null)
			{
				writer.WritePropertyName("hostUserId");
				writer.WriteString(value.HostUserId);
			}
			if (value.JoinPayload != null)
			{
				writer.WritePropertyName("joinPayload");
				writer.WriteString(value.JoinPayload);
			}
			if (value.ParticipationId != null)
			{
				writer.WritePropertyName("participationId");
				writer.WriteString(value.ParticipationId);
			}
			if (value.RelayPolicy != null)
			{
				writer.WritePropertyName("relayPolicy");
				writer.WriteString(value.RelayPolicy);
			}
			if (value.SessionId != null)
			{
				writer.WritePropertyName("sessionId");
				writer.WriteString(value.SessionId);
			}
			if (value.State != null)
			{
				writer.WritePropertyName("state");
				writer.WriteString(value.State);
			}
			writer.WriteEndObject();
		}

		internal static JurisdictionAppealRequest ReadJurisdictionAppealRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new JurisdictionAppealRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("claimedJurisdiction", out member))
				value.ClaimedJurisdiction = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "JurisdictionAppealRequest.claimedJurisdiction");
			if (node.TryGetProperty("options", out member))
				value.Options = HaivenJsonRead.IsNull(member) ? null : ReadVerificationOptions(member, "JurisdictionAppealRequest.options");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, JurisdictionAppealRequest value)
		{
			writer.WriteStartObject();
			if (value.ClaimedJurisdiction != null)
			{
				writer.WritePropertyName("claimedJurisdiction");
				writer.WriteString(value.ClaimedJurisdiction);
			}
			if (value.Options != null)
			{
				writer.WritePropertyName("options");
				RestJson.Write(writer, value.Options);
			}
			writer.WriteEndObject();
		}

		internal static KeysResponse ReadKeysResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new KeysResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("keySet", out member))
				value.KeySet = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "KeysResponse.keySet");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, KeysResponse value)
		{
			writer.WriteStartObject();
			if (value.KeySet != null)
			{
				writer.WritePropertyName("keySet");
				writer.WriteString(value.KeySet);
			}
			writer.WriteEndObject();
		}

		internal static ListCommunityMembersResponse ReadListCommunityMembersResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ListCommunityMembersResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("avatarFrame", out member))
				value.AvatarFrame = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ListCommunityMembersResponse.avatarFrame");
			if (node.TryGetProperty("displayName", out member))
				value.DisplayName = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ListCommunityMembersResponse.displayName");
			if (node.TryGetProperty("groups", out member))
				value.Groups = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<CommunityGroupSummary>(member, "ListCommunityMembersResponse.groups", (node, path) => ReadCommunityGroupSummary(node, path));
			if (node.TryGetProperty("joinedAt", out member))
				value.JoinedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ListCommunityMembersResponse.joinedAt");
			if (node.TryGetProperty("presence", out member))
				value.Presence = HaivenJsonRead.IsNull(member) ? null : ReadPresenceMessage(member, "ListCommunityMembersResponse.presence");
			if (node.TryGetProperty("profileImageUrl", out member))
				value.ProfileImageUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ListCommunityMembersResponse.profileImageUrl");
			if (node.TryGetProperty("roles", out member))
				value.Roles = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<CommunityRoleSummary>(member, "ListCommunityMembersResponse.roles", (node, path) => ReadCommunityRoleSummary(node, path));
			if (node.TryGetProperty("userId", out member))
				value.UserId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ListCommunityMembersResponse.userId");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ListCommunityMembersResponse value)
		{
			writer.WriteStartObject();
			if (value.AvatarFrame != null)
			{
				writer.WritePropertyName("avatarFrame");
				writer.WriteString(value.AvatarFrame);
			}
			if (value.DisplayName != null)
			{
				writer.WritePropertyName("displayName");
				writer.WriteString(value.DisplayName);
			}
			if (value.Groups != null)
			{
				writer.WritePropertyName("groups");
				writer.WriteStartArray();
				foreach (var item0 in value.Groups)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.JoinedAt != null)
			{
				writer.WritePropertyName("joinedAt");
				writer.WriteString(value.JoinedAt);
			}
			if (value.Presence != null)
			{
				writer.WritePropertyName("presence");
				RestJson.Write(writer, value.Presence);
			}
			if (value.ProfileImageUrl != null)
			{
				writer.WritePropertyName("profileImageUrl");
				writer.WriteString(value.ProfileImageUrl);
			}
			if (value.Roles != null)
			{
				writer.WritePropertyName("roles");
				writer.WriteStartArray();
				foreach (var item0 in value.Roles)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.UserId != null)
			{
				writer.WritePropertyName("userId");
				writer.WriteString(value.UserId);
			}
			writer.WriteEndObject();
		}

		internal static ListExternalLinks ReadListExternalLinks(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ListExternalLinks();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ListExternalLinks.id");
			if (node.TryGetProperty("label", out member))
				value.Label = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ListExternalLinks.label");
			if (node.TryGetProperty("link", out member))
				value.Link = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ListExternalLinks.link");
			if (node.TryGetProperty("linkType", out member))
				value.LinkType = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ListExternalLinks.linkType");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ListExternalLinks value)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Label != null)
			{
				writer.WritePropertyName("label");
				writer.WriteString(value.Label);
			}
			if (value.Link != null)
			{
				writer.WritePropertyName("link");
				writer.WriteString(value.Link);
			}
			if (value.LinkType != null)
			{
				writer.WritePropertyName("linkType");
				writer.WriteString(value.LinkType);
			}
			writer.WriteEndObject();
		}

		internal static ListResponse ReadListResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ListResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("packs", out member))
				value.Packs = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<Pack>(member, "ListResponse.packs", (node, path) => ReadPack(node, path));
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ListResponse value)
		{
			writer.WriteStartObject();
			if (value.Packs != null)
			{
				writer.WritePropertyName("packs");
				writer.WriteStartArray();
				foreach (var item0 in value.Packs)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static ListSessionsResponse ReadListSessionsResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ListSessionsResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("sessions", out member))
				value.Sessions = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<SessionResponse>(member, "ListSessionsResponse.sessions", (node, path) => ReadSessionResponse(node, path));
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ListSessionsResponse value)
		{
			writer.WriteStartObject();
			if (value.Sessions != null)
			{
				writer.WritePropertyName("sessions");
				writer.WriteStartArray();
				foreach (var item0 in value.Sessions)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static ListedSession ReadListedSession(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ListedSession();
			IHaivenJsonNode member;
			if (node.TryGetProperty("hostUserId", out member))
				value.HostUserId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ListedSession.hostUserId");
			if (node.TryGetProperty("maxMembers", out member))
				value.MaxMembers = HaivenJsonRead.NullableInt64(member, "ListedSession.maxMembers");
			if (node.TryGetProperty("memberCount", out member))
				value.MemberCount = HaivenJsonRead.NullableInt64(member, "ListedSession.memberCount");
			if (node.TryGetProperty("metadata", out member))
				value.Metadata = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.Map<string>(member, "ListedSession.metadata", (node, path) => HaivenJsonRead.String(node, path));
			if (node.TryGetProperty("relayPolicy", out member))
				value.RelayPolicy = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ListedSession.relayPolicy");
			if (node.TryGetProperty("sessionId", out member))
				value.SessionId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ListedSession.sessionId");
			if (node.TryGetProperty("state", out member))
				value.State = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ListedSession.state");
			if (node.TryGetProperty("visibility", out member))
				value.Visibility = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ListedSession.visibility");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ListedSession value)
		{
			writer.WriteStartObject();
			if (value.HostUserId != null)
			{
				writer.WritePropertyName("hostUserId");
				writer.WriteString(value.HostUserId);
			}
			if (value.MaxMembers != null)
			{
				writer.WritePropertyName("maxMembers");
				writer.WriteNumber(value.MaxMembers.Value);
			}
			if (value.MemberCount != null)
			{
				writer.WritePropertyName("memberCount");
				writer.WriteNumber(value.MemberCount.Value);
			}
			if (value.Metadata != null)
			{
				writer.WritePropertyName("metadata");
				writer.WriteStartObject();
				foreach (var entry0 in value.Metadata)
				{
					writer.WritePropertyName(entry0.Key);
					writer.WriteString(entry0.Value);
				}
				writer.WriteEndObject();
			}
			if (value.RelayPolicy != null)
			{
				writer.WritePropertyName("relayPolicy");
				writer.WriteString(value.RelayPolicy);
			}
			if (value.SessionId != null)
			{
				writer.WritePropertyName("sessionId");
				writer.WriteString(value.SessionId);
			}
			if (value.State != null)
			{
				writer.WritePropertyName("state");
				writer.WriteString(value.State);
			}
			if (value.Visibility != null)
			{
				writer.WritePropertyName("visibility");
				writer.WriteString(value.Visibility);
			}
			writer.WriteEndObject();
		}

		internal static LockedFeature ReadLockedFeature(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new LockedFeature();
			IHaivenJsonNode member;
			if (node.TryGetProperty("code", out member))
				value.Code = HaivenJsonRead.String(member, "LockedFeature.code");
			else
				throw HaivenJsonRead.Missing("LockedFeature.code");
			if (node.TryGetProperty("permission", out member))
				value.Permission = HaivenJsonRead.String(member, "LockedFeature.permission");
			else
				throw HaivenJsonRead.Missing("LockedFeature.permission");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, LockedFeature value)
		{
			writer.WriteStartObject();
			if (value.Code != null)
			{
				writer.WritePropertyName("code");
				writer.WriteString(value.Code);
			}
			if (value.Permission != null)
			{
				writer.WritePropertyName("permission");
				writer.WriteString(value.Permission);
			}
			writer.WriteEndObject();
		}

		internal static LoginRequest ReadLoginRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new LoginRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("continuationToken", out member))
				value.ContinuationToken = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "LoginRequest.continuationToken");
			if (node.TryGetProperty("password", out member))
				value.Password = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "LoginRequest.password");
			if (node.TryGetProperty("session", out member))
				value.Session = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "LoginRequest.session");
			if (node.TryGetProperty("username", out member))
				value.Username = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "LoginRequest.username");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, LoginRequest value)
		{
			writer.WriteStartObject();
			if (value.ContinuationToken != null)
			{
				writer.WritePropertyName("continuationToken");
				writer.WriteString(value.ContinuationToken);
			}
			if (value.Password != null)
			{
				writer.WritePropertyName("password");
				writer.WriteString(value.Password);
			}
			if (value.Session != null)
			{
				writer.WritePropertyName("session");
				writer.WriteString(value.Session);
			}
			if (value.Username != null)
			{
				writer.WritePropertyName("username");
				writer.WriteString(value.Username);
			}
			writer.WriteEndObject();
		}

		internal static LoginResponse ReadLoginResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new LoginResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("accessToken", out member))
				value.AccessToken = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "LoginResponse.accessToken");
			if (node.TryGetProperty("challenge", out member))
				value.Challenge = HaivenJsonRead.IsNull(member) ? null : ReadChallengeInfo(member, "LoginResponse.challenge");
			if (node.TryGetProperty("refreshToken", out member))
				value.RefreshToken = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "LoginResponse.refreshToken");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, LoginResponse value)
		{
			writer.WriteStartObject();
			if (value.AccessToken != null)
			{
				writer.WritePropertyName("accessToken");
				writer.WriteString(value.AccessToken);
			}
			if (value.Challenge != null)
			{
				writer.WritePropertyName("challenge");
				RestJson.Write(writer, value.Challenge);
			}
			if (value.RefreshToken != null)
			{
				writer.WritePropertyName("refreshToken");
				writer.WriteString(value.RefreshToken);
			}
			writer.WriteEndObject();
		}

		internal static MemberChat ReadMemberChat(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new MemberChat();
			IHaivenJsonNode member;
			if (node.TryGetProperty("chatChannelId", out member))
				value.ChatChannelId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "MemberChat.chatChannelId");
			if (node.TryGetProperty("memberUserIds", out member))
				value.MemberUserIds = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<string>(member, "MemberChat.memberUserIds", (node, path) => HaivenJsonRead.String(node, path));
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, MemberChat value)
		{
			writer.WriteStartObject();
			if (value.ChatChannelId != null)
			{
				writer.WritePropertyName("chatChannelId");
				writer.WriteString(value.ChatChannelId);
			}
			if (value.MemberUserIds != null)
			{
				writer.WritePropertyName("memberUserIds");
				writer.WriteStartArray();
				foreach (var item0 in value.MemberUserIds)
				{
					writer.WriteString(item0);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static MessageEvent ReadMessageEvent(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new MessageEvent();
			IHaivenJsonNode member;
			if (node.TryGetProperty("author", out member))
				value.Author = HaivenJsonRead.IsNull(member) ? null : ReadSummary(member, "MessageEvent.author");
			if (node.TryGetProperty("authorId", out member))
				value.AuthorId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "MessageEvent.authorId");
			if (node.TryGetProperty("channelId", out member))
				value.ChannelId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "MessageEvent.channelId");
			if (node.TryGetProperty("clientMessageId", out member))
				value.ClientMessageId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "MessageEvent.clientMessageId");
			if (node.TryGetProperty("content", out member))
				value.Content = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "MessageEvent.content");
			if (node.TryGetProperty("createdAt", out member))
				value.CreatedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "MessageEvent.createdAt");
			if (node.TryGetProperty("customEmoji", out member))
				value.CustomEmoji = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<CustomEmoji>(member, "MessageEvent.customEmoji", (node, path) => ReadCustomEmoji(node, path));
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "MessageEvent.id");
			if (node.TryGetProperty("parentMessageId", out member))
				value.ParentMessageId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "MessageEvent.parentMessageId");
			if (node.TryGetProperty("updatedAt", out member))
				value.UpdatedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "MessageEvent.updatedAt");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, MessageEvent value)
		{
			writer.WriteStartObject();
			if (value.Author != null)
			{
				writer.WritePropertyName("author");
				RestJson.Write(writer, value.Author);
			}
			if (value.AuthorId != null)
			{
				writer.WritePropertyName("authorId");
				writer.WriteString(value.AuthorId);
			}
			if (value.ChannelId != null)
			{
				writer.WritePropertyName("channelId");
				writer.WriteString(value.ChannelId);
			}
			if (value.ClientMessageId != null)
			{
				writer.WritePropertyName("clientMessageId");
				writer.WriteString(value.ClientMessageId);
			}
			if (value.Content != null)
			{
				writer.WritePropertyName("content");
				writer.WriteString(value.Content);
			}
			if (value.CreatedAt != null)
			{
				writer.WritePropertyName("createdAt");
				writer.WriteString(value.CreatedAt);
			}
			if (value.CustomEmoji != null)
			{
				writer.WritePropertyName("customEmoji");
				writer.WriteStartArray();
				foreach (var item0 in value.CustomEmoji)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.ParentMessageId != null)
			{
				writer.WritePropertyName("parentMessageId");
				writer.WriteString(value.ParentMessageId);
			}
			if (value.UpdatedAt != null)
			{
				writer.WritePropertyName("updatedAt");
				writer.WriteString(value.UpdatedAt);
			}
			writer.WriteEndObject();
		}

		internal static MessageReportRequest ReadMessageReportRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new MessageReportRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("details", out member))
				value.Details = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "MessageReportRequest.details");
			if (node.TryGetProperty("reason", out member))
				value.Reason = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "MessageReportRequest.reason");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, MessageReportRequest value)
		{
			writer.WriteStartObject();
			if (value.Details != null)
			{
				writer.WritePropertyName("details");
				writer.WriteString(value.Details);
			}
			if (value.Reason != null)
			{
				writer.WritePropertyName("reason");
				writer.WriteString(value.Reason);
			}
			writer.WriteEndObject();
		}

		internal static MessageResponse ReadMessageResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new MessageResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("author", out member))
				value.Author = HaivenJsonRead.IsNull(member) ? null : ReadSummary(member, "MessageResponse.author");
			if (node.TryGetProperty("authorId", out member))
				value.AuthorId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "MessageResponse.authorId");
			if (node.TryGetProperty("channelId", out member))
				value.ChannelId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "MessageResponse.channelId");
			if (node.TryGetProperty("content", out member))
				value.Content = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "MessageResponse.content");
			if (node.TryGetProperty("createdAt", out member))
				value.CreatedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "MessageResponse.createdAt");
			if (node.TryGetProperty("customEmoji", out member))
				value.CustomEmoji = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<CustomEmoji>(member, "MessageResponse.customEmoji", (node, path) => ReadCustomEmoji(node, path));
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "MessageResponse.id");
			if (node.TryGetProperty("lastReplyTime", out member))
				value.LastReplyTime = HaivenJsonRead.IsNull(member) ? null : member;
			if (node.TryGetProperty("parentMessageId", out member))
				value.ParentMessageId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "MessageResponse.parentMessageId");
			if (node.TryGetProperty("reactions", out member))
				value.Reactions = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<Reaction>(member, "MessageResponse.reactions", (node, path) => ReadReaction(node, path));
			if (node.TryGetProperty("replyCount", out member))
				value.ReplyCount = HaivenJsonRead.NullableInt64(member, "MessageResponse.replyCount");
			if (node.TryGetProperty("updatedAt", out member))
				value.UpdatedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "MessageResponse.updatedAt");
			if (node.TryGetProperty("userReplyIds", out member))
				value.UserReplyIds = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<string>(member, "MessageResponse.userReplyIds", (node, path) => HaivenJsonRead.String(node, path));
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, MessageResponse value)
		{
			writer.WriteStartObject();
			if (value.Author != null)
			{
				writer.WritePropertyName("author");
				RestJson.Write(writer, value.Author);
			}
			if (value.AuthorId != null)
			{
				writer.WritePropertyName("authorId");
				writer.WriteString(value.AuthorId);
			}
			if (value.ChannelId != null)
			{
				writer.WritePropertyName("channelId");
				writer.WriteString(value.ChannelId);
			}
			if (value.Content != null)
			{
				writer.WritePropertyName("content");
				writer.WriteString(value.Content);
			}
			if (value.CreatedAt != null)
			{
				writer.WritePropertyName("createdAt");
				writer.WriteString(value.CreatedAt);
			}
			if (value.CustomEmoji != null)
			{
				writer.WritePropertyName("customEmoji");
				writer.WriteStartArray();
				foreach (var item0 in value.CustomEmoji)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.LastReplyTime != null)
			{
				writer.WritePropertyName("lastReplyTime");
				writer.WriteNode(value.LastReplyTime);
			}
			if (value.ParentMessageId != null)
			{
				writer.WritePropertyName("parentMessageId");
				writer.WriteString(value.ParentMessageId);
			}
			if (value.Reactions != null)
			{
				writer.WritePropertyName("reactions");
				writer.WriteStartArray();
				foreach (var item0 in value.Reactions)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.ReplyCount != null)
			{
				writer.WritePropertyName("replyCount");
				writer.WriteNumber(value.ReplyCount.Value);
			}
			if (value.UpdatedAt != null)
			{
				writer.WritePropertyName("updatedAt");
				writer.WriteString(value.UpdatedAt);
			}
			if (value.UserReplyIds != null)
			{
				writer.WritePropertyName("userReplyIds");
				writer.WriteStartArray();
				foreach (var item0 in value.UserReplyIds)
				{
					writer.WriteString(item0);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static MessageSubmission ReadMessageSubmission(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new MessageSubmission();
			IHaivenJsonNode member;
			if (node.TryGetProperty("message", out member))
				value.Message = HaivenJsonRead.IsNull(member) ? null : ReadMessageEvent(member, "MessageSubmission.message");
			if (node.TryGetProperty("moderationState", out member))
				value.ModerationState = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "MessageSubmission.moderationState");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, MessageSubmission value)
		{
			writer.WriteStartObject();
			if (value.Message != null)
			{
				writer.WritePropertyName("message");
				RestJson.Write(writer, value.Message);
			}
			if (value.ModerationState != null)
			{
				writer.WritePropertyName("moderationState");
				writer.WriteString(value.ModerationState);
			}
			writer.WriteEndObject();
		}

		internal static Motd ReadMotd(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new Motd();
			IHaivenJsonNode member;
			if (node.TryGetProperty("body", out member))
				value.Body = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Motd.body");
			if (node.TryGetProperty("endsAt", out member))
				value.EndsAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Motd.endsAt");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Motd.id");
			if (node.TryGetProperty("startsAt", out member))
				value.StartsAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Motd.startsAt");
			if (node.TryGetProperty("title", out member))
				value.Title = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Motd.title");
			if (node.TryGetProperty("url", out member))
				value.Url = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Motd.url");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, Motd value)
		{
			writer.WriteStartObject();
			if (value.Body != null)
			{
				writer.WritePropertyName("body");
				writer.WriteString(value.Body);
			}
			if (value.EndsAt != null)
			{
				writer.WritePropertyName("endsAt");
				writer.WriteString(value.EndsAt);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.StartsAt != null)
			{
				writer.WritePropertyName("startsAt");
				writer.WriteString(value.StartsAt);
			}
			if (value.Title != null)
			{
				writer.WritePropertyName("title");
				writer.WriteString(value.Title);
			}
			if (value.Url != null)
			{
				writer.WritePropertyName("url");
				writer.WriteString(value.Url);
			}
			writer.WriteEndObject();
		}

		internal static Notification ReadNotification(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new Notification();
			IHaivenJsonNode member;
			if (node.TryGetProperty("body", out member))
				value.Body = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Notification.body");
			if (node.TryGetProperty("createdAt", out member))
				value.CreatedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Notification.createdAt");
			if (node.TryGetProperty("data", out member))
				value.Data = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<long>(member, "Notification.data", (node, path) => HaivenJsonRead.Int64(node, path));
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Notification.id");
			if (node.TryGetProperty("isRead", out member))
				value.IsRead = HaivenJsonRead.NullableBoolean(member, "Notification.isRead");
			if (node.TryGetProperty("kind", out member))
				value.Kind = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Notification.kind");
			if (node.TryGetProperty("title", out member))
				value.Title = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Notification.title");
			if (node.TryGetProperty("updatedAt", out member))
				value.UpdatedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Notification.updatedAt");
			if (node.TryGetProperty("userId", out member))
				value.UserId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Notification.userId");
			if (node.TryGetProperty("variety", out member))
				value.Variety = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Notification.variety");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, Notification value)
		{
			writer.WriteStartObject();
			if (value.Body != null)
			{
				writer.WritePropertyName("body");
				writer.WriteString(value.Body);
			}
			if (value.CreatedAt != null)
			{
				writer.WritePropertyName("createdAt");
				writer.WriteString(value.CreatedAt);
			}
			if (value.Data != null)
			{
				writer.WritePropertyName("data");
				writer.WriteStartArray();
				foreach (var item0 in value.Data)
				{
					writer.WriteNumber(item0);
				}
				writer.WriteEndArray();
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.IsRead != null)
			{
				writer.WritePropertyName("isRead");
				writer.WriteBoolean(value.IsRead.Value);
			}
			if (value.Kind != null)
			{
				writer.WritePropertyName("kind");
				writer.WriteString(value.Kind);
			}
			if (value.Title != null)
			{
				writer.WritePropertyName("title");
				writer.WriteString(value.Title);
			}
			if (value.UpdatedAt != null)
			{
				writer.WritePropertyName("updatedAt");
				writer.WriteString(value.UpdatedAt);
			}
			if (value.UserId != null)
			{
				writer.WritePropertyName("userId");
				writer.WriteString(value.UserId);
			}
			if (value.Variety != null)
			{
				writer.WritePropertyName("variety");
				writer.WriteString(value.Variety);
			}
			writer.WriteEndObject();
		}

		internal static NotificationsSettings ReadNotificationsSettings(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new NotificationsSettings();
			IHaivenJsonNode member;
			if (node.TryGetProperty("email_notifications", out member))
				value.EmailNotifications = HaivenJsonRead.IsNull(member) ? null : ReadEmailNotifications(member, "NotificationsSettings.email_notifications");
			if (node.TryGetProperty("push_notifications", out member))
				value.PushNotifications = HaivenJsonRead.IsNull(member) ? null : ReadPushNotifications(member, "NotificationsSettings.push_notifications");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, NotificationsSettings value)
		{
			writer.WriteStartObject();
			if (value.EmailNotifications != null)
			{
				writer.WritePropertyName("email_notifications");
				RestJson.Write(writer, value.EmailNotifications);
			}
			if (value.PushNotifications != null)
			{
				writer.WritePropertyName("push_notifications");
				RestJson.Write(writer, value.PushNotifications);
			}
			writer.WriteEndObject();
		}

		internal static OnLoadResponse ReadOnLoadResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new OnLoadResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("notifications", out member))
				value.Notifications = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<Notification>(member, "OnLoadResponse.notifications", (node, path) => ReadNotification(node, path));
			if (node.TryGetProperty("unread", out member))
				value.Unread = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<Notification>(member, "OnLoadResponse.unread", (node, path) => ReadNotification(node, path));
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, OnLoadResponse value)
		{
			writer.WriteStartObject();
			if (value.Notifications != null)
			{
				writer.WritePropertyName("notifications");
				writer.WriteStartArray();
				foreach (var item0 in value.Notifications)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.Unread != null)
			{
				writer.WritePropertyName("unread");
				writer.WriteStartArray();
				foreach (var item0 in value.Unread)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static OwnedCommunitiesErrorResponse ReadOwnedCommunitiesErrorResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new OwnedCommunitiesErrorResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("code", out member))
				value.Code = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "OwnedCommunitiesErrorResponse.code");
			if (node.TryGetProperty("communities", out member))
				value.Communities = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<OwnedCommunity>(member, "OwnedCommunitiesErrorResponse.communities", (node, path) => ReadOwnedCommunity(node, path));
			if (node.TryGetProperty("message", out member))
				value.Message = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "OwnedCommunitiesErrorResponse.message");
			if (node.TryGetProperty("permission", out member))
				value.Permission = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "OwnedCommunitiesErrorResponse.permission");
			if (node.TryGetProperty("reason", out member))
				value.Reason = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "OwnedCommunitiesErrorResponse.reason");
			if (node.TryGetProperty("requestId", out member))
				value.RequestId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "OwnedCommunitiesErrorResponse.requestId");
			if (node.TryGetProperty("status", out member))
				value.Status = HaivenJsonRead.NullableInt64(member, "OwnedCommunitiesErrorResponse.status");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, OwnedCommunitiesErrorResponse value)
		{
			writer.WriteStartObject();
			if (value.Code != null)
			{
				writer.WritePropertyName("code");
				writer.WriteString(value.Code);
			}
			if (value.Communities != null)
			{
				writer.WritePropertyName("communities");
				writer.WriteStartArray();
				foreach (var item0 in value.Communities)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.Message != null)
			{
				writer.WritePropertyName("message");
				writer.WriteString(value.Message);
			}
			if (value.Permission != null)
			{
				writer.WritePropertyName("permission");
				writer.WriteString(value.Permission);
			}
			if (value.Reason != null)
			{
				writer.WritePropertyName("reason");
				writer.WriteString(value.Reason);
			}
			if (value.RequestId != null)
			{
				writer.WritePropertyName("requestId");
				writer.WriteString(value.RequestId);
			}
			if (value.Status != null)
			{
				writer.WritePropertyName("status");
				writer.WriteNumber(value.Status.Value);
			}
			writer.WriteEndObject();
		}

		internal static OwnedCommunity ReadOwnedCommunity(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new OwnedCommunity();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "OwnedCommunity.id");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "OwnedCommunity.name");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, OwnedCommunity value)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			writer.WriteEndObject();
		}

		internal static Pack ReadPack(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new Pack();
			IHaivenJsonNode member;
			if (node.TryGetProperty("emoji", out member))
				value.Emoji = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<Emoji>(member, "Pack.emoji", (node, path) => ReadEmoji(node, path));
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Pack.id");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Pack.name");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, Pack value)
		{
			writer.WriteStartObject();
			if (value.Emoji != null)
			{
				writer.WritePropertyName("emoji");
				writer.WriteStartArray();
				foreach (var item0 in value.Emoji)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			writer.WriteEndObject();
		}

		internal static ParentLinkCancelResponse ReadParentLinkCancelResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ParentLinkCancelResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("cancelled", out member))
				value.Cancelled = HaivenJsonRead.NullableBoolean(member, "ParentLinkCancelResponse.cancelled");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ParentLinkCancelResponse value)
		{
			writer.WriteStartObject();
			if (value.Cancelled != null)
			{
				writer.WritePropertyName("cancelled");
				writer.WriteBoolean(value.Cancelled.Value);
			}
			writer.WriteEndObject();
		}

		internal static ParentLinkInviteRequest ReadParentLinkInviteRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ParentLinkInviteRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("locale", out member))
				value.Locale = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ParentLinkInviteRequest.locale");
			if (node.TryGetProperty("parentEmail", out member))
				value.ParentEmail = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ParentLinkInviteRequest.parentEmail");
			if (node.TryGetProperty("playerName", out member))
				value.PlayerName = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ParentLinkInviteRequest.playerName");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ParentLinkInviteRequest value)
		{
			writer.WriteStartObject();
			if (value.Locale != null)
			{
				writer.WritePropertyName("locale");
				writer.WriteString(value.Locale);
			}
			if (value.ParentEmail != null)
			{
				writer.WritePropertyName("parentEmail");
				writer.WriteString(value.ParentEmail);
			}
			if (value.PlayerName != null)
			{
				writer.WritePropertyName("playerName");
				writer.WriteString(value.PlayerName);
			}
			writer.WriteEndObject();
		}

		internal static ParentLinkInviteResponse ReadParentLinkInviteResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ParentLinkInviteResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("sent", out member))
				value.Sent = HaivenJsonRead.NullableBoolean(member, "ParentLinkInviteResponse.sent");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ParentLinkInviteResponse value)
		{
			writer.WriteStartObject();
			if (value.Sent != null)
			{
				writer.WritePropertyName("sent");
				writer.WriteBoolean(value.Sent.Value);
			}
			writer.WriteEndObject();
		}

		internal static ParentLinkStatus ReadParentLinkStatus(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ParentLinkStatus();
			IHaivenJsonNode member;
			if (node.TryGetProperty("status", out member))
				value.Status = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ParentLinkStatus.status");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ParentLinkStatus value)
		{
			writer.WriteStartObject();
			if (value.Status != null)
			{
				writer.WritePropertyName("status");
				writer.WriteString(value.Status);
			}
			writer.WriteEndObject();
		}

		internal static PlayerStatus ReadPlayerStatus(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new PlayerStatus();
			IHaivenJsonNode member;
			if (node.TryGetProperty("code", out member))
				value.Code = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PlayerStatus.code");
			if (node.TryGetProperty("since", out member))
				value.Since = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PlayerStatus.since");
			if (node.TryGetProperty("tier", out member))
				value.Tier = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PlayerStatus.tier");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, PlayerStatus value)
		{
			writer.WriteStartObject();
			if (value.Code != null)
			{
				writer.WritePropertyName("code");
				writer.WriteString(value.Code);
			}
			if (value.Since != null)
			{
				writer.WritePropertyName("since");
				writer.WriteString(value.Since);
			}
			if (value.Tier != null)
			{
				writer.WritePropertyName("tier");
				writer.WriteString(value.Tier);
			}
			writer.WriteEndObject();
		}

		internal static PreferenceSettings ReadPreferenceSettings(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new PreferenceSettings();
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, PreferenceSettings value)
		{
			writer.WriteStartObject();
			writer.WriteEndObject();
		}

		internal static PresenceMessage ReadPresenceMessage(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new PresenceMessage();
			IHaivenJsonNode member;
			if (node.TryGetProperty("availability", out member))
				value.Availability = HaivenJsonRead.IsNull(member) ? null : ReadAvailability(member, "PresenceMessage.availability");
			if (node.TryGetProperty("status", out member))
				value.Status = HaivenJsonRead.IsNull(member) ? null : ReadStatus(member, "PresenceMessage.status");
			if (node.TryGetProperty("userId", out member))
				value.UserId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PresenceMessage.userId");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, PresenceMessage value)
		{
			writer.WriteStartObject();
			if (value.Availability != null)
			{
				writer.WritePropertyName("availability");
				RestJson.Write(writer, value.Availability);
			}
			if (value.Status != null)
			{
				writer.WritePropertyName("status");
				RestJson.Write(writer, value.Status);
			}
			if (value.UserId != null)
			{
				writer.WritePropertyName("userId");
				writer.WriteString(value.UserId);
			}
			writer.WriteEndObject();
		}

		internal static PrivacySettings ReadPrivacySettings(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new PrivacySettings();
			IHaivenJsonNode member;
			if (node.TryGetProperty("profile", out member))
				value.Profile = HaivenJsonRead.IsNull(member) ? null : ReadProfile(member, "PrivacySettings.profile");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, PrivacySettings value)
		{
			writer.WriteStartObject();
			if (value.Profile != null)
			{
				writer.WritePropertyName("profile");
				RestJson.Write(writer, value.Profile);
			}
			writer.WriteEndObject();
		}

		internal static Profile ReadProfile(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new Profile();
			IHaivenJsonNode member;
			if (node.TryGetProperty("bio", out member))
				value.Bio = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Profile.bio");
			if (node.TryGetProperty("general", out member))
				value.General = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Profile.general");
			if (node.TryGetProperty("help_improve", out member))
				value.HelpImprove = HaivenJsonRead.NullableBoolean(member, "Profile.help_improve");
			if (node.TryGetProperty("mutual_friends", out member))
				value.MutualFriends = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Profile.mutual_friends");
			if (node.TryGetProperty("mutual_games", out member))
				value.MutualGames = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Profile.mutual_games");
			if (node.TryGetProperty("recent_accolades", out member))
				value.RecentAccolades = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Profile.recent_accolades");
			if (node.TryGetProperty("show_activity", out member))
				value.ShowActivity = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Profile.show_activity");
			if (node.TryGetProperty("show_online_status", out member))
				value.ShowOnlineStatus = HaivenJsonRead.NullableBoolean(member, "Profile.show_online_status");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, Profile value)
		{
			writer.WriteStartObject();
			if (value.Bio != null)
			{
				writer.WritePropertyName("bio");
				writer.WriteString(value.Bio);
			}
			if (value.General != null)
			{
				writer.WritePropertyName("general");
				writer.WriteString(value.General);
			}
			if (value.HelpImprove != null)
			{
				writer.WritePropertyName("help_improve");
				writer.WriteBoolean(value.HelpImprove.Value);
			}
			if (value.MutualFriends != null)
			{
				writer.WritePropertyName("mutual_friends");
				writer.WriteString(value.MutualFriends);
			}
			if (value.MutualGames != null)
			{
				writer.WritePropertyName("mutual_games");
				writer.WriteString(value.MutualGames);
			}
			if (value.RecentAccolades != null)
			{
				writer.WritePropertyName("recent_accolades");
				writer.WriteString(value.RecentAccolades);
			}
			if (value.ShowActivity != null)
			{
				writer.WritePropertyName("show_activity");
				writer.WriteString(value.ShowActivity);
			}
			if (value.ShowOnlineStatus != null)
			{
				writer.WritePropertyName("show_online_status");
				writer.WriteBoolean(value.ShowOnlineStatus.Value);
			}
			writer.WriteEndObject();
		}

		internal static ProfileStudio ReadProfileStudio(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ProfileStudio();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ProfileStudio.id");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ProfileStudio.name");
			if (node.TryGetProperty("profileImageUrl", out member))
				value.ProfileImageUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ProfileStudio.profileImageUrl");
			if (node.TryGetProperty("slug", out member))
				value.Slug = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ProfileStudio.slug");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ProfileStudio value)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.ProfileImageUrl != null)
			{
				writer.WritePropertyName("profileImageUrl");
				writer.WriteString(value.ProfileImageUrl);
			}
			if (value.Slug != null)
			{
				writer.WritePropertyName("slug");
				writer.WriteString(value.Slug);
			}
			writer.WriteEndObject();
		}

		internal static PublicCommunitiesListResponse ReadPublicCommunitiesListResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new PublicCommunitiesListResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("activeNowCount", out member))
				value.ActiveNowCount = HaivenJsonRead.NullableInt64(member, "PublicCommunitiesListResponse.activeNowCount");
			if (node.TryGetProperty("appId", out member))
				value.AppId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicCommunitiesListResponse.appId");
			if (node.TryGetProperty("coverUrl", out member))
				value.CoverUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicCommunitiesListResponse.coverUrl");
			if (node.TryGetProperty("createdAt", out member))
				value.CreatedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicCommunitiesListResponse.createdAt");
			if (node.TryGetProperty("iconUrl", out member))
				value.IconUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicCommunitiesListResponse.iconUrl");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicCommunitiesListResponse.id");
			if (node.TryGetProperty("isOfficial", out member))
				value.IsOfficial = HaivenJsonRead.NullableBoolean(member, "PublicCommunitiesListResponse.isOfficial");
			if (node.TryGetProperty("joinPolicy", out member))
				value.JoinPolicy = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicCommunitiesListResponse.joinPolicy");
			if (node.TryGetProperty("joinRequested", out member))
				value.JoinRequested = HaivenJsonRead.NullableBoolean(member, "PublicCommunitiesListResponse.joinRequested");
			if (node.TryGetProperty("lastActiveAt", out member))
				value.LastActiveAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicCommunitiesListResponse.lastActiveAt");
			if (node.TryGetProperty("memberCount", out member))
				value.MemberCount = HaivenJsonRead.NullableInt64(member, "PublicCommunitiesListResponse.memberCount");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicCommunitiesListResponse.name");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, PublicCommunitiesListResponse value)
		{
			writer.WriteStartObject();
			if (value.ActiveNowCount != null)
			{
				writer.WritePropertyName("activeNowCount");
				writer.WriteNumber(value.ActiveNowCount.Value);
			}
			if (value.AppId != null)
			{
				writer.WritePropertyName("appId");
				writer.WriteString(value.AppId);
			}
			if (value.CoverUrl != null)
			{
				writer.WritePropertyName("coverUrl");
				writer.WriteString(value.CoverUrl);
			}
			if (value.CreatedAt != null)
			{
				writer.WritePropertyName("createdAt");
				writer.WriteString(value.CreatedAt);
			}
			if (value.IconUrl != null)
			{
				writer.WritePropertyName("iconUrl");
				writer.WriteString(value.IconUrl);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.IsOfficial != null)
			{
				writer.WritePropertyName("isOfficial");
				writer.WriteBoolean(value.IsOfficial.Value);
			}
			if (value.JoinPolicy != null)
			{
				writer.WritePropertyName("joinPolicy");
				writer.WriteString(value.JoinPolicy);
			}
			if (value.JoinRequested != null)
			{
				writer.WritePropertyName("joinRequested");
				writer.WriteBoolean(value.JoinRequested.Value);
			}
			if (value.LastActiveAt != null)
			{
				writer.WritePropertyName("lastActiveAt");
				writer.WriteString(value.LastActiveAt);
			}
			if (value.MemberCount != null)
			{
				writer.WritePropertyName("memberCount");
				writer.WriteNumber(value.MemberCount.Value);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			writer.WriteEndObject();
		}

		internal static PublicStudioApp ReadPublicStudioApp(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new PublicStudioApp();
			IHaivenJsonNode member;
			if (node.TryGetProperty("heroImageUrl", out member))
				value.HeroImageUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicStudioApp.heroImageUrl");
			if (node.TryGetProperty("isEarlyAccess", out member))
				value.IsEarlyAccess = HaivenJsonRead.NullableBoolean(member, "PublicStudioApp.isEarlyAccess");
			if (node.TryGetProperty("longDescription", out member))
				value.LongDescription = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicStudioApp.longDescription");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicStudioApp.name");
			if (node.TryGetProperty("releaseDate", out member))
				value.ReleaseDate = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicStudioApp.releaseDate");
			if (node.TryGetProperty("releaseKind", out member))
				value.ReleaseKind = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicStudioApp.releaseKind");
			if (node.TryGetProperty("shortDescription", out member))
				value.ShortDescription = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicStudioApp.shortDescription");
			if (node.TryGetProperty("squareImageUrl", out member))
				value.SquareImageUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicStudioApp.squareImageUrl");
			if (node.TryGetProperty("tags", out member))
				value.Tags = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<PublicStudioAppTag>(member, "PublicStudioApp.tags", (node, path) => ReadPublicStudioAppTag(node, path));
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, PublicStudioApp value)
		{
			writer.WriteStartObject();
			if (value.HeroImageUrl != null)
			{
				writer.WritePropertyName("heroImageUrl");
				writer.WriteString(value.HeroImageUrl);
			}
			if (value.IsEarlyAccess != null)
			{
				writer.WritePropertyName("isEarlyAccess");
				writer.WriteBoolean(value.IsEarlyAccess.Value);
			}
			if (value.LongDescription != null)
			{
				writer.WritePropertyName("longDescription");
				writer.WriteString(value.LongDescription);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.ReleaseDate != null)
			{
				writer.WritePropertyName("releaseDate");
				writer.WriteString(value.ReleaseDate);
			}
			if (value.ReleaseKind != null)
			{
				writer.WritePropertyName("releaseKind");
				writer.WriteString(value.ReleaseKind);
			}
			if (value.ShortDescription != null)
			{
				writer.WritePropertyName("shortDescription");
				writer.WriteString(value.ShortDescription);
			}
			if (value.SquareImageUrl != null)
			{
				writer.WritePropertyName("squareImageUrl");
				writer.WriteString(value.SquareImageUrl);
			}
			if (value.Tags != null)
			{
				writer.WritePropertyName("tags");
				writer.WriteStartArray();
				foreach (var item0 in value.Tags)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static PublicStudioAppTag ReadPublicStudioAppTag(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new PublicStudioAppTag();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicStudioAppTag.id");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicStudioAppTag.name");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, PublicStudioAppTag value)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			writer.WriteEndObject();
		}

		internal static PublicUserProfileResponse ReadPublicUserProfileResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new PublicUserProfileResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("avatarFrame", out member))
				value.AvatarFrame = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicUserProfileResponse.avatarFrame");
			if (node.TryGetProperty("bio", out member))
				value.Bio = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicUserProfileResponse.bio");
			if (node.TryGetProperty("createdAt", out member))
				value.CreatedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicUserProfileResponse.createdAt");
			if (node.TryGetProperty("displayName", out member))
				value.DisplayName = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicUserProfileResponse.displayName");
			if (node.TryGetProperty("headline", out member))
				value.Headline = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicUserProfileResponse.headline");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicUserProfileResponse.id");
			if (node.TryGetProperty("mutualFriends", out member))
				value.MutualFriends = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<Summary>(member, "PublicUserProfileResponse.mutualFriends", (node, path) => ReadSummary(node, path));
			if (node.TryGetProperty("presence", out member))
				value.Presence = HaivenJsonRead.IsNull(member) ? null : ReadPresenceMessage(member, "PublicUserProfileResponse.presence");
			if (node.TryGetProperty("profileBannerUrl", out member))
				value.ProfileBannerUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicUserProfileResponse.profileBannerUrl");
			if (node.TryGetProperty("profileImageUrl", out member))
				value.ProfileImageUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicUserProfileResponse.profileImageUrl");
			if (node.TryGetProperty("studios", out member))
				value.Studios = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<ProfileStudio>(member, "PublicUserProfileResponse.studios", (node, path) => ReadProfileStudio(node, path));
			if (node.TryGetProperty("username", out member))
				value.Username = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicUserProfileResponse.username");
			if (node.TryGetProperty("visibility", out member))
				value.Visibility = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PublicUserProfileResponse.visibility");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, PublicUserProfileResponse value)
		{
			writer.WriteStartObject();
			if (value.AvatarFrame != null)
			{
				writer.WritePropertyName("avatarFrame");
				writer.WriteString(value.AvatarFrame);
			}
			if (value.Bio != null)
			{
				writer.WritePropertyName("bio");
				writer.WriteString(value.Bio);
			}
			if (value.CreatedAt != null)
			{
				writer.WritePropertyName("createdAt");
				writer.WriteString(value.CreatedAt);
			}
			if (value.DisplayName != null)
			{
				writer.WritePropertyName("displayName");
				writer.WriteString(value.DisplayName);
			}
			if (value.Headline != null)
			{
				writer.WritePropertyName("headline");
				writer.WriteString(value.Headline);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.MutualFriends != null)
			{
				writer.WritePropertyName("mutualFriends");
				writer.WriteStartArray();
				foreach (var item0 in value.MutualFriends)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.Presence != null)
			{
				writer.WritePropertyName("presence");
				RestJson.Write(writer, value.Presence);
			}
			if (value.ProfileBannerUrl != null)
			{
				writer.WritePropertyName("profileBannerUrl");
				writer.WriteString(value.ProfileBannerUrl);
			}
			if (value.ProfileImageUrl != null)
			{
				writer.WritePropertyName("profileImageUrl");
				writer.WriteString(value.ProfileImageUrl);
			}
			if (value.Studios != null)
			{
				writer.WritePropertyName("studios");
				writer.WriteStartArray();
				foreach (var item0 in value.Studios)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.Username != null)
			{
				writer.WritePropertyName("username");
				writer.WriteString(value.Username);
			}
			if (value.Visibility != null)
			{
				writer.WritePropertyName("visibility");
				writer.WriteString(value.Visibility);
			}
			writer.WriteEndObject();
		}

		internal static Purchase ReadPurchase(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new Purchase();
			IHaivenJsonNode member;
			if (node.TryGetProperty("acceptBefore", out member))
				value.AcceptBefore = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Purchase.acceptBefore");
			if (node.TryGetProperty("fundingOfferCode", out member))
				value.FundingOfferCode = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Purchase.fundingOfferCode");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Purchase.id");
			if (node.TryGetProperty("kind", out member))
				value.Kind = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Purchase.kind");
			if (node.TryGetProperty("periodEnd", out member))
				value.PeriodEnd = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Purchase.periodEnd");
			if (node.TryGetProperty("periodStart", out member))
				value.PeriodStart = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Purchase.periodStart");
			if (node.TryGetProperty("priceCredits", out member))
				value.PriceCredits = HaivenJsonRead.NullableInt64(member, "Purchase.priceCredits");
			if (node.TryGetProperty("spendRequested", out member))
				value.SpendRequested = HaivenJsonRead.NullableBoolean(member, "Purchase.spendRequested");
			if (node.TryGetProperty("state", out member))
				value.State = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Purchase.state");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, Purchase value)
		{
			writer.WriteStartObject();
			if (value.AcceptBefore != null)
			{
				writer.WritePropertyName("acceptBefore");
				writer.WriteString(value.AcceptBefore);
			}
			if (value.FundingOfferCode != null)
			{
				writer.WritePropertyName("fundingOfferCode");
				writer.WriteString(value.FundingOfferCode);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Kind != null)
			{
				writer.WritePropertyName("kind");
				writer.WriteString(value.Kind);
			}
			if (value.PeriodEnd != null)
			{
				writer.WritePropertyName("periodEnd");
				writer.WriteString(value.PeriodEnd);
			}
			if (value.PeriodStart != null)
			{
				writer.WritePropertyName("periodStart");
				writer.WriteString(value.PeriodStart);
			}
			if (value.PriceCredits != null)
			{
				writer.WritePropertyName("priceCredits");
				writer.WriteNumber(value.PriceCredits.Value);
			}
			if (value.SpendRequested != null)
			{
				writer.WritePropertyName("spendRequested");
				writer.WriteBoolean(value.SpendRequested.Value);
			}
			if (value.State != null)
			{
				writer.WritePropertyName("state");
				writer.WriteString(value.State);
			}
			writer.WriteEndObject();
		}

		internal static PushNotifications ReadPushNotifications(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new PushNotifications();
			IHaivenJsonNode member;
			if (node.TryGetProperty("achievements_unlocked", out member))
				value.AchievementsUnlocked = HaivenJsonRead.NullableBoolean(member, "PushNotifications.achievements_unlocked");
			if (node.TryGetProperty("friend_requests", out member))
				value.FriendRequests = HaivenJsonRead.NullableBoolean(member, "PushNotifications.friend_requests");
			if (node.TryGetProperty("game_invites", out member))
				value.GameInvites = HaivenJsonRead.NullableBoolean(member, "PushNotifications.game_invites");
			if (node.TryGetProperty("game_updates", out member))
				value.GameUpdates = HaivenJsonRead.NullableBoolean(member, "PushNotifications.game_updates");
			if (node.TryGetProperty("mentions", out member))
				value.Mentions = HaivenJsonRead.NullableBoolean(member, "PushNotifications.mentions");
			if (node.TryGetProperty("messages", out member))
				value.Messages = HaivenJsonRead.NullableBoolean(member, "PushNotifications.messages");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, PushNotifications value)
		{
			writer.WriteStartObject();
			if (value.AchievementsUnlocked != null)
			{
				writer.WritePropertyName("achievements_unlocked");
				writer.WriteBoolean(value.AchievementsUnlocked.Value);
			}
			if (value.FriendRequests != null)
			{
				writer.WritePropertyName("friend_requests");
				writer.WriteBoolean(value.FriendRequests.Value);
			}
			if (value.GameInvites != null)
			{
				writer.WritePropertyName("game_invites");
				writer.WriteBoolean(value.GameInvites.Value);
			}
			if (value.GameUpdates != null)
			{
				writer.WritePropertyName("game_updates");
				writer.WriteBoolean(value.GameUpdates.Value);
			}
			if (value.Mentions != null)
			{
				writer.WritePropertyName("mentions");
				writer.WriteBoolean(value.Mentions.Value);
			}
			if (value.Messages != null)
			{
				writer.WritePropertyName("messages");
				writer.WriteBoolean(value.Messages.Value);
			}
			writer.WriteEndObject();
		}

		internal static Reaction ReadReaction(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new Reaction();
			IHaivenJsonNode member;
			if (node.TryGetProperty("count", out member))
				value.Count = HaivenJsonRead.NullableInt64(member, "Reaction.count");
			if (node.TryGetProperty("emoji", out member))
				value.Emoji = HaivenJsonRead.IsNull(member) ? null : ReadEmoji(member, "Reaction.emoji");
			if (node.TryGetProperty("me", out member))
				value.Me = HaivenJsonRead.NullableBoolean(member, "Reaction.me");
			if (node.TryGetProperty("users", out member))
				value.Users = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<Reactor>(member, "Reaction.users", (node, path) => ReadReactor(node, path));
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, Reaction value)
		{
			writer.WriteStartObject();
			if (value.Count != null)
			{
				writer.WritePropertyName("count");
				writer.WriteNumber(value.Count.Value);
			}
			if (value.Emoji != null)
			{
				writer.WritePropertyName("emoji");
				RestJson.Write(writer, value.Emoji);
			}
			if (value.Me != null)
			{
				writer.WritePropertyName("me");
				writer.WriteBoolean(value.Me.Value);
			}
			if (value.Users != null)
			{
				writer.WritePropertyName("users");
				writer.WriteStartArray();
				foreach (var item0 in value.Users)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static Reactor ReadReactor(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new Reactor();
			IHaivenJsonNode member;
			if (node.TryGetProperty("displayName", out member))
				value.DisplayName = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Reactor.displayName");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Reactor.id");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, Reactor value)
		{
			writer.WriteStartObject();
			if (value.DisplayName != null)
			{
				writer.WritePropertyName("displayName");
				writer.WriteString(value.DisplayName);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			writer.WriteEndObject();
		}

		internal static ReenableRequest ReadReenableRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ReenableRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("ticket", out member))
				value.Ticket = HaivenJsonRead.String(member, "ReenableRequest.ticket");
			else
				throw HaivenJsonRead.Missing("ReenableRequest.ticket");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ReenableRequest value)
		{
			writer.WriteStartObject();
			if (value.Ticket != null)
			{
				writer.WritePropertyName("ticket");
				writer.WriteString(value.Ticket);
			}
			writer.WriteEndObject();
		}

		internal static ReferralResponse ReadReferralResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ReferralResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("code", out member))
				value.Code = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ReferralResponse.code");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ReferralResponse value)
		{
			writer.WriteStartObject();
			if (value.Code != null)
			{
				writer.WritePropertyName("code");
				writer.WriteString(value.Code);
			}
			writer.WriteEndObject();
		}

		internal static RefreshRequest ReadRefreshRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new RefreshRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("refreshToken", out member))
				value.RefreshToken = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RefreshRequest.refreshToken");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, RefreshRequest value)
		{
			writer.WriteStartObject();
			if (value.RefreshToken != null)
			{
				writer.WritePropertyName("refreshToken");
				writer.WriteString(value.RefreshToken);
			}
			writer.WriteEndObject();
		}

		internal static RemovedFriend ReadRemovedFriend(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new RemovedFriend();
			IHaivenJsonNode member;
			if (node.TryGetProperty("friendId", out member))
				value.FriendId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RemovedFriend.friendId");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, RemovedFriend value)
		{
			writer.WriteStartObject();
			if (value.FriendId != null)
			{
				writer.WritePropertyName("friendId");
				writer.WriteString(value.FriendId);
			}
			writer.WriteEndObject();
		}

		internal static ReportRequest ReadReportRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ReportRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("details", out member))
				value.Details = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ReportRequest.details");
			if (node.TryGetProperty("reason", out member))
				value.Reason = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ReportRequest.reason");
			if (node.TryGetProperty("reportedId", out member))
				value.ReportedId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ReportRequest.reportedId");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ReportRequest value)
		{
			writer.WriteStartObject();
			if (value.Details != null)
			{
				writer.WritePropertyName("details");
				writer.WriteString(value.Details);
			}
			if (value.Reason != null)
			{
				writer.WritePropertyName("reason");
				writer.WriteString(value.Reason);
			}
			if (value.ReportedId != null)
			{
				writer.WritePropertyName("reportedId");
				writer.WriteString(value.ReportedId);
			}
			writer.WriteEndObject();
		}

		internal static ReportTelemetryErrorRequest ReadReportTelemetryErrorRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ReportTelemetryErrorRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("annotations", out member))
				value.Annotations = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<TelemetryAnnotation>(member, "ReportTelemetryErrorRequest.annotations", (node, path) => ReadTelemetryAnnotation(node, path));
			if (node.TryGetProperty("error", out member))
				value.Error = HaivenJsonRead.IsNull(member) ? null : ReadTelemetryError(member, "ReportTelemetryErrorRequest.error");
			if (node.TryGetProperty("eventId", out member))
				value.EventId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ReportTelemetryErrorRequest.eventId");
			if (node.TryGetProperty("occurredAt", out member))
				value.OccurredAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ReportTelemetryErrorRequest.occurredAt");
			if (node.TryGetProperty("runtime", out member))
				value.Runtime = HaivenJsonRead.IsNull(member) ? null : ReadAnalyticsContext(member, "ReportTelemetryErrorRequest.runtime");
			if (node.TryGetProperty("sessionId", out member))
				value.SessionId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ReportTelemetryErrorRequest.sessionId");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ReportTelemetryErrorRequest value)
		{
			writer.WriteStartObject();
			if (value.Annotations != null)
			{
				writer.WritePropertyName("annotations");
				writer.WriteStartArray();
				foreach (var item0 in value.Annotations)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.Error != null)
			{
				writer.WritePropertyName("error");
				RestJson.Write(writer, value.Error);
			}
			if (value.EventId != null)
			{
				writer.WritePropertyName("eventId");
				writer.WriteString(value.EventId);
			}
			if (value.OccurredAt != null)
			{
				writer.WritePropertyName("occurredAt");
				writer.WriteString(value.OccurredAt);
			}
			if (value.Runtime != null)
			{
				writer.WritePropertyName("runtime");
				RestJson.Write(writer, value.Runtime);
			}
			if (value.SessionId != null)
			{
				writer.WritePropertyName("sessionId");
				writer.WriteString(value.SessionId);
			}
			writer.WriteEndObject();
		}

		internal static ReportTelemetryErrorResponse ReadReportTelemetryErrorResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ReportTelemetryErrorResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("accepted", out member))
				value.Accepted = HaivenJsonRead.NullableBoolean(member, "ReportTelemetryErrorResponse.accepted");
			if (node.TryGetProperty("duplicate", out member))
				value.Duplicate = HaivenJsonRead.NullableBoolean(member, "ReportTelemetryErrorResponse.duplicate");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ReportTelemetryErrorResponse value)
		{
			writer.WriteStartObject();
			if (value.Accepted != null)
			{
				writer.WritePropertyName("accepted");
				writer.WriteBoolean(value.Accepted.Value);
			}
			if (value.Duplicate != null)
			{
				writer.WritePropertyName("duplicate");
				writer.WriteBoolean(value.Duplicate.Value);
			}
			writer.WriteEndObject();
		}

		internal static RequestAccessRequest ReadRequestAccessRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new RequestAccessRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("locale", out member))
				value.Locale = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RequestAccessRequest.locale");
			if (node.TryGetProperty("parentEmail", out member))
				value.ParentEmail = HaivenJsonRead.String(member, "RequestAccessRequest.parentEmail");
			else
				throw HaivenJsonRead.Missing("RequestAccessRequest.parentEmail");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, RequestAccessRequest value)
		{
			writer.WriteStartObject();
			if (value.Locale != null)
			{
				writer.WritePropertyName("locale");
				writer.WriteString(value.Locale);
			}
			if (value.ParentEmail != null)
			{
				writer.WritePropertyName("parentEmail");
				writer.WriteString(value.ParentEmail);
			}
			writer.WriteEndObject();
		}

		internal static Requirements ReadRequirements(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new Requirements();
			IHaivenJsonNode member;
			if (node.TryGetProperty("graphics", out member))
				value.Graphics = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Requirements.graphics");
			if (node.TryGetProperty("memory", out member))
				value.Memory = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Requirements.memory");
			if (node.TryGetProperty("notes", out member))
				value.Notes = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Requirements.notes");
			if (node.TryGetProperty("osDescription", out member))
				value.OsDescription = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Requirements.osDescription");
			if (node.TryGetProperty("processor", out member))
				value.Processor = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Requirements.processor");
			if (node.TryGetProperty("storage", out member))
				value.Storage = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Requirements.storage");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, Requirements value)
		{
			writer.WriteStartObject();
			if (value.Graphics != null)
			{
				writer.WritePropertyName("graphics");
				writer.WriteString(value.Graphics);
			}
			if (value.Memory != null)
			{
				writer.WritePropertyName("memory");
				writer.WriteString(value.Memory);
			}
			if (value.Notes != null)
			{
				writer.WritePropertyName("notes");
				writer.WriteString(value.Notes);
			}
			if (value.OsDescription != null)
			{
				writer.WritePropertyName("osDescription");
				writer.WriteString(value.OsDescription);
			}
			if (value.Processor != null)
			{
				writer.WritePropertyName("processor");
				writer.WriteString(value.Processor);
			}
			if (value.Storage != null)
			{
				writer.WritePropertyName("storage");
				writer.WriteString(value.Storage);
			}
			writer.WriteEndObject();
		}

		internal static ResendConfirmationCodeRequest ReadResendConfirmationCodeRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ResendConfirmationCodeRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("email", out member))
				value.Email = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ResendConfirmationCodeRequest.email");
			if (node.TryGetProperty("secret", out member))
				value.Secret = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ResendConfirmationCodeRequest.secret");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ResendConfirmationCodeRequest value)
		{
			writer.WriteStartObject();
			if (value.Email != null)
			{
				writer.WritePropertyName("email");
				writer.WriteString(value.Email);
			}
			if (value.Secret != null)
			{
				writer.WritePropertyName("secret");
				writer.WriteString(value.Secret);
			}
			writer.WriteEndObject();
		}

		internal static ResendConfirmationCodeResponse ReadResendConfirmationCodeResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ResendConfirmationCodeResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("secret", out member))
				value.Secret = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ResendConfirmationCodeResponse.secret");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ResendConfirmationCodeResponse value)
		{
			writer.WriteStartObject();
			if (value.Secret != null)
			{
				writer.WritePropertyName("secret");
				writer.WriteString(value.Secret);
			}
			writer.WriteEndObject();
		}

		internal static ReservePurchaseRequest ReadReservePurchaseRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ReservePurchaseRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("purchaseRevision", out member))
				value.PurchaseRevision = HaivenJsonRead.NullableInt64(member, "ReservePurchaseRequest.purchaseRevision");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ReservePurchaseRequest value)
		{
			writer.WriteStartObject();
			if (value.PurchaseRevision != null)
			{
				writer.WritePropertyName("purchaseRevision");
				writer.WriteNumber(value.PurchaseRevision.Value);
			}
			writer.WriteEndObject();
		}

		internal static RespondToChallengeRequest ReadRespondToChallengeRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new RespondToChallengeRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("challengeName", out member))
				value.ChallengeName = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RespondToChallengeRequest.challengeName");
			if (node.TryGetProperty("continuationToken", out member))
				value.ContinuationToken = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RespondToChallengeRequest.continuationToken");
			if (node.TryGetProperty("responses", out member))
				value.Responses = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.Map<string>(member, "RespondToChallengeRequest.responses", (node, path) => HaivenJsonRead.String(node, path));
			if (node.TryGetProperty("session", out member))
				value.Session = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RespondToChallengeRequest.session");
			if (node.TryGetProperty("username", out member))
				value.Username = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RespondToChallengeRequest.username");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, RespondToChallengeRequest value)
		{
			writer.WriteStartObject();
			if (value.ChallengeName != null)
			{
				writer.WritePropertyName("challengeName");
				writer.WriteString(value.ChallengeName);
			}
			if (value.ContinuationToken != null)
			{
				writer.WritePropertyName("continuationToken");
				writer.WriteString(value.ContinuationToken);
			}
			if (value.Responses != null)
			{
				writer.WritePropertyName("responses");
				writer.WriteStartObject();
				foreach (var entry0 in value.Responses)
				{
					writer.WritePropertyName(entry0.Key);
					writer.WriteString(entry0.Value);
				}
				writer.WriteEndObject();
			}
			if (value.Session != null)
			{
				writer.WritePropertyName("session");
				writer.WriteString(value.Session);
			}
			if (value.Username != null)
			{
				writer.WritePropertyName("username");
				writer.WriteString(value.Username);
			}
			writer.WriteEndObject();
		}

		internal static RewardClaimResponse ReadRewardClaimResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new RewardClaimResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("claimId", out member))
				value.ClaimId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RewardClaimResponse.claimId");
			if (node.TryGetProperty("claimedAt", out member))
				value.ClaimedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RewardClaimResponse.claimedAt");
			if (node.TryGetProperty("confirmation", out member))
				value.Confirmation = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RewardClaimResponse.confirmation");
			if (node.TryGetProperty("confirmedAt", out member))
				value.ConfirmedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RewardClaimResponse.confirmedAt");
			if (node.TryGetProperty("integrationId", out member))
				value.IntegrationId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RewardClaimResponse.integrationId");
			if (node.TryGetProperty("rewardRef", out member))
				value.RewardRef = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RewardClaimResponse.rewardRef");
			if (node.TryGetProperty("sandbox", out member))
				value.Sandbox = HaivenJsonRead.NullableBoolean(member, "RewardClaimResponse.sandbox");
			if (node.TryGetProperty("status", out member))
				value.Status = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RewardClaimResponse.status");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, RewardClaimResponse value)
		{
			writer.WriteStartObject();
			if (value.ClaimId != null)
			{
				writer.WritePropertyName("claimId");
				writer.WriteString(value.ClaimId);
			}
			if (value.ClaimedAt != null)
			{
				writer.WritePropertyName("claimedAt");
				writer.WriteString(value.ClaimedAt);
			}
			if (value.Confirmation != null)
			{
				writer.WritePropertyName("confirmation");
				writer.WriteString(value.Confirmation);
			}
			if (value.ConfirmedAt != null)
			{
				writer.WritePropertyName("confirmedAt");
				writer.WriteString(value.ConfirmedAt);
			}
			if (value.IntegrationId != null)
			{
				writer.WritePropertyName("integrationId");
				writer.WriteString(value.IntegrationId);
			}
			if (value.RewardRef != null)
			{
				writer.WritePropertyName("rewardRef");
				writer.WriteString(value.RewardRef);
			}
			if (value.Sandbox != null)
			{
				writer.WritePropertyName("sandbox");
				writer.WriteBoolean(value.Sandbox.Value);
			}
			if (value.Status != null)
			{
				writer.WritePropertyName("status");
				writer.WriteString(value.Status);
			}
			writer.WriteEndObject();
		}

		internal static RewardEligibilityResponse ReadRewardEligibilityResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new RewardEligibilityResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("asOf", out member))
				value.AsOf = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RewardEligibilityResponse.asOf");
			if (node.TryGetProperty("basis", out member))
				value.Basis = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RewardEligibilityResponse.basis");
			if (node.TryGetProperty("eligible", out member))
				value.Eligible = HaivenJsonRead.NullableBoolean(member, "RewardEligibilityResponse.eligible");
			if (node.TryGetProperty("projectionVersion", out member))
				value.ProjectionVersion = HaivenJsonRead.NullableInt64(member, "RewardEligibilityResponse.projectionVersion");
			if (node.TryGetProperty("sandbox", out member))
				value.Sandbox = HaivenJsonRead.NullableBoolean(member, "RewardEligibilityResponse.sandbox");
			if (node.TryGetProperty("statuses", out member))
				value.Statuses = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<PlayerStatus>(member, "RewardEligibilityResponse.statuses", (node, path) => ReadPlayerStatus(node, path));
			if (node.TryGetProperty("subscriptionValidTo", out member))
				value.SubscriptionValidTo = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RewardEligibilityResponse.subscriptionValidTo");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, RewardEligibilityResponse value)
		{
			writer.WriteStartObject();
			if (value.AsOf != null)
			{
				writer.WritePropertyName("asOf");
				writer.WriteString(value.AsOf);
			}
			if (value.Basis != null)
			{
				writer.WritePropertyName("basis");
				writer.WriteString(value.Basis);
			}
			if (value.Eligible != null)
			{
				writer.WritePropertyName("eligible");
				writer.WriteBoolean(value.Eligible.Value);
			}
			if (value.ProjectionVersion != null)
			{
				writer.WritePropertyName("projectionVersion");
				writer.WriteNumber(value.ProjectionVersion.Value);
			}
			if (value.Sandbox != null)
			{
				writer.WritePropertyName("sandbox");
				writer.WriteBoolean(value.Sandbox.Value);
			}
			if (value.Statuses != null)
			{
				writer.WritePropertyName("statuses");
				writer.WriteStartArray();
				foreach (var item0 in value.Statuses)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.SubscriptionValidTo != null)
			{
				writer.WritePropertyName("subscriptionValidTo");
				writer.WriteString(value.SubscriptionValidTo);
			}
			writer.WriteEndObject();
		}

		internal static Role ReadRole(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new Role();
			IHaivenJsonNode member;
			if (node.TryGetProperty("appId", out member))
				value.AppId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Role.appId");
			if (node.TryGetProperty("color", out member))
				value.Color = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Role.color");
			if (node.TryGetProperty("communityId", out member))
				value.CommunityId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Role.communityId");
			if (node.TryGetProperty("createdAt", out member))
				value.CreatedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Role.createdAt");
			if (node.TryGetProperty("icon", out member))
				value.Icon = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Role.icon");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Role.id");
			if (node.TryGetProperty("isSystem", out member))
				value.IsSystem = HaivenJsonRead.NullableBoolean(member, "Role.isSystem");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Role.name");
			if (node.TryGetProperty("permissions", out member))
				value.Permissions = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<string>(member, "Role.permissions", (node, path) => HaivenJsonRead.String(node, path));
			if (node.TryGetProperty("studioId", out member))
				value.StudioId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Role.studioId");
			if (node.TryGetProperty("updatedAt", out member))
				value.UpdatedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Role.updatedAt");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, Role value)
		{
			writer.WriteStartObject();
			if (value.AppId != null)
			{
				writer.WritePropertyName("appId");
				writer.WriteString(value.AppId);
			}
			if (value.Color != null)
			{
				writer.WritePropertyName("color");
				writer.WriteString(value.Color);
			}
			if (value.CommunityId != null)
			{
				writer.WritePropertyName("communityId");
				writer.WriteString(value.CommunityId);
			}
			if (value.CreatedAt != null)
			{
				writer.WritePropertyName("createdAt");
				writer.WriteString(value.CreatedAt);
			}
			if (value.Icon != null)
			{
				writer.WritePropertyName("icon");
				writer.WriteString(value.Icon);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.IsSystem != null)
			{
				writer.WritePropertyName("isSystem");
				writer.WriteBoolean(value.IsSystem.Value);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.Permissions != null)
			{
				writer.WritePropertyName("permissions");
				writer.WriteStartArray();
				foreach (var item0 in value.Permissions)
				{
					writer.WriteString(item0);
				}
				writer.WriteEndArray();
			}
			if (value.StudioId != null)
			{
				writer.WritePropertyName("studioId");
				writer.WriteString(value.StudioId);
			}
			if (value.UpdatedAt != null)
			{
				writer.WritePropertyName("updatedAt");
				writer.WriteString(value.UpdatedAt);
			}
			writer.WriteEndObject();
		}

		internal static Roster ReadRoster(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new Roster();
			IHaivenJsonNode member;
			if (node.TryGetProperty("chatChannelId", out member))
				value.ChatChannelId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Roster.chatChannelId");
			if (node.TryGetProperty("globalChats", out member))
				value.GlobalChats = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<GlobalChat>(member, "Roster.globalChats", (node, path) => ReadGlobalChat(node, path));
			if (node.TryGetProperty("hostUserId", out member))
				value.HostUserId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Roster.hostUserId");
			if (node.TryGetProperty("joinCode", out member))
				value.JoinCode = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Roster.joinCode");
			if (node.TryGetProperty("joinPayload", out member))
				value.JoinPayload = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Roster.joinPayload");
			if (node.TryGetProperty("maxMembers", out member))
				value.MaxMembers = HaivenJsonRead.NullableInt64(member, "Roster.maxMembers");
			if (node.TryGetProperty("memberChats", out member))
				value.MemberChats = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<MemberChat>(member, "Roster.memberChats", (node, path) => ReadMemberChat(node, path));
			if (node.TryGetProperty("members", out member))
				value.Members = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<RosterMember>(member, "Roster.members", (node, path) => ReadRosterMember(node, path));
			if (node.TryGetProperty("metadata", out member))
				value.Metadata = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.Map<string>(member, "Roster.metadata", (node, path) => HaivenJsonRead.String(node, path));
			if (node.TryGetProperty("relayPolicy", out member))
				value.RelayPolicy = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Roster.relayPolicy");
			if (node.TryGetProperty("sessionId", out member))
				value.SessionId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Roster.sessionId");
			if (node.TryGetProperty("state", out member))
				value.State = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Roster.state");
			if (node.TryGetProperty("visibility", out member))
				value.Visibility = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Roster.visibility");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, Roster value)
		{
			writer.WriteStartObject();
			if (value.ChatChannelId != null)
			{
				writer.WritePropertyName("chatChannelId");
				writer.WriteString(value.ChatChannelId);
			}
			if (value.GlobalChats != null)
			{
				writer.WritePropertyName("globalChats");
				writer.WriteStartArray();
				foreach (var item0 in value.GlobalChats)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.HostUserId != null)
			{
				writer.WritePropertyName("hostUserId");
				writer.WriteString(value.HostUserId);
			}
			if (value.JoinCode != null)
			{
				writer.WritePropertyName("joinCode");
				writer.WriteString(value.JoinCode);
			}
			if (value.JoinPayload != null)
			{
				writer.WritePropertyName("joinPayload");
				writer.WriteString(value.JoinPayload);
			}
			if (value.MaxMembers != null)
			{
				writer.WritePropertyName("maxMembers");
				writer.WriteNumber(value.MaxMembers.Value);
			}
			if (value.MemberChats != null)
			{
				writer.WritePropertyName("memberChats");
				writer.WriteStartArray();
				foreach (var item0 in value.MemberChats)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.Members != null)
			{
				writer.WritePropertyName("members");
				writer.WriteStartArray();
				foreach (var item0 in value.Members)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.Metadata != null)
			{
				writer.WritePropertyName("metadata");
				writer.WriteStartObject();
				foreach (var entry0 in value.Metadata)
				{
					writer.WritePropertyName(entry0.Key);
					writer.WriteString(entry0.Value);
				}
				writer.WriteEndObject();
			}
			if (value.RelayPolicy != null)
			{
				writer.WritePropertyName("relayPolicy");
				writer.WriteString(value.RelayPolicy);
			}
			if (value.SessionId != null)
			{
				writer.WritePropertyName("sessionId");
				writer.WriteString(value.SessionId);
			}
			if (value.State != null)
			{
				writer.WritePropertyName("state");
				writer.WriteString(value.State);
			}
			if (value.Visibility != null)
			{
				writer.WritePropertyName("visibility");
				writer.WriteString(value.Visibility);
			}
			writer.WriteEndObject();
		}

		internal static RosterMember ReadRosterMember(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new RosterMember();
			IHaivenJsonNode member;
			if (node.TryGetProperty("isHost", out member))
				value.IsHost = HaivenJsonRead.NullableBoolean(member, "RosterMember.isHost");
			if (node.TryGetProperty("participationId", out member))
				value.ParticipationId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RosterMember.participationId");
			if (node.TryGetProperty("state", out member))
				value.State = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RosterMember.state");
			if (node.TryGetProperty("userId", out member))
				value.UserId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RosterMember.userId");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, RosterMember value)
		{
			writer.WriteStartObject();
			if (value.IsHost != null)
			{
				writer.WritePropertyName("isHost");
				writer.WriteBoolean(value.IsHost.Value);
			}
			if (value.ParticipationId != null)
			{
				writer.WritePropertyName("participationId");
				writer.WriteString(value.ParticipationId);
			}
			if (value.State != null)
			{
				writer.WritePropertyName("state");
				writer.WriteString(value.State);
			}
			if (value.UserId != null)
			{
				writer.WritePropertyName("userId");
				writer.WriteString(value.UserId);
			}
			writer.WriteEndObject();
		}

		internal static RunResult ReadRunResult(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new RunResult();
			IHaivenJsonNode member;
			if (node.TryGetProperty("action", out member))
				value.Action = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RunResult.action");
			if (node.TryGetProperty("confidence", out member))
				value.Confidence = HaivenJsonRead.NullableDouble(member, "RunResult.confidence");
			if (node.TryGetProperty("detailsAvailable", out member))
				value.DetailsAvailable = HaivenJsonRead.NullableBoolean(member, "RunResult.detailsAvailable");
			if (node.TryGetProperty("durationMs", out member))
				value.DurationMs = HaivenJsonRead.NullableInt64(member, "RunResult.durationMs");
			if (node.TryGetProperty("engines", out member))
				value.Engines = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<EngineSnapshot>(member, "RunResult.engines", (node, path) => ReadEngineSnapshot(node, path));
			if (node.TryGetProperty("errorCode", out member))
				value.ErrorCode = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RunResult.errorCode");
			if (node.TryGetProperty("fusedSeverity", out member))
				value.FusedSeverity = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RunResult.fusedSeverity");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RunResult.id");
			if (node.TryGetProperty("matchedRuleId", out member))
				value.MatchedRuleId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RunResult.matchedRuleId");
			if (node.TryGetProperty("policySeverity", out member))
				value.PolicySeverity = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RunResult.policySeverity");
			if (node.TryGetProperty("reasonCodes", out member))
				value.ReasonCodes = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<string>(member, "RunResult.reasonCodes", (node, path) => HaivenJsonRead.String(node, path));
			if (node.TryGetProperty("reviewRequired", out member))
				value.ReviewRequired = HaivenJsonRead.NullableBoolean(member, "RunResult.reviewRequired");
			if (node.TryGetProperty("status", out member))
				value.Status = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "RunResult.status");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, RunResult value)
		{
			writer.WriteStartObject();
			if (value.Action != null)
			{
				writer.WritePropertyName("action");
				writer.WriteString(value.Action);
			}
			if (value.Confidence != null)
			{
				writer.WritePropertyName("confidence");
				writer.WriteNumber(value.Confidence.Value);
			}
			if (value.DetailsAvailable != null)
			{
				writer.WritePropertyName("detailsAvailable");
				writer.WriteBoolean(value.DetailsAvailable.Value);
			}
			if (value.DurationMs != null)
			{
				writer.WritePropertyName("durationMs");
				writer.WriteNumber(value.DurationMs.Value);
			}
			if (value.Engines != null)
			{
				writer.WritePropertyName("engines");
				writer.WriteStartArray();
				foreach (var item0 in value.Engines)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.ErrorCode != null)
			{
				writer.WritePropertyName("errorCode");
				writer.WriteString(value.ErrorCode);
			}
			if (value.FusedSeverity != null)
			{
				writer.WritePropertyName("fusedSeverity");
				writer.WriteString(value.FusedSeverity);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.MatchedRuleId != null)
			{
				writer.WritePropertyName("matchedRuleId");
				writer.WriteString(value.MatchedRuleId);
			}
			if (value.PolicySeverity != null)
			{
				writer.WritePropertyName("policySeverity");
				writer.WriteString(value.PolicySeverity);
			}
			if (value.ReasonCodes != null)
			{
				writer.WritePropertyName("reasonCodes");
				writer.WriteStartArray();
				foreach (var item0 in value.ReasonCodes)
				{
					writer.WriteString(item0);
				}
				writer.WriteEndArray();
			}
			if (value.ReviewRequired != null)
			{
				writer.WritePropertyName("reviewRequired");
				writer.WriteBoolean(value.ReviewRequired.Value);
			}
			if (value.Status != null)
			{
				writer.WritePropertyName("status");
				writer.WriteString(value.Status);
			}
			writer.WriteEndObject();
		}

		internal static Scanning ReadScanning(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new Scanning();
			IHaivenJsonNode member;
			if (node.TryGetProperty("status", out member))
				value.Status = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Scanning.status");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, Scanning value)
		{
			writer.WriteStartObject();
			if (value.Status != null)
			{
				writer.WritePropertyName("status");
				writer.WriteString(value.Status);
			}
			writer.WriteEndObject();
		}

		internal static ScreenshotItem ReadScreenshotItem(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ScreenshotItem();
			IHaivenJsonNode member;
			if (node.TryGetProperty("displayOrder", out member))
				value.DisplayOrder = HaivenJsonRead.NullableInt64(member, "ScreenshotItem.displayOrder");
			if (node.TryGetProperty("fullPath", out member))
				value.FullPath = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ScreenshotItem.fullPath");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ScreenshotItem.id");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ScreenshotItem value)
		{
			writer.WriteStartObject();
			if (value.DisplayOrder != null)
			{
				writer.WritePropertyName("displayOrder");
				writer.WriteNumber(value.DisplayOrder.Value);
			}
			if (value.FullPath != null)
			{
				writer.WritePropertyName("fullPath");
				writer.WriteString(value.FullPath);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			writer.WriteEndObject();
		}

		internal static SearchMatchResponse ReadSearchMatchResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SearchMatchResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("match", out member))
				value.Match = HaivenJsonRead.NullableBoolean(member, "SearchMatchResponse.match");
			if (node.TryGetProperty("mode", out member))
				value.Mode = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SearchMatchResponse.mode");
			if (node.TryGetProperty("query", out member))
				value.Query = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SearchMatchResponse.query");
			if (node.TryGetProperty("queryMS", out member))
				value.QueryMS = HaivenJsonRead.NullableInt64(member, "SearchMatchResponse.queryMS");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SearchMatchResponse value)
		{
			writer.WriteStartObject();
			if (value.Match != null)
			{
				writer.WritePropertyName("match");
				writer.WriteBoolean(value.Match.Value);
			}
			if (value.Mode != null)
			{
				writer.WritePropertyName("mode");
				writer.WriteString(value.Mode);
			}
			if (value.Query != null)
			{
				writer.WritePropertyName("query");
				writer.WriteString(value.Query);
			}
			if (value.QueryMS != null)
			{
				writer.WritePropertyName("queryMS");
				writer.WriteNumber(value.QueryMS.Value);
			}
			writer.WriteEndObject();
		}

		internal static SendChallengeEmailRequest ReadSendChallengeEmailRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SendChallengeEmailRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("email", out member))
				value.Email = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SendChallengeEmailRequest.email");
			if (node.TryGetProperty("locale", out member))
				value.Locale = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SendChallengeEmailRequest.locale");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SendChallengeEmailRequest value)
		{
			writer.WriteStartObject();
			if (value.Email != null)
			{
				writer.WritePropertyName("email");
				writer.WriteString(value.Email);
			}
			if (value.Locale != null)
			{
				writer.WritePropertyName("locale");
				writer.WriteString(value.Locale);
			}
			writer.WriteEndObject();
		}

		internal static SendMessageRequest ReadSendMessageRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SendMessageRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("channelId", out member))
				value.ChannelId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SendMessageRequest.channelId");
			if (node.TryGetProperty("clientMessageId", out member))
				value.ClientMessageId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SendMessageRequest.clientMessageId");
			if (node.TryGetProperty("content", out member))
				value.Content = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SendMessageRequest.content");
			if (node.TryGetProperty("parentMessageId", out member))
				value.ParentMessageId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SendMessageRequest.parentMessageId");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SendMessageRequest value)
		{
			writer.WriteStartObject();
			if (value.ChannelId != null)
			{
				writer.WritePropertyName("channelId");
				writer.WriteString(value.ChannelId);
			}
			if (value.ClientMessageId != null)
			{
				writer.WritePropertyName("clientMessageId");
				writer.WriteString(value.ClientMessageId);
			}
			if (value.Content != null)
			{
				writer.WritePropertyName("content");
				writer.WriteString(value.Content);
			}
			if (value.ParentMessageId != null)
			{
				writer.WritePropertyName("parentMessageId");
				writer.WriteString(value.ParentMessageId);
			}
			writer.WriteEndObject();
		}

		internal static ServerClaimRewardRequest ReadServerClaimRewardRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ServerClaimRewardRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("claimId", out member))
				value.ClaimId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ServerClaimRewardRequest.claimId");
			if (node.TryGetProperty("rewardRef", out member))
				value.RewardRef = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ServerClaimRewardRequest.rewardRef");
			if (node.TryGetProperty("status", out member))
				value.Status = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ServerClaimRewardRequest.status");
			if (node.TryGetProperty("userId", out member))
				value.UserId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ServerClaimRewardRequest.userId");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ServerClaimRewardRequest value)
		{
			writer.WriteStartObject();
			if (value.ClaimId != null)
			{
				writer.WritePropertyName("claimId");
				writer.WriteString(value.ClaimId);
			}
			if (value.RewardRef != null)
			{
				writer.WritePropertyName("rewardRef");
				writer.WriteString(value.RewardRef);
			}
			if (value.Status != null)
			{
				writer.WritePropertyName("status");
				writer.WriteString(value.Status);
			}
			if (value.UserId != null)
			{
				writer.WritePropertyName("userId");
				writer.WriteString(value.UserId);
			}
			writer.WriteEndObject();
		}

		internal static SessionInfo ReadSessionInfo(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SessionInfo();
			IHaivenJsonNode member;
			if (node.TryGetProperty("ageCategory", out member))
				value.AgeCategory = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SessionInfo.ageCategory");
			if (node.TryGetProperty("ageStatus", out member))
				value.AgeStatus = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SessionInfo.ageStatus");
			if (node.TryGetProperty("hasApproverEmail", out member))
				value.HasApproverEmail = HaivenJsonRead.NullableBoolean(member, "SessionInfo.hasApproverEmail");
			if (node.TryGetProperty("managedBy", out member))
				value.ManagedBy = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SessionInfo.managedBy");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SessionInfo value)
		{
			writer.WriteStartObject();
			if (value.AgeCategory != null)
			{
				writer.WritePropertyName("ageCategory");
				writer.WriteString(value.AgeCategory);
			}
			if (value.AgeStatus != null)
			{
				writer.WritePropertyName("ageStatus");
				writer.WriteString(value.AgeStatus);
			}
			if (value.HasApproverEmail != null)
			{
				writer.WritePropertyName("hasApproverEmail");
				writer.WriteBoolean(value.HasApproverEmail.Value);
			}
			if (value.ManagedBy != null)
			{
				writer.WritePropertyName("managedBy");
				writer.WriteString(value.ManagedBy);
			}
			writer.WriteEndObject();
		}

		internal static SessionList ReadSessionList(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SessionList();
			IHaivenJsonNode member;
			if (node.TryGetProperty("cursor", out member))
				value.Cursor = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SessionList.cursor");
			if (node.TryGetProperty("items", out member))
				value.Items = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<ListedSession>(member, "SessionList.items", (node, path) => ReadListedSession(node, path));
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SessionList value)
		{
			writer.WriteStartObject();
			if (value.Cursor != null)
			{
				writer.WritePropertyName("cursor");
				writer.WriteString(value.Cursor);
			}
			if (value.Items != null)
			{
				writer.WritePropertyName("items");
				writer.WriteStartArray();
				foreach (var item0 in value.Items)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static SessionResponse ReadSessionResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SessionResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("client", out member))
				value.Client = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SessionResponse.client");
			if (node.TryGetProperty("createdAt", out member))
				value.CreatedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SessionResponse.createdAt");
			if (node.TryGetProperty("current", out member))
				value.Current = HaivenJsonRead.NullableBoolean(member, "SessionResponse.current");
			if (node.TryGetProperty("device", out member))
				value.Device = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SessionResponse.device");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SessionResponse.id");
			if (node.TryGetProperty("ip", out member))
				value.Ip = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SessionResponse.ip");
			if (node.TryGetProperty("os", out member))
				value.Os = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SessionResponse.os");
			if (node.TryGetProperty("userAgent", out member))
				value.UserAgent = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SessionResponse.userAgent");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SessionResponse value)
		{
			writer.WriteStartObject();
			if (value.Client != null)
			{
				writer.WritePropertyName("client");
				writer.WriteString(value.Client);
			}
			if (value.CreatedAt != null)
			{
				writer.WritePropertyName("createdAt");
				writer.WriteString(value.CreatedAt);
			}
			if (value.Current != null)
			{
				writer.WritePropertyName("current");
				writer.WriteBoolean(value.Current.Value);
			}
			if (value.Device != null)
			{
				writer.WritePropertyName("device");
				writer.WriteString(value.Device);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Ip != null)
			{
				writer.WritePropertyName("ip");
				writer.WriteString(value.Ip);
			}
			if (value.Os != null)
			{
				writer.WritePropertyName("os");
				writer.WriteString(value.Os);
			}
			if (value.UserAgent != null)
			{
				writer.WritePropertyName("userAgent");
				writer.WriteString(value.UserAgent);
			}
			writer.WriteEndObject();
		}

		internal static SetStatusRequest ReadSetStatusRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SetStatusRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("emoji", out member))
				value.Emoji = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SetStatusRequest.emoji");
			if (node.TryGetProperty("expiresAt", out member))
				value.ExpiresAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SetStatusRequest.expiresAt");
			if (node.TryGetProperty("text", out member))
				value.Text = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SetStatusRequest.text");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SetStatusRequest value)
		{
			writer.WriteStartObject();
			if (value.Emoji != null)
			{
				writer.WritePropertyName("emoji");
				writer.WriteString(value.Emoji);
			}
			if (value.ExpiresAt != null)
			{
				writer.WritePropertyName("expiresAt");
				writer.WriteString(value.ExpiresAt);
			}
			if (value.Text != null)
			{
				writer.WritePropertyName("text");
				writer.WriteString(value.Text);
			}
			writer.WriteEndObject();
		}

		internal static SetUpPasswordRequest ReadSetUpPasswordRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SetUpPasswordRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("email", out member))
				value.Email = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SetUpPasswordRequest.email");
			if (node.TryGetProperty("password", out member))
				value.Password = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SetUpPasswordRequest.password");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SetUpPasswordRequest value)
		{
			writer.WriteStartObject();
			if (value.Email != null)
			{
				writer.WritePropertyName("email");
				writer.WriteString(value.Email);
			}
			if (value.Password != null)
			{
				writer.WritePropertyName("password");
				writer.WriteString(value.Password);
			}
			writer.WriteEndObject();
		}

		internal static Shelf ReadShelf(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new Shelf();
			IHaivenJsonNode member;
			if (node.TryGetProperty("apps", out member))
				value.Apps = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<StoreCard>(member, "Shelf.apps", (node, path) => ReadStoreCard(node, path));
			if (node.TryGetProperty("description", out member))
				value.Description = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Shelf.description");
			if (node.TryGetProperty("key", out member))
				value.Key = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Shelf.key");
			if (node.TryGetProperty("tagId", out member))
				value.TagId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Shelf.tagId");
			if (node.TryGetProperty("title", out member))
				value.Title = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Shelf.title");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, Shelf value)
		{
			writer.WriteStartObject();
			if (value.Apps != null)
			{
				writer.WritePropertyName("apps");
				writer.WriteStartArray();
				foreach (var item0 in value.Apps)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.Description != null)
			{
				writer.WritePropertyName("description");
				writer.WriteString(value.Description);
			}
			if (value.Key != null)
			{
				writer.WritePropertyName("key");
				writer.WriteString(value.Key);
			}
			if (value.TagId != null)
			{
				writer.WritePropertyName("tagId");
				writer.WriteString(value.TagId);
			}
			if (value.Title != null)
			{
				writer.WritePropertyName("title");
				writer.WriteString(value.Title);
			}
			writer.WriteEndObject();
		}

		internal static SignInIdentity ReadSignInIdentity(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SignInIdentity();
			IHaivenJsonNode member;
			if (node.TryGetProperty("email", out member))
				value.Email = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignInIdentity.email");
			if (node.TryGetProperty("provider", out member))
				value.Provider = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignInIdentity.provider");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SignInIdentity value)
		{
			writer.WriteStartObject();
			if (value.Email != null)
			{
				writer.WritePropertyName("email");
				writer.WriteString(value.Email);
			}
			if (value.Provider != null)
			{
				writer.WritePropertyName("provider");
				writer.WriteString(value.Provider);
			}
			writer.WriteEndObject();
		}

		internal static SignInMethodsResponse ReadSignInMethodsResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SignInMethodsResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("hasPassword", out member))
				value.HasPassword = HaivenJsonRead.NullableBoolean(member, "SignInMethodsResponse.hasPassword");
			if (node.TryGetProperty("identities", out member))
				value.Identities = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<SignInIdentity>(member, "SignInMethodsResponse.identities", (node, path) => ReadSignInIdentity(node, path));
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SignInMethodsResponse value)
		{
			writer.WriteStartObject();
			if (value.HasPassword != null)
			{
				writer.WritePropertyName("hasPassword");
				writer.WriteBoolean(value.HasPassword.Value);
			}
			if (value.Identities != null)
			{
				writer.WritePropertyName("identities");
				writer.WriteStartArray();
				foreach (var item0 in value.Identities)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static SignInRefusedErrorResponse ReadSignInRefusedErrorResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SignInRefusedErrorResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("appealTicket", out member))
				value.AppealTicket = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignInRefusedErrorResponse.appealTicket");
			if (node.TryGetProperty("appealed", out member))
				value.Appealed = HaivenJsonRead.NullableBoolean(member, "SignInRefusedErrorResponse.appealed");
			if (node.TryGetProperty("bannedUntil", out member))
				value.BannedUntil = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignInRefusedErrorResponse.bannedUntil");
			if (node.TryGetProperty("code", out member))
				value.Code = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignInRefusedErrorResponse.code");
			if (node.TryGetProperty("message", out member))
				value.Message = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignInRefusedErrorResponse.message");
			if (node.TryGetProperty("permanent", out member))
				value.Permanent = HaivenJsonRead.NullableBoolean(member, "SignInRefusedErrorResponse.permanent");
			if (node.TryGetProperty("permission", out member))
				value.Permission = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignInRefusedErrorResponse.permission");
			if (node.TryGetProperty("reason", out member))
				value.Reason = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignInRefusedErrorResponse.reason");
			if (node.TryGetProperty("reenableTicket", out member))
				value.ReenableTicket = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignInRefusedErrorResponse.reenableTicket");
			if (node.TryGetProperty("requestId", out member))
				value.RequestId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignInRefusedErrorResponse.requestId");
			if (node.TryGetProperty("signInUrl", out member))
				value.SignInUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignInRefusedErrorResponse.signInUrl");
			if (node.TryGetProperty("status", out member))
				value.Status = HaivenJsonRead.NullableInt64(member, "SignInRefusedErrorResponse.status");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SignInRefusedErrorResponse value)
		{
			writer.WriteStartObject();
			if (value.AppealTicket != null)
			{
				writer.WritePropertyName("appealTicket");
				writer.WriteString(value.AppealTicket);
			}
			if (value.Appealed != null)
			{
				writer.WritePropertyName("appealed");
				writer.WriteBoolean(value.Appealed.Value);
			}
			if (value.BannedUntil != null)
			{
				writer.WritePropertyName("bannedUntil");
				writer.WriteString(value.BannedUntil);
			}
			if (value.Code != null)
			{
				writer.WritePropertyName("code");
				writer.WriteString(value.Code);
			}
			if (value.Message != null)
			{
				writer.WritePropertyName("message");
				writer.WriteString(value.Message);
			}
			if (value.Permanent != null)
			{
				writer.WritePropertyName("permanent");
				writer.WriteBoolean(value.Permanent.Value);
			}
			if (value.Permission != null)
			{
				writer.WritePropertyName("permission");
				writer.WriteString(value.Permission);
			}
			if (value.Reason != null)
			{
				writer.WritePropertyName("reason");
				writer.WriteString(value.Reason);
			}
			if (value.ReenableTicket != null)
			{
				writer.WritePropertyName("reenableTicket");
				writer.WriteString(value.ReenableTicket);
			}
			if (value.RequestId != null)
			{
				writer.WritePropertyName("requestId");
				writer.WriteString(value.RequestId);
			}
			if (value.SignInUrl != null)
			{
				writer.WritePropertyName("signInUrl");
				writer.WriteString(value.SignInUrl);
			}
			if (value.Status != null)
			{
				writer.WritePropertyName("status");
				writer.WriteNumber(value.Status.Value);
			}
			writer.WriteEndObject();
		}

		internal static SignupChallengeInfo ReadSignupChallengeInfo(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SignupChallengeInfo();
			IHaivenJsonNode member;
			if (node.TryGetProperty("childLiteAccessEnabled", out member))
				value.ChildLiteAccessEnabled = HaivenJsonRead.NullableBoolean(member, "SignupChallengeInfo.childLiteAccessEnabled");
			if (node.TryGetProperty("oneTimePassword", out member))
				value.OneTimePassword = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignupChallengeInfo.oneTimePassword");
			if (node.TryGetProperty("otpExpiresAt", out member))
				value.OtpExpiresAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignupChallengeInfo.otpExpiresAt");
			if (node.TryGetProperty("type", out member))
				value.Type = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignupChallengeInfo.type");
			if (node.TryGetProperty("url", out member))
				value.Url = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignupChallengeInfo.url");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SignupChallengeInfo value)
		{
			writer.WriteStartObject();
			if (value.ChildLiteAccessEnabled != null)
			{
				writer.WritePropertyName("childLiteAccessEnabled");
				writer.WriteBoolean(value.ChildLiteAccessEnabled.Value);
			}
			if (value.OneTimePassword != null)
			{
				writer.WritePropertyName("oneTimePassword");
				writer.WriteString(value.OneTimePassword);
			}
			if (value.OtpExpiresAt != null)
			{
				writer.WritePropertyName("otpExpiresAt");
				writer.WriteString(value.OtpExpiresAt);
			}
			if (value.Type != null)
			{
				writer.WritePropertyName("type");
				writer.WriteString(value.Type);
			}
			if (value.Url != null)
			{
				writer.WritePropertyName("url");
				writer.WriteString(value.Url);
			}
			writer.WriteEndObject();
		}

		internal static SignupRequest ReadSignupRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SignupRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("continuationToken", out member))
				value.ContinuationToken = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignupRequest.continuationToken");
			if (node.TryGetProperty("dateOfBirth", out member))
				value.DateOfBirth = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignupRequest.dateOfBirth");
			if (node.TryGetProperty("earlyAccessCode", out member))
				value.EarlyAccessCode = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignupRequest.earlyAccessCode");
			if (node.TryGetProperty("email", out member))
				value.Email = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignupRequest.email");
			if (node.TryGetProperty("eulaVersion", out member))
				value.EulaVersion = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignupRequest.eulaVersion");
			if (node.TryGetProperty("jurisdiction", out member))
				value.Jurisdiction = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignupRequest.jurisdiction");
			if (node.TryGetProperty("jurisdictionConfirmed", out member))
				value.JurisdictionConfirmed = HaivenJsonRead.NullableBoolean(member, "SignupRequest.jurisdictionConfirmed");
			if (node.TryGetProperty("marketingOptIn", out member))
				value.MarketingOptIn = HaivenJsonRead.NullableBoolean(member, "SignupRequest.marketingOptIn");
			if (node.TryGetProperty("password", out member))
				value.Password = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignupRequest.password");
			if (node.TryGetProperty("privacyPolicyVersion", out member))
				value.PrivacyPolicyVersion = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignupRequest.privacyPolicyVersion");
			if (node.TryGetProperty("referralCode", out member))
				value.ReferralCode = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignupRequest.referralCode");
			if (node.TryGetProperty("username", out member))
				value.Username = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignupRequest.username");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SignupRequest value)
		{
			writer.WriteStartObject();
			if (value.ContinuationToken != null)
			{
				writer.WritePropertyName("continuationToken");
				writer.WriteString(value.ContinuationToken);
			}
			if (value.DateOfBirth != null)
			{
				writer.WritePropertyName("dateOfBirth");
				writer.WriteString(value.DateOfBirth);
			}
			if (value.EarlyAccessCode != null)
			{
				writer.WritePropertyName("earlyAccessCode");
				writer.WriteString(value.EarlyAccessCode);
			}
			if (value.Email != null)
			{
				writer.WritePropertyName("email");
				writer.WriteString(value.Email);
			}
			if (value.EulaVersion != null)
			{
				writer.WritePropertyName("eulaVersion");
				writer.WriteString(value.EulaVersion);
			}
			if (value.Jurisdiction != null)
			{
				writer.WritePropertyName("jurisdiction");
				writer.WriteString(value.Jurisdiction);
			}
			if (value.JurisdictionConfirmed != null)
			{
				writer.WritePropertyName("jurisdictionConfirmed");
				writer.WriteBoolean(value.JurisdictionConfirmed.Value);
			}
			if (value.MarketingOptIn != null)
			{
				writer.WritePropertyName("marketingOptIn");
				writer.WriteBoolean(value.MarketingOptIn.Value);
			}
			if (value.Password != null)
			{
				writer.WritePropertyName("password");
				writer.WriteString(value.Password);
			}
			if (value.PrivacyPolicyVersion != null)
			{
				writer.WritePropertyName("privacyPolicyVersion");
				writer.WriteString(value.PrivacyPolicyVersion);
			}
			if (value.ReferralCode != null)
			{
				writer.WritePropertyName("referralCode");
				writer.WriteString(value.ReferralCode);
			}
			if (value.Username != null)
			{
				writer.WritePropertyName("username");
				writer.WriteString(value.Username);
			}
			writer.WriteEndObject();
		}

		internal static SignupResponse ReadSignupResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SignupResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("accessToken", out member))
				value.AccessToken = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignupResponse.accessToken");
			if (node.TryGetProperty("pendingChallenge", out member))
				value.PendingChallenge = HaivenJsonRead.IsNull(member) ? null : ReadSignupChallengeInfo(member, "SignupResponse.pendingChallenge");
			if (node.TryGetProperty("refreshToken", out member))
				value.RefreshToken = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignupResponse.refreshToken");
			if (node.TryGetProperty("username", out member))
				value.Username = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SignupResponse.username");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SignupResponse value)
		{
			writer.WriteStartObject();
			if (value.AccessToken != null)
			{
				writer.WritePropertyName("accessToken");
				writer.WriteString(value.AccessToken);
			}
			if (value.PendingChallenge != null)
			{
				writer.WritePropertyName("pendingChallenge");
				RestJson.Write(writer, value.PendingChallenge);
			}
			if (value.RefreshToken != null)
			{
				writer.WritePropertyName("refreshToken");
				writer.WriteString(value.RefreshToken);
			}
			if (value.Username != null)
			{
				writer.WritePropertyName("username");
				writer.WriteString(value.Username);
			}
			writer.WriteEndObject();
		}

		internal static Standing ReadStanding(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new Standing();
			IHaivenJsonNode member;
			if (node.TryGetProperty("dev", out member))
				value.Dev = HaivenJsonRead.IsNull(member) ? null : ReadDocumentState(member, "Standing.dev");
			if (node.TryGetProperty("privacy", out member))
				value.Privacy = HaivenJsonRead.IsNull(member) ? null : ReadDocumentState(member, "Standing.privacy");
			if (node.TryGetProperty("user", out member))
				value.User = HaivenJsonRead.IsNull(member) ? null : ReadDocumentState(member, "Standing.user");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, Standing value)
		{
			writer.WriteStartObject();
			if (value.Dev != null)
			{
				writer.WritePropertyName("dev");
				RestJson.Write(writer, value.Dev);
			}
			if (value.Privacy != null)
			{
				writer.WritePropertyName("privacy");
				RestJson.Write(writer, value.Privacy);
			}
			if (value.User != null)
			{
				writer.WritePropertyName("user");
				RestJson.Write(writer, value.User);
			}
			writer.WriteEndObject();
		}

		internal static StartFederatedLinkResponse ReadStartFederatedLinkResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new StartFederatedLinkResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("redirectUrl", out member))
				value.RedirectUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StartFederatedLinkResponse.redirectUrl");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, StartFederatedLinkResponse value)
		{
			writer.WriteStartObject();
			if (value.RedirectUrl != null)
			{
				writer.WritePropertyName("redirectUrl");
				writer.WriteString(value.RedirectUrl);
			}
			writer.WriteEndObject();
		}

		internal static Status ReadStatus(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new Status();
			IHaivenJsonNode member;
			if (node.TryGetProperty("emoji", out member))
				value.Emoji = HaivenJsonRead.IsNull(member) ? null : ReadEmoji(member, "Status.emoji");
			if (node.TryGetProperty("expiresAt", out member))
				value.ExpiresAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Status.expiresAt");
			if (node.TryGetProperty("text", out member))
				value.Text = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Status.text");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, Status value)
		{
			writer.WriteStartObject();
			if (value.Emoji != null)
			{
				writer.WritePropertyName("emoji");
				RestJson.Write(writer, value.Emoji);
			}
			if (value.ExpiresAt != null)
			{
				writer.WritePropertyName("expiresAt");
				writer.WriteString(value.ExpiresAt);
			}
			if (value.Text != null)
			{
				writer.WritePropertyName("text");
				writer.WriteString(value.Text);
			}
			writer.WriteEndObject();
		}

		internal static StoreApp ReadStoreApp(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new StoreApp();
			IHaivenJsonNode member;
			if (node.TryGetProperty("archived", out member))
				value.Archived = HaivenJsonRead.NullableBoolean(member, "StoreApp.archived");
			if (node.TryGetProperty("art", out member))
				value.Art = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StoreApp.art");
			if (node.TryGetProperty("featured", out member))
				value.Featured = HaivenJsonRead.NullableBoolean(member, "StoreApp.featured");
			if (node.TryGetProperty("following", out member))
				value.Following = HaivenJsonRead.NullableBoolean(member, "StoreApp.following");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StoreApp.id");
			if (node.TryGetProperty("isEarlyAccess", out member))
				value.IsEarlyAccess = HaivenJsonRead.NullableBoolean(member, "StoreApp.isEarlyAccess");
			if (node.TryGetProperty("links", out member))
				value.Links = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<ExternalLink>(member, "StoreApp.links", (node, path) => ReadExternalLink(node, path));
			if (node.TryGetProperty("longDescription", out member))
				value.LongDescription = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StoreApp.longDescription");
			if (node.TryGetProperty("media", out member))
				value.Media = HaivenJsonRead.IsNull(member) ? null : ReadAppMedia(member, "StoreApp.media");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StoreApp.name");
			if (node.TryGetProperty("publishedAt", out member))
				value.PublishedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StoreApp.publishedAt");
			if (node.TryGetProperty("publishers", out member))
				value.Publishers = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<string>(member, "StoreApp.publishers", (node, path) => HaivenJsonRead.String(node, path));
			if (node.TryGetProperty("releaseDate", out member))
				value.ReleaseDate = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StoreApp.releaseDate");
			if (node.TryGetProperty("releaseKind", out member))
				value.ReleaseKind = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StoreApp.releaseKind");
			if (node.TryGetProperty("shortDescription", out member))
				value.ShortDescription = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StoreApp.shortDescription");
			if (node.TryGetProperty("steamId", out member))
				value.SteamId = HaivenJsonRead.NullableInt64(member, "StoreApp.steamId");
			if (node.TryGetProperty("studio", out member))
				value.Studio = HaivenJsonRead.IsNull(member) ? null : ReadStoreStudio(member, "StoreApp.studio");
			if (node.TryGetProperty("systemRequirements", out member))
				value.SystemRequirements = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.Map<SystemRequirements>(member, "StoreApp.systemRequirements", (node, path) => ReadSystemRequirements(node, path));
			if (node.TryGetProperty("tags", out member))
				value.Tags = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<Tag>(member, "StoreApp.tags", (node, path) => ReadTag(node, path));
			if (node.TryGetProperty("unlisted", out member))
				value.Unlisted = HaivenJsonRead.NullableBoolean(member, "StoreApp.unlisted");
			if (node.TryGetProperty("wishlisted", out member))
				value.Wishlisted = HaivenJsonRead.NullableBoolean(member, "StoreApp.wishlisted");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, StoreApp value)
		{
			writer.WriteStartObject();
			if (value.Archived != null)
			{
				writer.WritePropertyName("archived");
				writer.WriteBoolean(value.Archived.Value);
			}
			if (value.Art != null)
			{
				writer.WritePropertyName("art");
				writer.WriteString(value.Art);
			}
			if (value.Featured != null)
			{
				writer.WritePropertyName("featured");
				writer.WriteBoolean(value.Featured.Value);
			}
			if (value.Following != null)
			{
				writer.WritePropertyName("following");
				writer.WriteBoolean(value.Following.Value);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.IsEarlyAccess != null)
			{
				writer.WritePropertyName("isEarlyAccess");
				writer.WriteBoolean(value.IsEarlyAccess.Value);
			}
			if (value.Links != null)
			{
				writer.WritePropertyName("links");
				writer.WriteStartArray();
				foreach (var item0 in value.Links)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.LongDescription != null)
			{
				writer.WritePropertyName("longDescription");
				writer.WriteString(value.LongDescription);
			}
			if (value.Media != null)
			{
				writer.WritePropertyName("media");
				RestJson.Write(writer, value.Media);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.PublishedAt != null)
			{
				writer.WritePropertyName("publishedAt");
				writer.WriteString(value.PublishedAt);
			}
			if (value.Publishers != null)
			{
				writer.WritePropertyName("publishers");
				writer.WriteStartArray();
				foreach (var item0 in value.Publishers)
				{
					writer.WriteString(item0);
				}
				writer.WriteEndArray();
			}
			if (value.ReleaseDate != null)
			{
				writer.WritePropertyName("releaseDate");
				writer.WriteString(value.ReleaseDate);
			}
			if (value.ReleaseKind != null)
			{
				writer.WritePropertyName("releaseKind");
				writer.WriteString(value.ReleaseKind);
			}
			if (value.ShortDescription != null)
			{
				writer.WritePropertyName("shortDescription");
				writer.WriteString(value.ShortDescription);
			}
			if (value.SteamId != null)
			{
				writer.WritePropertyName("steamId");
				writer.WriteNumber(value.SteamId.Value);
			}
			if (value.Studio != null)
			{
				writer.WritePropertyName("studio");
				RestJson.Write(writer, value.Studio);
			}
			if (value.SystemRequirements != null)
			{
				writer.WritePropertyName("systemRequirements");
				writer.WriteStartObject();
				foreach (var entry0 in value.SystemRequirements)
				{
					writer.WritePropertyName(entry0.Key);
					RestJson.Write(writer, entry0.Value);
				}
				writer.WriteEndObject();
			}
			if (value.Tags != null)
			{
				writer.WritePropertyName("tags");
				writer.WriteStartArray();
				foreach (var item0 in value.Tags)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.Unlisted != null)
			{
				writer.WritePropertyName("unlisted");
				writer.WriteBoolean(value.Unlisted.Value);
			}
			if (value.Wishlisted != null)
			{
				writer.WritePropertyName("wishlisted");
				writer.WriteBoolean(value.Wishlisted.Value);
			}
			writer.WriteEndObject();
		}

		internal static StoreArtItem ReadStoreArtItem(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new StoreArtItem();
			IHaivenJsonNode member;
			if (node.TryGetProperty("fullPath", out member))
				value.FullPath = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StoreArtItem.fullPath");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StoreArtItem.id");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, StoreArtItem value)
		{
			writer.WriteStartObject();
			if (value.FullPath != null)
			{
				writer.WritePropertyName("fullPath");
				writer.WriteString(value.FullPath);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			writer.WriteEndObject();
		}

		internal static StoreCard ReadStoreCard(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new StoreCard();
			IHaivenJsonNode member;
			if (node.TryGetProperty("art", out member))
				value.Art = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StoreCard.art");
			if (node.TryGetProperty("featured", out member))
				value.Featured = HaivenJsonRead.NullableBoolean(member, "StoreCard.featured");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StoreCard.id");
			if (node.TryGetProperty("isEarlyAccess", out member))
				value.IsEarlyAccess = HaivenJsonRead.NullableBoolean(member, "StoreCard.isEarlyAccess");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StoreCard.name");
			if (node.TryGetProperty("publishedAt", out member))
				value.PublishedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StoreCard.publishedAt");
			if (node.TryGetProperty("releaseDate", out member))
				value.ReleaseDate = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StoreCard.releaseDate");
			if (node.TryGetProperty("releaseKind", out member))
				value.ReleaseKind = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StoreCard.releaseKind");
			if (node.TryGetProperty("shortDescription", out member))
				value.ShortDescription = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StoreCard.shortDescription");
			if (node.TryGetProperty("tags", out member))
				value.Tags = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<Tag>(member, "StoreCard.tags", (node, path) => ReadTag(node, path));
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, StoreCard value)
		{
			writer.WriteStartObject();
			if (value.Art != null)
			{
				writer.WritePropertyName("art");
				writer.WriteString(value.Art);
			}
			if (value.Featured != null)
			{
				writer.WritePropertyName("featured");
				writer.WriteBoolean(value.Featured.Value);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.IsEarlyAccess != null)
			{
				writer.WritePropertyName("isEarlyAccess");
				writer.WriteBoolean(value.IsEarlyAccess.Value);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.PublishedAt != null)
			{
				writer.WritePropertyName("publishedAt");
				writer.WriteString(value.PublishedAt);
			}
			if (value.ReleaseDate != null)
			{
				writer.WritePropertyName("releaseDate");
				writer.WriteString(value.ReleaseDate);
			}
			if (value.ReleaseKind != null)
			{
				writer.WritePropertyName("releaseKind");
				writer.WriteString(value.ReleaseKind);
			}
			if (value.ShortDescription != null)
			{
				writer.WritePropertyName("shortDescription");
				writer.WriteString(value.ShortDescription);
			}
			if (value.Tags != null)
			{
				writer.WritePropertyName("tags");
				writer.WriteStartArray();
				foreach (var item0 in value.Tags)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static StoreFront ReadStoreFront(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new StoreFront();
			IHaivenJsonNode member;
			if (node.TryGetProperty("featured", out member))
				value.Featured = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<FeaturedApp>(member, "StoreFront.featured", (node, path) => ReadFeaturedApp(node, path));
			if (node.TryGetProperty("rotatesAt", out member))
				value.RotatesAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StoreFront.rotatesAt");
			if (node.TryGetProperty("shelves", out member))
				value.Shelves = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<Shelf>(member, "StoreFront.shelves", (node, path) => ReadShelf(node, path));
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, StoreFront value)
		{
			writer.WriteStartObject();
			if (value.Featured != null)
			{
				writer.WritePropertyName("featured");
				writer.WriteStartArray();
				foreach (var item0 in value.Featured)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.RotatesAt != null)
			{
				writer.WritePropertyName("rotatesAt");
				writer.WriteString(value.RotatesAt);
			}
			if (value.Shelves != null)
			{
				writer.WritePropertyName("shelves");
				writer.WriteStartArray();
				foreach (var item0 in value.Shelves)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static StoreStudio ReadStoreStudio(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new StoreStudio();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StoreStudio.id");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StoreStudio.name");
			if (node.TryGetProperty("slug", out member))
				value.Slug = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StoreStudio.slug");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, StoreStudio value)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.Slug != null)
			{
				writer.WritePropertyName("slug");
				writer.WriteString(value.Slug);
			}
			writer.WriteEndObject();
		}

		internal static StudioMemberResponse ReadStudioMemberResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new StudioMemberResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("avatarFrame", out member))
				value.AvatarFrame = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StudioMemberResponse.avatarFrame");
			if (node.TryGetProperty("displayName", out member))
				value.DisplayName = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StudioMemberResponse.displayName");
			if (node.TryGetProperty("profileImageUrl", out member))
				value.ProfileImageUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StudioMemberResponse.profileImageUrl");
			if (node.TryGetProperty("username", out member))
				value.Username = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StudioMemberResponse.username");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, StudioMemberResponse value)
		{
			writer.WriteStartObject();
			if (value.AvatarFrame != null)
			{
				writer.WritePropertyName("avatarFrame");
				writer.WriteString(value.AvatarFrame);
			}
			if (value.DisplayName != null)
			{
				writer.WritePropertyName("displayName");
				writer.WriteString(value.DisplayName);
			}
			if (value.ProfileImageUrl != null)
			{
				writer.WritePropertyName("profileImageUrl");
				writer.WriteString(value.ProfileImageUrl);
			}
			if (value.Username != null)
			{
				writer.WritePropertyName("username");
				writer.WriteString(value.Username);
			}
			writer.WriteEndObject();
		}

		internal static StudioOutcome ReadStudioOutcome(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new StudioOutcome();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StudioOutcome.id");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StudioOutcome.name");
			if (node.TryGetProperty("newOwner", out member))
				value.NewOwner = HaivenJsonRead.IsNull(member) ? null : ReadStudioSuccessor(member, "StudioOutcome.newOwner");
			if (node.TryGetProperty("slug", out member))
				value.Slug = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StudioOutcome.slug");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, StudioOutcome value)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.NewOwner != null)
			{
				writer.WritePropertyName("newOwner");
				RestJson.Write(writer, value.NewOwner);
			}
			if (value.Slug != null)
			{
				writer.WritePropertyName("slug");
				writer.WriteString(value.Slug);
			}
			writer.WriteEndObject();
		}

		internal static StudioProfileResponse ReadStudioProfileResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new StudioProfileResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("about", out member))
				value.About = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StudioProfileResponse.about");
			if (node.TryGetProperty("apps", out member))
				value.Apps = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.Map<PublicStudioApp>(member, "StudioProfileResponse.apps", (node, path) => ReadPublicStudioApp(node, path));
			if (node.TryGetProperty("backgroundImageUrl", out member))
				value.BackgroundImageUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StudioProfileResponse.backgroundImageUrl");
			if (node.TryGetProperty("createdAt", out member))
				value.CreatedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StudioProfileResponse.createdAt");
			if (node.TryGetProperty("email", out member))
				value.Email = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StudioProfileResponse.email");
			if (node.TryGetProperty("links", out member))
				value.Links = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<ListExternalLinks>(member, "StudioProfileResponse.links", (node, path) => ReadListExternalLinks(node, path));
			if (node.TryGetProperty("members", out member))
				value.Members = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<StudioMemberResponse>(member, "StudioProfileResponse.members", (node, path) => ReadStudioMemberResponse(node, path));
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StudioProfileResponse.name");
			if (node.TryGetProperty("profileImageUrl", out member))
				value.ProfileImageUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StudioProfileResponse.profileImageUrl");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, StudioProfileResponse value)
		{
			writer.WriteStartObject();
			if (value.About != null)
			{
				writer.WritePropertyName("about");
				writer.WriteString(value.About);
			}
			if (value.Apps != null)
			{
				writer.WritePropertyName("apps");
				writer.WriteStartObject();
				foreach (var entry0 in value.Apps)
				{
					writer.WritePropertyName(entry0.Key);
					RestJson.Write(writer, entry0.Value);
				}
				writer.WriteEndObject();
			}
			if (value.BackgroundImageUrl != null)
			{
				writer.WritePropertyName("backgroundImageUrl");
				writer.WriteString(value.BackgroundImageUrl);
			}
			if (value.CreatedAt != null)
			{
				writer.WritePropertyName("createdAt");
				writer.WriteString(value.CreatedAt);
			}
			if (value.Email != null)
			{
				writer.WritePropertyName("email");
				writer.WriteString(value.Email);
			}
			if (value.Links != null)
			{
				writer.WritePropertyName("links");
				writer.WriteStartArray();
				foreach (var item0 in value.Links)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.Members != null)
			{
				writer.WritePropertyName("members");
				writer.WriteStartArray();
				foreach (var item0 in value.Members)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.ProfileImageUrl != null)
			{
				writer.WritePropertyName("profileImageUrl");
				writer.WriteString(value.ProfileImageUrl);
			}
			writer.WriteEndObject();
		}

		internal static StudioSuccessor ReadStudioSuccessor(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new StudioSuccessor();
			IHaivenJsonNode member;
			if (node.TryGetProperty("displayName", out member))
				value.DisplayName = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StudioSuccessor.displayName");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StudioSuccessor.id");
			if (node.TryGetProperty("username", out member))
				value.Username = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "StudioSuccessor.username");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, StudioSuccessor value)
		{
			writer.WriteStartObject();
			if (value.DisplayName != null)
			{
				writer.WritePropertyName("displayName");
				writer.WriteString(value.DisplayName);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Username != null)
			{
				writer.WritePropertyName("username");
				writer.WriteString(value.Username);
			}
			writer.WriteEndObject();
		}

		internal static SubmitRequest ReadSubmitRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SubmitRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SubmitRequest.id");
			if (node.TryGetProperty("message", out member))
				value.Message = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SubmitRequest.message");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SubmitRequest value)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Message != null)
			{
				writer.WritePropertyName("message");
				writer.WriteString(value.Message);
			}
			writer.WriteEndObject();
		}

		internal static SubscriptionState ReadSubscriptionState(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SubscriptionState();
			IHaivenJsonNode member;
			if (node.TryGetProperty("accessUntil", out member))
				value.AccessUntil = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SubscriptionState.accessUntil");
			if (node.TryGetProperty("openPurchase", out member))
				value.OpenPurchase = HaivenJsonRead.IsNull(member) ? null : ReadPurchase(member, "SubscriptionState.openPurchase");
			if (node.TryGetProperty("purchaseRevision", out member))
				value.PurchaseRevision = HaivenJsonRead.NullableInt64(member, "SubscriptionState.purchaseRevision");
			if (node.TryGetProperty("status", out member))
				value.Status = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "SubscriptionState.status");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SubscriptionState value)
		{
			writer.WriteStartObject();
			if (value.AccessUntil != null)
			{
				writer.WritePropertyName("accessUntil");
				writer.WriteString(value.AccessUntil);
			}
			if (value.OpenPurchase != null)
			{
				writer.WritePropertyName("openPurchase");
				RestJson.Write(writer, value.OpenPurchase);
			}
			if (value.PurchaseRevision != null)
			{
				writer.WritePropertyName("purchaseRevision");
				writer.WriteNumber(value.PurchaseRevision.Value);
			}
			if (value.Status != null)
			{
				writer.WritePropertyName("status");
				writer.WriteString(value.Status);
			}
			writer.WriteEndObject();
		}

		internal static Summary ReadSummary(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new Summary();
			IHaivenJsonNode member;
			if (node.TryGetProperty("avatarFrame", out member))
				value.AvatarFrame = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Summary.avatarFrame");
			if (node.TryGetProperty("displayName", out member))
				value.DisplayName = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Summary.displayName");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Summary.id");
			if (node.TryGetProperty("profileImageUrl", out member))
				value.ProfileImageUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Summary.profileImageUrl");
			if (node.TryGetProperty("username", out member))
				value.Username = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Summary.username");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, Summary value)
		{
			writer.WriteStartObject();
			if (value.AvatarFrame != null)
			{
				writer.WritePropertyName("avatarFrame");
				writer.WriteString(value.AvatarFrame);
			}
			if (value.DisplayName != null)
			{
				writer.WritePropertyName("displayName");
				writer.WriteString(value.DisplayName);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.ProfileImageUrl != null)
			{
				writer.WritePropertyName("profileImageUrl");
				writer.WriteString(value.ProfileImageUrl);
			}
			if (value.Username != null)
			{
				writer.WritePropertyName("username");
				writer.WriteString(value.Username);
			}
			writer.WriteEndObject();
		}

		internal static SystemRequirements ReadSystemRequirements(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SystemRequirements();
			IHaivenJsonNode member;
			if (node.TryGetProperty("minimum", out member))
				value.Minimum = HaivenJsonRead.IsNull(member) ? null : ReadRequirements(member, "SystemRequirements.minimum");
			if (node.TryGetProperty("recommended", out member))
				value.Recommended = HaivenJsonRead.IsNull(member) ? null : ReadRequirements(member, "SystemRequirements.recommended");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SystemRequirements value)
		{
			writer.WriteStartObject();
			if (value.Minimum != null)
			{
				writer.WritePropertyName("minimum");
				RestJson.Write(writer, value.Minimum);
			}
			if (value.Recommended != null)
			{
				writer.WritePropertyName("recommended");
				RestJson.Write(writer, value.Recommended);
			}
			writer.WriteEndObject();
		}

		internal static Tag ReadTag(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new Tag();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Tag.id");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "Tag.name");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, Tag value)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			writer.WriteEndObject();
		}

		internal static TelemetryAnnotation ReadTelemetryAnnotation(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new TelemetryAnnotation();
			IHaivenJsonNode member;
			if (node.TryGetProperty("context", out member))
				value.Context = HaivenJsonRead.String(member, "TelemetryAnnotation.context");
			else
				throw HaivenJsonRead.Missing("TelemetryAnnotation.context");
			if (node.TryGetProperty("provenance", out member))
				value.Provenance = HaivenJsonRead.String(member, "TelemetryAnnotation.provenance");
			else
				throw HaivenJsonRead.Missing("TelemetryAnnotation.provenance");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, TelemetryAnnotation value)
		{
			writer.WriteStartObject();
			if (value.Context != null)
			{
				writer.WritePropertyName("context");
				writer.WriteString(value.Context);
			}
			if (value.Provenance != null)
			{
				writer.WritePropertyName("provenance");
				writer.WriteString(value.Provenance);
			}
			writer.WriteEndObject();
		}

		internal static TelemetryError ReadTelemetryError(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new TelemetryError();
			IHaivenJsonNode member;
			if (node.TryGetProperty("code", out member))
				value.Code = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "TelemetryError.code");
			if (node.TryGetProperty("message", out member))
				value.Message = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "TelemetryError.message");
			if (node.TryGetProperty("operation", out member))
				value.Operation = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "TelemetryError.operation");
			if (node.TryGetProperty("type", out member))
				value.Type = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "TelemetryError.type");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, TelemetryError value)
		{
			writer.WriteStartObject();
			if (value.Code != null)
			{
				writer.WritePropertyName("code");
				writer.WriteString(value.Code);
			}
			if (value.Message != null)
			{
				writer.WritePropertyName("message");
				writer.WriteString(value.Message);
			}
			if (value.Operation != null)
			{
				writer.WritePropertyName("operation");
				writer.WriteString(value.Operation);
			}
			if (value.Type != null)
			{
				writer.WritePropertyName("type");
				writer.WriteString(value.Type);
			}
			writer.WriteEndObject();
		}

		internal static TransferCommunityRequest ReadTransferCommunityRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new TransferCommunityRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("userId", out member))
				value.UserId = HaivenJsonRead.String(member, "TransferCommunityRequest.userId");
			else
				throw HaivenJsonRead.Missing("TransferCommunityRequest.userId");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, TransferCommunityRequest value)
		{
			writer.WriteStartObject();
			if (value.UserId != null)
			{
				writer.WritePropertyName("userId");
				writer.WriteString(value.UserId);
			}
			writer.WriteEndObject();
		}

		internal static TrustedAdultVerificationRequest ReadTrustedAdultVerificationRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new TrustedAdultVerificationRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("options", out member))
				value.Options = HaivenJsonRead.IsNull(member) ? null : ReadVerificationOptions(member, "TrustedAdultVerificationRequest.options");
			if (node.TryGetProperty("subjectEmail", out member))
				value.SubjectEmail = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "TrustedAdultVerificationRequest.subjectEmail");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, TrustedAdultVerificationRequest value)
		{
			writer.WriteStartObject();
			if (value.Options != null)
			{
				writer.WritePropertyName("options");
				RestJson.Write(writer, value.Options);
			}
			if (value.SubjectEmail != null)
			{
				writer.WritePropertyName("subjectEmail");
				writer.WriteString(value.SubjectEmail);
			}
			writer.WriteEndObject();
		}

		internal static UnreadCount ReadUnreadCount(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new UnreadCount();
			IHaivenJsonNode member;
			if (node.TryGetProperty("count", out member))
				value.Count = HaivenJsonRead.NullableInt64(member, "UnreadCount.count");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, UnreadCount value)
		{
			writer.WriteStartObject();
			if (value.Count != null)
			{
				writer.WritePropertyName("count");
				writer.WriteNumber(value.Count.Value);
			}
			writer.WriteEndObject();
		}

		internal static UpdateChannelRequest ReadUpdateChannelRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new UpdateChannelRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("category", out member))
				value.Category = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UpdateChannelRequest.category");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UpdateChannelRequest.name");
			if (node.TryGetProperty("position", out member))
				value.Position = HaivenJsonRead.NullableInt64(member, "UpdateChannelRequest.position");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, UpdateChannelRequest value)
		{
			writer.WriteStartObject();
			if (value.Category != null)
			{
				writer.WritePropertyName("category");
				writer.WriteString(value.Category);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.Position != null)
			{
				writer.WritePropertyName("position");
				writer.WriteNumber(value.Position.Value);
			}
			writer.WriteEndObject();
		}

		internal static UpdateChannelRow ReadUpdateChannelRow(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new UpdateChannelRow();
			IHaivenJsonNode member;
			if (node.TryGetProperty("category", out member))
				value.Category = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UpdateChannelRow.category");
			if (node.TryGetProperty("channelType", out member))
				value.ChannelType = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UpdateChannelRow.channelType");
			if (node.TryGetProperty("createdByUserId", out member))
				value.CreatedByUserId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UpdateChannelRow.createdByUserId");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UpdateChannelRow.id");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UpdateChannelRow.name");
			if (node.TryGetProperty("position", out member))
				value.Position = HaivenJsonRead.NullableInt64(member, "UpdateChannelRow.position");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, UpdateChannelRow value)
		{
			writer.WriteStartObject();
			if (value.Category != null)
			{
				writer.WritePropertyName("category");
				writer.WriteString(value.Category);
			}
			if (value.ChannelType != null)
			{
				writer.WritePropertyName("channelType");
				writer.WriteString(value.ChannelType);
			}
			if (value.CreatedByUserId != null)
			{
				writer.WritePropertyName("createdByUserId");
				writer.WriteString(value.CreatedByUserId);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.Position != null)
			{
				writer.WritePropertyName("position");
				writer.WriteNumber(value.Position.Value);
			}
			writer.WriteEndObject();
		}

		internal static UpdateCommunityRequest ReadUpdateCommunityRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new UpdateCommunityRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("appId", out member))
				value.AppId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UpdateCommunityRequest.appId");
			if (node.TryGetProperty("joinPolicy", out member))
				value.JoinPolicy = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UpdateCommunityRequest.joinPolicy");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UpdateCommunityRequest.name");
			if (node.TryGetProperty("visibility", out member))
				value.Visibility = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UpdateCommunityRequest.visibility");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, UpdateCommunityRequest value)
		{
			writer.WriteStartObject();
			if (value.AppId != null)
			{
				writer.WritePropertyName("appId");
				writer.WriteString(value.AppId);
			}
			if (value.JoinPolicy != null)
			{
				writer.WritePropertyName("joinPolicy");
				writer.WriteString(value.JoinPolicy);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.Visibility != null)
			{
				writer.WritePropertyName("visibility");
				writer.WriteString(value.Visibility);
			}
			writer.WriteEndObject();
		}

		internal static UpdateRequest ReadUpdateRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new UpdateRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("locked", out member))
				value.Locked = HaivenJsonRead.NullableBoolean(member, "UpdateRequest.locked");
			if (node.TryGetProperty("metadata", out member))
				value.Metadata = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.Map<string>(member, "UpdateRequest.metadata", (node, path) => HaivenJsonRead.String(node, path));
			if (node.TryGetProperty("visibility", out member))
				value.Visibility = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UpdateRequest.visibility");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, UpdateRequest value)
		{
			writer.WriteStartObject();
			if (value.Locked != null)
			{
				writer.WritePropertyName("locked");
				writer.WriteBoolean(value.Locked.Value);
			}
			if (value.Metadata != null)
			{
				writer.WritePropertyName("metadata");
				writer.WriteStartObject();
				foreach (var entry0 in value.Metadata)
				{
					writer.WritePropertyName(entry0.Key);
					writer.WriteString(entry0.Value);
				}
				writer.WriteEndObject();
			}
			if (value.Visibility != null)
			{
				writer.WritePropertyName("visibility");
				writer.WriteString(value.Visibility);
			}
			writer.WriteEndObject();
		}

		internal static UpdateRoleRequest ReadUpdateRoleRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new UpdateRoleRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("color", out member))
				value.Color = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UpdateRoleRequest.color");
			if (node.TryGetProperty("icon", out member))
				value.Icon = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UpdateRoleRequest.icon");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UpdateRoleRequest.name");
			if (node.TryGetProperty("permissions", out member))
				value.Permissions = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<string>(member, "UpdateRoleRequest.permissions", (node, path) => HaivenJsonRead.String(node, path));
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, UpdateRoleRequest value)
		{
			writer.WriteStartObject();
			if (value.Color != null)
			{
				writer.WritePropertyName("color");
				writer.WriteString(value.Color);
			}
			if (value.Icon != null)
			{
				writer.WritePropertyName("icon");
				writer.WriteString(value.Icon);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.Permissions != null)
			{
				writer.WritePropertyName("permissions");
				writer.WriteStartArray();
				foreach (var item0 in value.Permissions)
				{
					writer.WriteString(item0);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static UpdateUserProfileRequest ReadUpdateUserProfileRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new UpdateUserProfileRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("avatarFrame", out member))
				value.AvatarFrame = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UpdateUserProfileRequest.avatarFrame");
			if (node.TryGetProperty("bio", out member))
				value.Bio = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UpdateUserProfileRequest.bio");
			if (node.TryGetProperty("headline", out member))
				value.Headline = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UpdateUserProfileRequest.headline");
			if (node.TryGetProperty("visibility", out member))
				value.Visibility = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UpdateUserProfileRequest.visibility");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, UpdateUserProfileRequest value)
		{
			writer.WriteStartObject();
			if (value.AvatarFrame != null)
			{
				writer.WritePropertyName("avatarFrame");
				writer.WriteString(value.AvatarFrame);
			}
			if (value.Bio != null)
			{
				writer.WritePropertyName("bio");
				writer.WriteString(value.Bio);
			}
			if (value.Headline != null)
			{
				writer.WritePropertyName("headline");
				writer.WriteString(value.Headline);
			}
			if (value.Visibility != null)
			{
				writer.WritePropertyName("visibility");
				writer.WriteString(value.Visibility);
			}
			writer.WriteEndObject();
		}

		internal static UpdateUserProfileResponse ReadUpdateUserProfileResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new UpdateUserProfileResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("avatarFrame", out member))
				value.AvatarFrame = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UpdateUserProfileResponse.avatarFrame");
			if (node.TryGetProperty("bio", out member))
				value.Bio = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UpdateUserProfileResponse.bio");
			if (node.TryGetProperty("headline", out member))
				value.Headline = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UpdateUserProfileResponse.headline");
			if (node.TryGetProperty("updatedAt", out member))
				value.UpdatedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UpdateUserProfileResponse.updatedAt");
			if (node.TryGetProperty("visibility", out member))
				value.Visibility = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UpdateUserProfileResponse.visibility");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, UpdateUserProfileResponse value)
		{
			writer.WriteStartObject();
			if (value.AvatarFrame != null)
			{
				writer.WritePropertyName("avatarFrame");
				writer.WriteString(value.AvatarFrame);
			}
			if (value.Bio != null)
			{
				writer.WritePropertyName("bio");
				writer.WriteString(value.Bio);
			}
			if (value.Headline != null)
			{
				writer.WritePropertyName("headline");
				writer.WriteString(value.Headline);
			}
			if (value.UpdatedAt != null)
			{
				writer.WritePropertyName("updatedAt");
				writer.WriteString(value.UpdatedAt);
			}
			if (value.Visibility != null)
			{
				writer.WritePropertyName("visibility");
				writer.WriteString(value.Visibility);
			}
			writer.WriteEndObject();
		}

		internal static UpdateUserRequest ReadUpdateUserRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new UpdateUserRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("displayName", out member))
				value.DisplayName = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UpdateUserRequest.displayName");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, UpdateUserRequest value)
		{
			writer.WriteStartObject();
			if (value.DisplayName != null)
			{
				writer.WritePropertyName("displayName");
				writer.WriteString(value.DisplayName);
			}
			writer.WriteEndObject();
		}

		internal static UserBlock ReadUserBlock(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new UserBlock();
			IHaivenJsonNode member;
			if (node.TryGetProperty("blockedId", out member))
				value.BlockedId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserBlock.blockedId");
			if (node.TryGetProperty("blockerId", out member))
				value.BlockerId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserBlock.blockerId");
			if (node.TryGetProperty("createdAt", out member))
				value.CreatedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserBlock.createdAt");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, UserBlock value)
		{
			writer.WriteStartObject();
			if (value.BlockedId != null)
			{
				writer.WritePropertyName("blockedId");
				writer.WriteString(value.BlockedId);
			}
			if (value.BlockerId != null)
			{
				writer.WritePropertyName("blockerId");
				writer.WriteString(value.BlockerId);
			}
			if (value.CreatedAt != null)
			{
				writer.WritePropertyName("createdAt");
				writer.WriteString(value.CreatedAt);
			}
			writer.WriteEndObject();
		}

		internal static UserFeedbackRequest ReadUserFeedbackRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new UserFeedbackRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("body", out member))
				value.Body = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserFeedbackRequest.body");
			if (node.TryGetProperty("categories", out member))
				value.Categories = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<string>(member, "UserFeedbackRequest.categories", (node, path) => HaivenJsonRead.String(node, path));
			if (node.TryGetProperty("relatedRequestId", out member))
				value.RelatedRequestId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserFeedbackRequest.relatedRequestId");
			if (node.TryGetProperty("screenshots", out member))
				value.Screenshots = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<FeedbackScreenshot>(member, "UserFeedbackRequest.screenshots", (node, path) => ReadFeedbackScreenshot(node, path));
			if (node.TryGetProperty("title", out member))
				value.Title = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserFeedbackRequest.title");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, UserFeedbackRequest value)
		{
			writer.WriteStartObject();
			if (value.Body != null)
			{
				writer.WritePropertyName("body");
				writer.WriteString(value.Body);
			}
			if (value.Categories != null)
			{
				writer.WritePropertyName("categories");
				writer.WriteStartArray();
				foreach (var item0 in value.Categories)
				{
					writer.WriteString(item0);
				}
				writer.WriteEndArray();
			}
			if (value.RelatedRequestId != null)
			{
				writer.WritePropertyName("relatedRequestId");
				writer.WriteString(value.RelatedRequestId);
			}
			if (value.Screenshots != null)
			{
				writer.WritePropertyName("screenshots");
				writer.WriteStartArray();
				foreach (var item0 in value.Screenshots)
				{
					RestJson.Write(writer, item0);
				}
				writer.WriteEndArray();
			}
			if (value.Title != null)
			{
				writer.WritePropertyName("title");
				writer.WriteString(value.Title);
			}
			writer.WriteEndObject();
		}

		internal static UserFriendSetting ReadUserFriendSetting(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new UserFriendSetting();
			IHaivenJsonNode member;
			if (node.TryGetProperty("friendId", out member))
				value.FriendId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserFriendSetting.friendId");
			if (node.TryGetProperty("isFavorite", out member))
				value.IsFavorite = HaivenJsonRead.NullableBoolean(member, "UserFriendSetting.isFavorite");
			if (node.TryGetProperty("sortOrder", out member))
				value.SortOrder = HaivenJsonRead.NullableInt64(member, "UserFriendSetting.sortOrder");
			if (node.TryGetProperty("userId", out member))
				value.UserId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserFriendSetting.userId");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, UserFriendSetting value)
		{
			writer.WriteStartObject();
			if (value.FriendId != null)
			{
				writer.WritePropertyName("friendId");
				writer.WriteString(value.FriendId);
			}
			if (value.IsFavorite != null)
			{
				writer.WritePropertyName("isFavorite");
				writer.WriteBoolean(value.IsFavorite.Value);
			}
			if (value.SortOrder != null)
			{
				writer.WritePropertyName("sortOrder");
				writer.WriteNumber(value.SortOrder.Value);
			}
			if (value.UserId != null)
			{
				writer.WritePropertyName("userId");
				writer.WriteString(value.UserId);
			}
			writer.WriteEndObject();
		}

		internal static UserInfo ReadUserInfo(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new UserInfo();
			IHaivenJsonNode member;
			if (node.TryGetProperty("avatarFrame", out member))
				value.AvatarFrame = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserInfo.avatarFrame");
			if (node.TryGetProperty("displayName", out member))
				value.DisplayName = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserInfo.displayName");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserInfo.id");
			if (node.TryGetProperty("profileImageUrl", out member))
				value.ProfileImageUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserInfo.profileImageUrl");
			if (node.TryGetProperty("username", out member))
				value.Username = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserInfo.username");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, UserInfo value)
		{
			writer.WriteStartObject();
			if (value.AvatarFrame != null)
			{
				writer.WritePropertyName("avatarFrame");
				writer.WriteString(value.AvatarFrame);
			}
			if (value.DisplayName != null)
			{
				writer.WritePropertyName("displayName");
				writer.WriteString(value.DisplayName);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.ProfileImageUrl != null)
			{
				writer.WritePropertyName("profileImageUrl");
				writer.WriteString(value.ProfileImageUrl);
			}
			if (value.Username != null)
			{
				writer.WritePropertyName("username");
				writer.WriteString(value.Username);
			}
			writer.WriteEndObject();
		}

		internal static UserProfileResponse ReadUserProfileResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new UserProfileResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("avatarFrame", out member))
				value.AvatarFrame = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserProfileResponse.avatarFrame");
			if (node.TryGetProperty("bio", out member))
				value.Bio = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserProfileResponse.bio");
			if (node.TryGetProperty("cheevosCount", out member))
				value.CheevosCount = HaivenJsonRead.NullableInt64(member, "UserProfileResponse.cheevosCount");
			if (node.TryGetProperty("createdAt", out member))
				value.CreatedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserProfileResponse.createdAt");
			if (node.TryGetProperty("displayName", out member))
				value.DisplayName = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserProfileResponse.displayName");
			if (node.TryGetProperty("friendsCount", out member))
				value.FriendsCount = HaivenJsonRead.NullableInt64(member, "UserProfileResponse.friendsCount");
			if (node.TryGetProperty("gamesCount", out member))
				value.GamesCount = HaivenJsonRead.NullableInt64(member, "UserProfileResponse.gamesCount");
			if (node.TryGetProperty("headline", out member))
				value.Headline = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserProfileResponse.headline");
			if (node.TryGetProperty("ownedAvatarFrames", out member))
				value.OwnedAvatarFrames = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.List<string>(member, "UserProfileResponse.ownedAvatarFrames", (node, path) => HaivenJsonRead.String(node, path));
			if (node.TryGetProperty("playStreak", out member))
				value.PlayStreak = HaivenJsonRead.NullableInt64(member, "UserProfileResponse.playStreak");
			if (node.TryGetProperty("profileBannerUrl", out member))
				value.ProfileBannerUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserProfileResponse.profileBannerUrl");
			if (node.TryGetProperty("profileImageUrl", out member))
				value.ProfileImageUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserProfileResponse.profileImageUrl");
			if (node.TryGetProperty("totalTimePlayedMS", out member))
				value.TotalTimePlayedMS = HaivenJsonRead.NullableInt64(member, "UserProfileResponse.totalTimePlayedMS");
			if (node.TryGetProperty("updatedAt", out member))
				value.UpdatedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserProfileResponse.updatedAt");
			if (node.TryGetProperty("visibility", out member))
				value.Visibility = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserProfileResponse.visibility");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, UserProfileResponse value)
		{
			writer.WriteStartObject();
			if (value.AvatarFrame != null)
			{
				writer.WritePropertyName("avatarFrame");
				writer.WriteString(value.AvatarFrame);
			}
			if (value.Bio != null)
			{
				writer.WritePropertyName("bio");
				writer.WriteString(value.Bio);
			}
			if (value.CheevosCount != null)
			{
				writer.WritePropertyName("cheevosCount");
				writer.WriteNumber(value.CheevosCount.Value);
			}
			if (value.CreatedAt != null)
			{
				writer.WritePropertyName("createdAt");
				writer.WriteString(value.CreatedAt);
			}
			if (value.DisplayName != null)
			{
				writer.WritePropertyName("displayName");
				writer.WriteString(value.DisplayName);
			}
			if (value.FriendsCount != null)
			{
				writer.WritePropertyName("friendsCount");
				writer.WriteNumber(value.FriendsCount.Value);
			}
			if (value.GamesCount != null)
			{
				writer.WritePropertyName("gamesCount");
				writer.WriteNumber(value.GamesCount.Value);
			}
			if (value.Headline != null)
			{
				writer.WritePropertyName("headline");
				writer.WriteString(value.Headline);
			}
			if (value.OwnedAvatarFrames != null)
			{
				writer.WritePropertyName("ownedAvatarFrames");
				writer.WriteStartArray();
				foreach (var item0 in value.OwnedAvatarFrames)
				{
					writer.WriteString(item0);
				}
				writer.WriteEndArray();
			}
			if (value.PlayStreak != null)
			{
				writer.WritePropertyName("playStreak");
				writer.WriteNumber(value.PlayStreak.Value);
			}
			if (value.ProfileBannerUrl != null)
			{
				writer.WritePropertyName("profileBannerUrl");
				writer.WriteString(value.ProfileBannerUrl);
			}
			if (value.ProfileImageUrl != null)
			{
				writer.WritePropertyName("profileImageUrl");
				writer.WriteString(value.ProfileImageUrl);
			}
			if (value.TotalTimePlayedMS != null)
			{
				writer.WritePropertyName("totalTimePlayedMS");
				writer.WriteNumber(value.TotalTimePlayedMS.Value);
			}
			if (value.UpdatedAt != null)
			{
				writer.WritePropertyName("updatedAt");
				writer.WriteString(value.UpdatedAt);
			}
			if (value.Visibility != null)
			{
				writer.WritePropertyName("visibility");
				writer.WriteString(value.Visibility);
			}
			writer.WriteEndObject();
		}

		internal static UserRelationship ReadUserRelationship(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new UserRelationship();
			IHaivenJsonNode member;
			if (node.TryGetProperty("avatarFrame", out member))
				value.AvatarFrame = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserRelationship.avatarFrame");
			if (node.TryGetProperty("createdAt", out member))
				value.CreatedAt = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserRelationship.createdAt");
			if (node.TryGetProperty("displayName", out member))
				value.DisplayName = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserRelationship.displayName");
			if (node.TryGetProperty("favorite", out member))
				value.Favorite = HaivenJsonRead.NullableBoolean(member, "UserRelationship.favorite");
			if (node.TryGetProperty("friendId", out member))
				value.FriendId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserRelationship.friendId");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserRelationship.id");
			if (node.TryGetProperty("presence", out member))
				value.Presence = HaivenJsonRead.IsNull(member) ? null : ReadPresenceMessage(member, "UserRelationship.presence");
			if (node.TryGetProperty("profileImageUrl", out member))
				value.ProfileImageUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserRelationship.profileImageUrl");
			if (node.TryGetProperty("sortOrder", out member))
				value.SortOrder = HaivenJsonRead.NullableInt64(member, "UserRelationship.sortOrder");
			if (node.TryGetProperty("username", out member))
				value.Username = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "UserRelationship.username");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, UserRelationship value)
		{
			writer.WriteStartObject();
			if (value.AvatarFrame != null)
			{
				writer.WritePropertyName("avatarFrame");
				writer.WriteString(value.AvatarFrame);
			}
			if (value.CreatedAt != null)
			{
				writer.WritePropertyName("createdAt");
				writer.WriteString(value.CreatedAt);
			}
			if (value.DisplayName != null)
			{
				writer.WritePropertyName("displayName");
				writer.WriteString(value.DisplayName);
			}
			if (value.Favorite != null)
			{
				writer.WritePropertyName("favorite");
				writer.WriteBoolean(value.Favorite.Value);
			}
			if (value.FriendId != null)
			{
				writer.WritePropertyName("friendId");
				writer.WriteString(value.FriendId);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Presence != null)
			{
				writer.WritePropertyName("presence");
				RestJson.Write(writer, value.Presence);
			}
			if (value.ProfileImageUrl != null)
			{
				writer.WritePropertyName("profileImageUrl");
				writer.WriteString(value.ProfileImageUrl);
			}
			if (value.SortOrder != null)
			{
				writer.WritePropertyName("sortOrder");
				writer.WriteNumber(value.SortOrder.Value);
			}
			if (value.Username != null)
			{
				writer.WritePropertyName("username");
				writer.WriteString(value.Username);
			}
			writer.WriteEndObject();
		}

		internal static UserSettingsData ReadUserSettingsData(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new UserSettingsData();
			IHaivenJsonNode member;
			if (node.TryGetProperty("account", out member))
				value.Account = HaivenJsonRead.IsNull(member) ? null : ReadAccountSettings(member, "UserSettingsData.account");
			if (node.TryGetProperty("appearance", out member))
				value.Appearance = HaivenJsonRead.IsNull(member) ? null : ReadAppearanceSettings(member, "UserSettingsData.appearance");
			if (node.TryGetProperty("notifications", out member))
				value.Notifications = HaivenJsonRead.IsNull(member) ? null : ReadNotificationsSettings(member, "UserSettingsData.notifications");
			if (node.TryGetProperty("preferences", out member))
				value.Preferences = HaivenJsonRead.IsNull(member) ? null : ReadPreferenceSettings(member, "UserSettingsData.preferences");
			if (node.TryGetProperty("privacy", out member))
				value.Privacy = HaivenJsonRead.IsNull(member) ? null : ReadPrivacySettings(member, "UserSettingsData.privacy");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, UserSettingsData value)
		{
			writer.WriteStartObject();
			if (value.Account != null)
			{
				writer.WritePropertyName("account");
				RestJson.Write(writer, value.Account);
			}
			if (value.Appearance != null)
			{
				writer.WritePropertyName("appearance");
				RestJson.Write(writer, value.Appearance);
			}
			if (value.Notifications != null)
			{
				writer.WritePropertyName("notifications");
				RestJson.Write(writer, value.Notifications);
			}
			if (value.Preferences != null)
			{
				writer.WritePropertyName("preferences");
				RestJson.Write(writer, value.Preferences);
			}
			if (value.Privacy != null)
			{
				writer.WritePropertyName("privacy");
				RestJson.Write(writer, value.Privacy);
			}
			writer.WriteEndObject();
		}

		internal static ValidateEmailRequest ReadValidateEmailRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ValidateEmailRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("email", out member))
				value.Email = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ValidateEmailRequest.email");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ValidateEmailRequest value)
		{
			writer.WriteStartObject();
			if (value.Email != null)
			{
				writer.WritePropertyName("email");
				writer.WriteString(value.Email);
			}
			writer.WriteEndObject();
		}

		internal static ValidateEmailResponse ReadValidateEmailResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ValidateEmailResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("secret", out member))
				value.Secret = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "ValidateEmailResponse.secret");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ValidateEmailResponse value)
		{
			writer.WriteStartObject();
			if (value.Secret != null)
			{
				writer.WritePropertyName("secret");
				writer.WriteString(value.Secret);
			}
			writer.WriteEndObject();
		}

		internal static VerificationCriteria ReadVerificationCriteria(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new VerificationCriteria();
			IHaivenJsonNode member;
			if (node.TryGetProperty("age", out member))
				value.Age = HaivenJsonRead.NullableInt64(member, "VerificationCriteria.age");
			if (node.TryGetProperty("ageCategory", out member))
				value.AgeCategory = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "VerificationCriteria.ageCategory");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, VerificationCriteria value)
		{
			writer.WriteStartObject();
			if (value.Age != null)
			{
				writer.WritePropertyName("age");
				writer.WriteNumber(value.Age.Value);
			}
			if (value.AgeCategory != null)
			{
				writer.WritePropertyName("ageCategory");
				writer.WriteString(value.AgeCategory);
			}
			writer.WriteEndObject();
		}

		internal static VerificationHandleResponse ReadVerificationHandleResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new VerificationHandleResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("shortUrl", out member))
				value.ShortUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "VerificationHandleResponse.shortUrl");
			if (node.TryGetProperty("url", out member))
				value.Url = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "VerificationHandleResponse.url");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, VerificationHandleResponse value)
		{
			writer.WriteStartObject();
			if (value.ShortUrl != null)
			{
				writer.WritePropertyName("shortUrl");
				writer.WriteString(value.ShortUrl);
			}
			if (value.Url != null)
			{
				writer.WritePropertyName("url");
				writer.WriteString(value.Url);
			}
			writer.WriteEndObject();
		}

		internal static VerificationOptions ReadVerificationOptions(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new VerificationOptions();
			IHaivenJsonNode member;
			if (node.TryGetProperty("facialAgeEstimation", out member))
				value.FacialAgeEstimation = HaivenJsonRead.IsNull(member) ? null : ReadFacialAgeEstimationOptions(member, "VerificationOptions.facialAgeEstimation");
			if (node.TryGetProperty("locale", out member))
				value.Locale = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "VerificationOptions.locale");
			if (node.TryGetProperty("redirectUrl", out member))
				value.RedirectUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "VerificationOptions.redirectUrl");
			if (node.TryGetProperty("sendEmail", out member))
				value.SendEmail = HaivenJsonRead.NullableBoolean(member, "VerificationOptions.sendEmail");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, VerificationOptions value)
		{
			writer.WriteStartObject();
			if (value.FacialAgeEstimation != null)
			{
				writer.WritePropertyName("facialAgeEstimation");
				RestJson.Write(writer, value.FacialAgeEstimation);
			}
			if (value.Locale != null)
			{
				writer.WritePropertyName("locale");
				writer.WriteString(value.Locale);
			}
			if (value.RedirectUrl != null)
			{
				writer.WritePropertyName("redirectUrl");
				writer.WriteString(value.RedirectUrl);
			}
			if (value.SendEmail != null)
			{
				writer.WritePropertyName("sendEmail");
				writer.WriteBoolean(value.SendEmail.Value);
			}
			writer.WriteEndObject();
		}

		internal static VerificationSubject ReadVerificationSubject(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new VerificationSubject();
			IHaivenJsonNode member;
			if (node.TryGetProperty("claimedAge", out member))
				value.ClaimedAge = HaivenJsonRead.NullableInt64(member, "VerificationSubject.claimedAge");
			if (node.TryGetProperty("claimedDateOfBirth", out member))
				value.ClaimedDateOfBirth = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "VerificationSubject.claimedDateOfBirth");
			if (node.TryGetProperty("email", out member))
				value.Email = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "VerificationSubject.email");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, VerificationSubject value)
		{
			writer.WriteStartObject();
			if (value.ClaimedAge != null)
			{
				writer.WritePropertyName("claimedAge");
				writer.WriteNumber(value.ClaimedAge.Value);
			}
			if (value.ClaimedDateOfBirth != null)
			{
				writer.WritePropertyName("claimedDateOfBirth");
				writer.WriteString(value.ClaimedDateOfBirth);
			}
			if (value.Email != null)
			{
				writer.WritePropertyName("email");
				writer.WriteString(value.Email);
			}
			writer.WriteEndObject();
		}

		internal static VideoItem ReadVideoItem(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new VideoItem();
			IHaivenJsonNode member;
			if (node.TryGetProperty("displayOrder", out member))
				value.DisplayOrder = HaivenJsonRead.NullableInt64(member, "VideoItem.displayOrder");
			if (node.TryGetProperty("fullPath", out member))
				value.FullPath = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "VideoItem.fullPath");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "VideoItem.id");
			if (node.TryGetProperty("streamUrl", out member))
				value.StreamUrl = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "VideoItem.streamUrl");
			if (node.TryGetProperty("thumbnailID", out member))
				value.ThumbnailID = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "VideoItem.thumbnailID");
			if (node.TryGetProperty("thumbnailPath", out member))
				value.ThumbnailPath = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "VideoItem.thumbnailPath");
			if (node.TryGetProperty("videoTitle", out member))
				value.VideoTitle = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "VideoItem.videoTitle");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, VideoItem value)
		{
			writer.WriteStartObject();
			if (value.DisplayOrder != null)
			{
				writer.WritePropertyName("displayOrder");
				writer.WriteNumber(value.DisplayOrder.Value);
			}
			if (value.FullPath != null)
			{
				writer.WritePropertyName("fullPath");
				writer.WriteString(value.FullPath);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.StreamUrl != null)
			{
				writer.WritePropertyName("streamUrl");
				writer.WriteString(value.StreamUrl);
			}
			if (value.ThumbnailID != null)
			{
				writer.WritePropertyName("thumbnailID");
				writer.WriteString(value.ThumbnailID);
			}
			if (value.ThumbnailPath != null)
			{
				writer.WritePropertyName("thumbnailPath");
				writer.WriteString(value.ThumbnailPath);
			}
			if (value.VideoTitle != null)
			{
				writer.WritePropertyName("videoTitle");
				writer.WriteString(value.VideoTitle);
			}
			writer.WriteEndObject();
		}

		internal static WebhookResponse ReadWebhookResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WebhookResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "WebhookResponse.id");
			if (node.TryGetProperty("status", out member))
				value.Status = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "WebhookResponse.status");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WebhookResponse value)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Status != null)
			{
				writer.WritePropertyName("status");
				writer.WriteString(value.Status);
			}
			writer.WriteEndObject();
		}

		internal static WidgetURLResponse ReadWidgetURLResponse(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WidgetURLResponse();
			IHaivenJsonNode member;
			if (node.TryGetProperty("url", out member))
				value.Url = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "WidgetURLResponse.url");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WidgetURLResponse value)
		{
			writer.WriteStartObject();
			if (value.Url != null)
			{
				writer.WritePropertyName("url");
				writer.WriteString(value.Url);
			}
			writer.WriteEndObject();
		}

		internal static PostAuthHandoffExchangeBody ReadPostAuthHandoffExchangeBody(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new PostAuthHandoffExchangeBody();
			IHaivenJsonNode member;
			if (node.TryGetProperty("code", out member))
				value.Code = HaivenJsonRead.String(member, "PostAuthHandoffExchangeBody.code");
			else
				throw HaivenJsonRead.Missing("PostAuthHandoffExchangeBody.code");
			if (node.TryGetProperty("code_verifier", out member))
				value.CodeVerifier = HaivenJsonRead.String(member, "PostAuthHandoffExchangeBody.code_verifier");
			else
				throw HaivenJsonRead.Missing("PostAuthHandoffExchangeBody.code_verifier");
			if (node.TryGetProperty("environment_id", out member))
				value.EnvironmentId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PostAuthHandoffExchangeBody.environment_id");
			if (node.TryGetProperty("integration_id", out member))
				value.IntegrationId = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.String(member, "PostAuthHandoffExchangeBody.integration_id");
			if (node.TryGetProperty("redirect_uri", out member))
				value.RedirectUri = HaivenJsonRead.String(member, "PostAuthHandoffExchangeBody.redirect_uri");
			else
				throw HaivenJsonRead.Missing("PostAuthHandoffExchangeBody.redirect_uri");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, PostAuthHandoffExchangeBody value)
		{
			writer.WriteStartObject();
			if (value.Code != null)
			{
				writer.WritePropertyName("code");
				writer.WriteString(value.Code);
			}
			if (value.CodeVerifier != null)
			{
				writer.WritePropertyName("code_verifier");
				writer.WriteString(value.CodeVerifier);
			}
			if (value.EnvironmentId != null)
			{
				writer.WritePropertyName("environment_id");
				writer.WriteString(value.EnvironmentId);
			}
			if (value.IntegrationId != null)
			{
				writer.WritePropertyName("integration_id");
				writer.WriteString(value.IntegrationId);
			}
			if (value.RedirectUri != null)
			{
				writer.WritePropertyName("redirect_uri");
				writer.WriteString(value.RedirectUri);
			}
			writer.WriteEndObject();
		}

		/// <summary>Writes any generated REST type; false for anything else.</summary>
		internal static bool TryWrite(IHaivenJsonWriter writer, object value)
		{
			switch (value)
			{
				case AcceptRequest v0: Write(writer, v0); return true;
				case AccessAgeVerificationRequest v1: Write(writer, v1); return true;
				case AccountBan v2: Write(writer, v2); return true;
				case AccountBanAppealRequest v3: Write(writer, v3); return true;
				case AccountBanResponse v4: Write(writer, v4); return true;
				case AccountEntitlementsResponse v5: Write(writer, v5); return true;
				case AccountSettings v6: Write(writer, v6); return true;
				case AgeAppealRequest v7: Write(writer, v7); return true;
				case AgeCheckRequest v8: Write(writer, v8); return true;
				case AgeCheckResponse v9: Write(writer, v9); return true;
				case AgeGateChallengeInfo v10: Write(writer, v10); return true;
				case AgeGateRequirementsResponse v11: Write(writer, v11); return true;
				case AgeGateStatus v12: Write(writer, v12); return true;
				case AgeGateUpgradeResponse v13: Write(writer, v13); return true;
				case AgeKeyVerificationRequest v14: Write(writer, v14); return true;
				case AnalyticsContext v15: Write(writer, v15); return true;
				case AnalyticsEvent v16: Write(writer, v16); return true;
				case AnalyticsRejection v17: Write(writer, v17); return true;
				case AnalyticsSDK v18: Write(writer, v18); return true;
				case Announcement v19: Write(writer, v19); return true;
				case AnnouncementPage v20: Write(writer, v20); return true;
				case AppCommunitiesResponse v21: Write(writer, v21); return true;
				case AppCommunityCard v22: Write(writer, v22); return true;
				case AppMedia v23: Write(writer, v23); return true;
				case AppPage v24: Write(writer, v24); return true;
				case AppReportRequest v25: Write(writer, v25); return true;
				case AppearanceSettings v26: Write(writer, v26); return true;
				case AudienceSetting v27: Write(writer, v27); return true;
				case Availability v28: Write(writer, v28); return true;
				case AvatarFrame v29: Write(writer, v29); return true;
				case AvatarFramesResponse v30: Write(writer, v30); return true;
				case BanAppealRequest v31: Write(writer, v31); return true;
				case BlockedUser v32: Write(writer, v32); return true;
				case CatalogOffer v33: Write(writer, v33); return true;
				case CatalogPage v34: Write(writer, v34); return true;
				case ChallengeInfo v35: Write(writer, v35); return true;
				case ChangePasswordRequest v36: Write(writer, v36); return true;
				case Channel v37: Write(writer, v37); return true;
				case ChannelAudience v38: Write(writer, v38); return true;
				case ChannelResponse v39: Write(writer, v39); return true;
				case ClaimRewardRequest v40: Write(writer, v40); return true;
				case CommunitiesListResponse v41: Write(writer, v41); return true;
				case CommunityGroupMembersPage v42: Write(writer, v42); return true;
				case CommunityGroupSummary v43: Write(writer, v43); return true;
				case CommunityJoinRequest v44: Write(writer, v44); return true;
				case CommunityJoinRequestsPage v45: Write(writer, v45); return true;
				case CommunityMembersPage v46: Write(writer, v46); return true;
				case CommunityReportRequest v47: Write(writer, v47); return true;
				case CommunityResponse v48: Write(writer, v48); return true;
				case CommunityRoleSummary v49: Write(writer, v49); return true;
				case CommunityStatsResponse v50: Write(writer, v50); return true;
				case CompleteCommunityImageRequest v51: Write(writer, v51); return true;
				case CompleteUserImageRequest v52: Write(writer, v52); return true;
				case ConfirmForgotPasswordRequest v53: Write(writer, v53); return true;
				case ConfirmReenableRequest v54: Write(writer, v54); return true;
				case ConfirmValidationCodeRequest v55: Write(writer, v55); return true;
				case ConnectIDVerificationRequest v56: Write(writer, v56); return true;
				case ConsumeItemResponse v57: Write(writer, v57); return true;
				case CreateChannelRequest v58: Write(writer, v58); return true;
				case CreateChannelRow v59: Write(writer, v59); return true;
				case CreateCommunityImageRequest v60: Write(writer, v60); return true;
				case CreateCommunityInviteRequest v61: Write(writer, v61); return true;
				case CreateCommunityRequest v62: Write(writer, v62); return true;
				case CreateGroupRequest v63: Write(writer, v63); return true;
				case CreateHandoffRequest v64: Write(writer, v64); return true;
				case CreateHandoffResponse v65: Write(writer, v65); return true;
				case CreateImageItemResponse v66: Write(writer, v66); return true;
				case CreateRequest v67: Write(writer, v67); return true;
				case CreateResponse v68: Write(writer, v68); return true;
				case CreateRoleRequest v69: Write(writer, v69); return true;
				case CreateUserImageRequest v70: Write(writer, v70); return true;
				case CreditCardVerificationRequest v71: Write(writer, v71); return true;
				case CurrentUserSessionResponse v72: Write(writer, v72); return true;
				case CustomAgeVerificationRequest v73: Write(writer, v73); return true;
				case CustomEmoji v74: Write(writer, v74); return true;
				case DM v75: Write(writer, v75); return true;
				case DMListing v76: Write(writer, v76); return true;
				case DMMember v77: Write(writer, v77); return true;
				case DataExportDownloadResponse v78: Write(writer, v78); return true;
				case DataExportResponse v79: Write(writer, v79); return true;
				case DataExportStatusResponse v80: Write(writer, v80); return true;
				case DataExportTooSoonErrorResponse v81: Write(writer, v81); return true;
				case DeclareChatRequest v82: Write(writer, v82); return true;
				case DeclareChatResponse v83: Write(writer, v83); return true;
				case Definition v84: Write(writer, v84); return true;
				case DisableAccountResponse v85: Write(writer, v85); return true;
				case DisablePreviewResponse v86: Write(writer, v86); return true;
				case DocumentResponse v87: Write(writer, v87); return true;
				case DocumentState v88: Write(writer, v88); return true;
				case EditMessageRequest v89: Write(writer, v89); return true;
				case EmailNotifications v90: Write(writer, v90); return true;
				case Emoji v91: Write(writer, v91); return true;
				case EnableFeatureRequest v92: Write(writer, v92); return true;
				case EngineSnapshot v93: Write(writer, v93); return true;
				case EntitlementResponse v94: Write(writer, v94); return true;
				case EntityInfo v95: Write(writer, v95); return true;
				case ErrorResponse v96: Write(writer, v96); return true;
				case ExchangeHandoffResponse v97: Write(writer, v97); return true;
				case ExternalLink v98: Write(writer, v98); return true;
				case FacialAgeEstimationOptions v99: Write(writer, v99); return true;
				case FacialAgeEstimationRequest v100: Write(writer, v100); return true;
				case FeaturedApp v101: Write(writer, v101); return true;
				case FederatedResultRequest v102: Write(writer, v102); return true;
				case FederatedResultResponse v103: Write(writer, v103); return true;
				case FeedbackRequest v104: Write(writer, v104); return true;
				case FeedbackResult v105: Write(writer, v105); return true;
				case FeedbackScreenshot v106: Write(writer, v106); return true;
				case FetchMessagesResponse v107: Write(writer, v107); return true;
				case ForgotPasswordRequest v108: Write(writer, v108); return true;
				case FriendListing v109: Write(writer, v109); return true;
				case FriendOptions v110: Write(writer, v110); return true;
				case FriendRequest v111: Write(writer, v111); return true;
				case GameAccessResponse v112: Write(writer, v112); return true;
				case GameChatBootstrap v113: Write(writer, v113); return true;
				case GameChatChannel v114: Write(writer, v114); return true;
				case GameCredentialResponse v115: Write(writer, v115); return true;
				case GameCredentialsResponse v116: Write(writer, v116); return true;
				case GenerateOTPResponse v117: Write(writer, v117); return true;
				case GlobalChat v118: Write(writer, v118); return true;
				case GrantItemResponse v119: Write(writer, v119); return true;
				case GroupResponse v120: Write(writer, v120); return true;
				case HandoffCredential v121: Write(writer, v121); return true;
				case HandoffEntry v122: Write(writer, v122); return true;
				case IDVerificationRequest v123: Write(writer, v123); return true;
				case IngestAnalyticsRequest v124: Write(writer, v124); return true;
				case IngestAnalyticsResponse v125: Write(writer, v125); return true;
				case Interests v126: Write(writer, v126); return true;
				case InventoryItemResponse v127: Write(writer, v127); return true;
				case InventoryResponse v128: Write(writer, v128); return true;
				case InviteRequest v129: Write(writer, v129); return true;
				case InviteResponse v130: Write(writer, v130); return true;
				case ItemQuantityRequest v131: Write(writer, v131); return true;
				case JoinRequest v132: Write(writer, v132); return true;
				case JoinResponse v133: Write(writer, v133); return true;
				case JurisdictionAppealRequest v134: Write(writer, v134); return true;
				case KeysResponse v135: Write(writer, v135); return true;
				case ListCommunityMembersResponse v136: Write(writer, v136); return true;
				case ListExternalLinks v137: Write(writer, v137); return true;
				case ListResponse v138: Write(writer, v138); return true;
				case ListSessionsResponse v139: Write(writer, v139); return true;
				case ListedSession v140: Write(writer, v140); return true;
				case LockedFeature v141: Write(writer, v141); return true;
				case LoginRequest v142: Write(writer, v142); return true;
				case LoginResponse v143: Write(writer, v143); return true;
				case MemberChat v144: Write(writer, v144); return true;
				case MessageEvent v145: Write(writer, v145); return true;
				case MessageReportRequest v146: Write(writer, v146); return true;
				case MessageResponse v147: Write(writer, v147); return true;
				case MessageSubmission v148: Write(writer, v148); return true;
				case Motd v149: Write(writer, v149); return true;
				case Notification v150: Write(writer, v150); return true;
				case NotificationsSettings v151: Write(writer, v151); return true;
				case OnLoadResponse v152: Write(writer, v152); return true;
				case OwnedCommunitiesErrorResponse v153: Write(writer, v153); return true;
				case OwnedCommunity v154: Write(writer, v154); return true;
				case Pack v155: Write(writer, v155); return true;
				case ParentLinkCancelResponse v156: Write(writer, v156); return true;
				case ParentLinkInviteRequest v157: Write(writer, v157); return true;
				case ParentLinkInviteResponse v158: Write(writer, v158); return true;
				case ParentLinkStatus v159: Write(writer, v159); return true;
				case PlayerStatus v160: Write(writer, v160); return true;
				case PreferenceSettings v161: Write(writer, v161); return true;
				case PresenceMessage v162: Write(writer, v162); return true;
				case PrivacySettings v163: Write(writer, v163); return true;
				case Profile v164: Write(writer, v164); return true;
				case ProfileStudio v165: Write(writer, v165); return true;
				case PublicCommunitiesListResponse v166: Write(writer, v166); return true;
				case PublicStudioApp v167: Write(writer, v167); return true;
				case PublicStudioAppTag v168: Write(writer, v168); return true;
				case PublicUserProfileResponse v169: Write(writer, v169); return true;
				case Purchase v170: Write(writer, v170); return true;
				case PushNotifications v171: Write(writer, v171); return true;
				case Reaction v172: Write(writer, v172); return true;
				case Reactor v173: Write(writer, v173); return true;
				case ReenableRequest v174: Write(writer, v174); return true;
				case ReferralResponse v175: Write(writer, v175); return true;
				case RefreshRequest v176: Write(writer, v176); return true;
				case RemovedFriend v177: Write(writer, v177); return true;
				case ReportRequest v178: Write(writer, v178); return true;
				case ReportTelemetryErrorRequest v179: Write(writer, v179); return true;
				case ReportTelemetryErrorResponse v180: Write(writer, v180); return true;
				case RequestAccessRequest v181: Write(writer, v181); return true;
				case Requirements v182: Write(writer, v182); return true;
				case ResendConfirmationCodeRequest v183: Write(writer, v183); return true;
				case ResendConfirmationCodeResponse v184: Write(writer, v184); return true;
				case ReservePurchaseRequest v185: Write(writer, v185); return true;
				case RespondToChallengeRequest v186: Write(writer, v186); return true;
				case RewardClaimResponse v187: Write(writer, v187); return true;
				case RewardEligibilityResponse v188: Write(writer, v188); return true;
				case Role v189: Write(writer, v189); return true;
				case Roster v190: Write(writer, v190); return true;
				case RosterMember v191: Write(writer, v191); return true;
				case RunResult v192: Write(writer, v192); return true;
				case Scanning v193: Write(writer, v193); return true;
				case ScreenshotItem v194: Write(writer, v194); return true;
				case SearchMatchResponse v195: Write(writer, v195); return true;
				case SendChallengeEmailRequest v196: Write(writer, v196); return true;
				case SendMessageRequest v197: Write(writer, v197); return true;
				case ServerClaimRewardRequest v198: Write(writer, v198); return true;
				case SessionInfo v199: Write(writer, v199); return true;
				case SessionList v200: Write(writer, v200); return true;
				case SessionResponse v201: Write(writer, v201); return true;
				case SetStatusRequest v202: Write(writer, v202); return true;
				case SetUpPasswordRequest v203: Write(writer, v203); return true;
				case Shelf v204: Write(writer, v204); return true;
				case SignInIdentity v205: Write(writer, v205); return true;
				case SignInMethodsResponse v206: Write(writer, v206); return true;
				case SignInRefusedErrorResponse v207: Write(writer, v207); return true;
				case SignupChallengeInfo v208: Write(writer, v208); return true;
				case SignupRequest v209: Write(writer, v209); return true;
				case SignupResponse v210: Write(writer, v210); return true;
				case Standing v211: Write(writer, v211); return true;
				case StartFederatedLinkResponse v212: Write(writer, v212); return true;
				case Status v213: Write(writer, v213); return true;
				case StoreApp v214: Write(writer, v214); return true;
				case StoreArtItem v215: Write(writer, v215); return true;
				case StoreCard v216: Write(writer, v216); return true;
				case StoreFront v217: Write(writer, v217); return true;
				case StoreStudio v218: Write(writer, v218); return true;
				case StudioMemberResponse v219: Write(writer, v219); return true;
				case StudioOutcome v220: Write(writer, v220); return true;
				case StudioProfileResponse v221: Write(writer, v221); return true;
				case StudioSuccessor v222: Write(writer, v222); return true;
				case SubmitRequest v223: Write(writer, v223); return true;
				case SubscriptionState v224: Write(writer, v224); return true;
				case Summary v225: Write(writer, v225); return true;
				case SystemRequirements v226: Write(writer, v226); return true;
				case Tag v227: Write(writer, v227); return true;
				case TelemetryAnnotation v228: Write(writer, v228); return true;
				case TelemetryError v229: Write(writer, v229); return true;
				case TransferCommunityRequest v230: Write(writer, v230); return true;
				case TrustedAdultVerificationRequest v231: Write(writer, v231); return true;
				case UnreadCount v232: Write(writer, v232); return true;
				case UpdateChannelRequest v233: Write(writer, v233); return true;
				case UpdateChannelRow v234: Write(writer, v234); return true;
				case UpdateCommunityRequest v235: Write(writer, v235); return true;
				case UpdateRequest v236: Write(writer, v236); return true;
				case UpdateRoleRequest v237: Write(writer, v237); return true;
				case UpdateUserProfileRequest v238: Write(writer, v238); return true;
				case UpdateUserProfileResponse v239: Write(writer, v239); return true;
				case UpdateUserRequest v240: Write(writer, v240); return true;
				case UserBlock v241: Write(writer, v241); return true;
				case UserFeedbackRequest v242: Write(writer, v242); return true;
				case UserFriendSetting v243: Write(writer, v243); return true;
				case UserInfo v244: Write(writer, v244); return true;
				case UserProfileResponse v245: Write(writer, v245); return true;
				case UserRelationship v246: Write(writer, v246); return true;
				case UserSettingsData v247: Write(writer, v247); return true;
				case ValidateEmailRequest v248: Write(writer, v248); return true;
				case ValidateEmailResponse v249: Write(writer, v249); return true;
				case VerificationCriteria v250: Write(writer, v250); return true;
				case VerificationHandleResponse v251: Write(writer, v251); return true;
				case VerificationOptions v252: Write(writer, v252); return true;
				case VerificationSubject v253: Write(writer, v253); return true;
				case VideoItem v254: Write(writer, v254); return true;
				case WebhookResponse v255: Write(writer, v255); return true;
				case WidgetURLResponse v256: Write(writer, v256); return true;
				case PostAuthHandoffExchangeBody v257: Write(writer, v257); return true;
				default: return false;
			}
		}

		/// <summary>Reads a generated REST type named at run time; false for anything else.</summary>
		internal static bool TryRead(Type type, IHaivenJsonNode node, out object? value)
		{
			if (type == typeof(AcceptRequest)) { value = ReadAcceptRequest(node, "AcceptRequest"); return true; }
			if (type == typeof(AccessAgeVerificationRequest)) { value = ReadAccessAgeVerificationRequest(node, "AccessAgeVerificationRequest"); return true; }
			if (type == typeof(AccountBan)) { value = ReadAccountBan(node, "AccountBan"); return true; }
			if (type == typeof(AccountBanAppealRequest)) { value = ReadAccountBanAppealRequest(node, "AccountBanAppealRequest"); return true; }
			if (type == typeof(AccountBanResponse)) { value = ReadAccountBanResponse(node, "AccountBanResponse"); return true; }
			if (type == typeof(AccountEntitlementsResponse)) { value = ReadAccountEntitlementsResponse(node, "AccountEntitlementsResponse"); return true; }
			if (type == typeof(AccountSettings)) { value = ReadAccountSettings(node, "AccountSettings"); return true; }
			if (type == typeof(AgeAppealRequest)) { value = ReadAgeAppealRequest(node, "AgeAppealRequest"); return true; }
			if (type == typeof(AgeCheckRequest)) { value = ReadAgeCheckRequest(node, "AgeCheckRequest"); return true; }
			if (type == typeof(AgeCheckResponse)) { value = ReadAgeCheckResponse(node, "AgeCheckResponse"); return true; }
			if (type == typeof(AgeGateChallengeInfo)) { value = ReadAgeGateChallengeInfo(node, "AgeGateChallengeInfo"); return true; }
			if (type == typeof(AgeGateRequirementsResponse)) { value = ReadAgeGateRequirementsResponse(node, "AgeGateRequirementsResponse"); return true; }
			if (type == typeof(AgeGateStatus)) { value = ReadAgeGateStatus(node, "AgeGateStatus"); return true; }
			if (type == typeof(AgeGateUpgradeResponse)) { value = ReadAgeGateUpgradeResponse(node, "AgeGateUpgradeResponse"); return true; }
			if (type == typeof(AgeKeyVerificationRequest)) { value = ReadAgeKeyVerificationRequest(node, "AgeKeyVerificationRequest"); return true; }
			if (type == typeof(AnalyticsContext)) { value = ReadAnalyticsContext(node, "AnalyticsContext"); return true; }
			if (type == typeof(AnalyticsEvent)) { value = ReadAnalyticsEvent(node, "AnalyticsEvent"); return true; }
			if (type == typeof(AnalyticsRejection)) { value = ReadAnalyticsRejection(node, "AnalyticsRejection"); return true; }
			if (type == typeof(AnalyticsSDK)) { value = ReadAnalyticsSDK(node, "AnalyticsSDK"); return true; }
			if (type == typeof(Announcement)) { value = ReadAnnouncement(node, "Announcement"); return true; }
			if (type == typeof(AnnouncementPage)) { value = ReadAnnouncementPage(node, "AnnouncementPage"); return true; }
			if (type == typeof(AppCommunitiesResponse)) { value = ReadAppCommunitiesResponse(node, "AppCommunitiesResponse"); return true; }
			if (type == typeof(AppCommunityCard)) { value = ReadAppCommunityCard(node, "AppCommunityCard"); return true; }
			if (type == typeof(AppMedia)) { value = ReadAppMedia(node, "AppMedia"); return true; }
			if (type == typeof(AppPage)) { value = ReadAppPage(node, "AppPage"); return true; }
			if (type == typeof(AppReportRequest)) { value = ReadAppReportRequest(node, "AppReportRequest"); return true; }
			if (type == typeof(AppearanceSettings)) { value = ReadAppearanceSettings(node, "AppearanceSettings"); return true; }
			if (type == typeof(AudienceSetting)) { value = ReadAudienceSetting(node, "AudienceSetting"); return true; }
			if (type == typeof(Availability)) { value = ReadAvailability(node, "Availability"); return true; }
			if (type == typeof(AvatarFrame)) { value = ReadAvatarFrame(node, "AvatarFrame"); return true; }
			if (type == typeof(AvatarFramesResponse)) { value = ReadAvatarFramesResponse(node, "AvatarFramesResponse"); return true; }
			if (type == typeof(BanAppealRequest)) { value = ReadBanAppealRequest(node, "BanAppealRequest"); return true; }
			if (type == typeof(BlockedUser)) { value = ReadBlockedUser(node, "BlockedUser"); return true; }
			if (type == typeof(CatalogOffer)) { value = ReadCatalogOffer(node, "CatalogOffer"); return true; }
			if (type == typeof(CatalogPage)) { value = ReadCatalogPage(node, "CatalogPage"); return true; }
			if (type == typeof(ChallengeInfo)) { value = ReadChallengeInfo(node, "ChallengeInfo"); return true; }
			if (type == typeof(ChangePasswordRequest)) { value = ReadChangePasswordRequest(node, "ChangePasswordRequest"); return true; }
			if (type == typeof(Channel)) { value = ReadChannel(node, "Channel"); return true; }
			if (type == typeof(ChannelAudience)) { value = ReadChannelAudience(node, "ChannelAudience"); return true; }
			if (type == typeof(ChannelResponse)) { value = ReadChannelResponse(node, "ChannelResponse"); return true; }
			if (type == typeof(ClaimRewardRequest)) { value = ReadClaimRewardRequest(node, "ClaimRewardRequest"); return true; }
			if (type == typeof(CommunitiesListResponse)) { value = ReadCommunitiesListResponse(node, "CommunitiesListResponse"); return true; }
			if (type == typeof(CommunityGroupMembersPage)) { value = ReadCommunityGroupMembersPage(node, "CommunityGroupMembersPage"); return true; }
			if (type == typeof(CommunityGroupSummary)) { value = ReadCommunityGroupSummary(node, "CommunityGroupSummary"); return true; }
			if (type == typeof(CommunityJoinRequest)) { value = ReadCommunityJoinRequest(node, "CommunityJoinRequest"); return true; }
			if (type == typeof(CommunityJoinRequestsPage)) { value = ReadCommunityJoinRequestsPage(node, "CommunityJoinRequestsPage"); return true; }
			if (type == typeof(CommunityMembersPage)) { value = ReadCommunityMembersPage(node, "CommunityMembersPage"); return true; }
			if (type == typeof(CommunityReportRequest)) { value = ReadCommunityReportRequest(node, "CommunityReportRequest"); return true; }
			if (type == typeof(CommunityResponse)) { value = ReadCommunityResponse(node, "CommunityResponse"); return true; }
			if (type == typeof(CommunityRoleSummary)) { value = ReadCommunityRoleSummary(node, "CommunityRoleSummary"); return true; }
			if (type == typeof(CommunityStatsResponse)) { value = ReadCommunityStatsResponse(node, "CommunityStatsResponse"); return true; }
			if (type == typeof(CompleteCommunityImageRequest)) { value = ReadCompleteCommunityImageRequest(node, "CompleteCommunityImageRequest"); return true; }
			if (type == typeof(CompleteUserImageRequest)) { value = ReadCompleteUserImageRequest(node, "CompleteUserImageRequest"); return true; }
			if (type == typeof(ConfirmForgotPasswordRequest)) { value = ReadConfirmForgotPasswordRequest(node, "ConfirmForgotPasswordRequest"); return true; }
			if (type == typeof(ConfirmReenableRequest)) { value = ReadConfirmReenableRequest(node, "ConfirmReenableRequest"); return true; }
			if (type == typeof(ConfirmValidationCodeRequest)) { value = ReadConfirmValidationCodeRequest(node, "ConfirmValidationCodeRequest"); return true; }
			if (type == typeof(ConnectIDVerificationRequest)) { value = ReadConnectIDVerificationRequest(node, "ConnectIDVerificationRequest"); return true; }
			if (type == typeof(ConsumeItemResponse)) { value = ReadConsumeItemResponse(node, "ConsumeItemResponse"); return true; }
			if (type == typeof(CreateChannelRequest)) { value = ReadCreateChannelRequest(node, "CreateChannelRequest"); return true; }
			if (type == typeof(CreateChannelRow)) { value = ReadCreateChannelRow(node, "CreateChannelRow"); return true; }
			if (type == typeof(CreateCommunityImageRequest)) { value = ReadCreateCommunityImageRequest(node, "CreateCommunityImageRequest"); return true; }
			if (type == typeof(CreateCommunityInviteRequest)) { value = ReadCreateCommunityInviteRequest(node, "CreateCommunityInviteRequest"); return true; }
			if (type == typeof(CreateCommunityRequest)) { value = ReadCreateCommunityRequest(node, "CreateCommunityRequest"); return true; }
			if (type == typeof(CreateGroupRequest)) { value = ReadCreateGroupRequest(node, "CreateGroupRequest"); return true; }
			if (type == typeof(CreateHandoffRequest)) { value = ReadCreateHandoffRequest(node, "CreateHandoffRequest"); return true; }
			if (type == typeof(CreateHandoffResponse)) { value = ReadCreateHandoffResponse(node, "CreateHandoffResponse"); return true; }
			if (type == typeof(CreateImageItemResponse)) { value = ReadCreateImageItemResponse(node, "CreateImageItemResponse"); return true; }
			if (type == typeof(CreateRequest)) { value = ReadCreateRequest(node, "CreateRequest"); return true; }
			if (type == typeof(CreateResponse)) { value = ReadCreateResponse(node, "CreateResponse"); return true; }
			if (type == typeof(CreateRoleRequest)) { value = ReadCreateRoleRequest(node, "CreateRoleRequest"); return true; }
			if (type == typeof(CreateUserImageRequest)) { value = ReadCreateUserImageRequest(node, "CreateUserImageRequest"); return true; }
			if (type == typeof(CreditCardVerificationRequest)) { value = ReadCreditCardVerificationRequest(node, "CreditCardVerificationRequest"); return true; }
			if (type == typeof(CurrentUserSessionResponse)) { value = ReadCurrentUserSessionResponse(node, "CurrentUserSessionResponse"); return true; }
			if (type == typeof(CustomAgeVerificationRequest)) { value = ReadCustomAgeVerificationRequest(node, "CustomAgeVerificationRequest"); return true; }
			if (type == typeof(CustomEmoji)) { value = ReadCustomEmoji(node, "CustomEmoji"); return true; }
			if (type == typeof(DM)) { value = ReadDM(node, "DM"); return true; }
			if (type == typeof(DMListing)) { value = ReadDMListing(node, "DMListing"); return true; }
			if (type == typeof(DMMember)) { value = ReadDMMember(node, "DMMember"); return true; }
			if (type == typeof(DataExportDownloadResponse)) { value = ReadDataExportDownloadResponse(node, "DataExportDownloadResponse"); return true; }
			if (type == typeof(DataExportResponse)) { value = ReadDataExportResponse(node, "DataExportResponse"); return true; }
			if (type == typeof(DataExportStatusResponse)) { value = ReadDataExportStatusResponse(node, "DataExportStatusResponse"); return true; }
			if (type == typeof(DataExportTooSoonErrorResponse)) { value = ReadDataExportTooSoonErrorResponse(node, "DataExportTooSoonErrorResponse"); return true; }
			if (type == typeof(DeclareChatRequest)) { value = ReadDeclareChatRequest(node, "DeclareChatRequest"); return true; }
			if (type == typeof(DeclareChatResponse)) { value = ReadDeclareChatResponse(node, "DeclareChatResponse"); return true; }
			if (type == typeof(Definition)) { value = ReadDefinition(node, "Definition"); return true; }
			if (type == typeof(DisableAccountResponse)) { value = ReadDisableAccountResponse(node, "DisableAccountResponse"); return true; }
			if (type == typeof(DisablePreviewResponse)) { value = ReadDisablePreviewResponse(node, "DisablePreviewResponse"); return true; }
			if (type == typeof(DocumentResponse)) { value = ReadDocumentResponse(node, "DocumentResponse"); return true; }
			if (type == typeof(DocumentState)) { value = ReadDocumentState(node, "DocumentState"); return true; }
			if (type == typeof(EditMessageRequest)) { value = ReadEditMessageRequest(node, "EditMessageRequest"); return true; }
			if (type == typeof(EmailNotifications)) { value = ReadEmailNotifications(node, "EmailNotifications"); return true; }
			if (type == typeof(Emoji)) { value = ReadEmoji(node, "Emoji"); return true; }
			if (type == typeof(EnableFeatureRequest)) { value = ReadEnableFeatureRequest(node, "EnableFeatureRequest"); return true; }
			if (type == typeof(EngineSnapshot)) { value = ReadEngineSnapshot(node, "EngineSnapshot"); return true; }
			if (type == typeof(EntitlementResponse)) { value = ReadEntitlementResponse(node, "EntitlementResponse"); return true; }
			if (type == typeof(EntityInfo)) { value = ReadEntityInfo(node, "EntityInfo"); return true; }
			if (type == typeof(ErrorResponse)) { value = ReadErrorResponse(node, "ErrorResponse"); return true; }
			if (type == typeof(ExchangeHandoffResponse)) { value = ReadExchangeHandoffResponse(node, "ExchangeHandoffResponse"); return true; }
			if (type == typeof(ExternalLink)) { value = ReadExternalLink(node, "ExternalLink"); return true; }
			if (type == typeof(FacialAgeEstimationOptions)) { value = ReadFacialAgeEstimationOptions(node, "FacialAgeEstimationOptions"); return true; }
			if (type == typeof(FacialAgeEstimationRequest)) { value = ReadFacialAgeEstimationRequest(node, "FacialAgeEstimationRequest"); return true; }
			if (type == typeof(FeaturedApp)) { value = ReadFeaturedApp(node, "FeaturedApp"); return true; }
			if (type == typeof(FederatedResultRequest)) { value = ReadFederatedResultRequest(node, "FederatedResultRequest"); return true; }
			if (type == typeof(FederatedResultResponse)) { value = ReadFederatedResultResponse(node, "FederatedResultResponse"); return true; }
			if (type == typeof(FeedbackRequest)) { value = ReadFeedbackRequest(node, "FeedbackRequest"); return true; }
			if (type == typeof(FeedbackResult)) { value = ReadFeedbackResult(node, "FeedbackResult"); return true; }
			if (type == typeof(FeedbackScreenshot)) { value = ReadFeedbackScreenshot(node, "FeedbackScreenshot"); return true; }
			if (type == typeof(FetchMessagesResponse)) { value = ReadFetchMessagesResponse(node, "FetchMessagesResponse"); return true; }
			if (type == typeof(ForgotPasswordRequest)) { value = ReadForgotPasswordRequest(node, "ForgotPasswordRequest"); return true; }
			if (type == typeof(FriendListing)) { value = ReadFriendListing(node, "FriendListing"); return true; }
			if (type == typeof(FriendOptions)) { value = ReadFriendOptions(node, "FriendOptions"); return true; }
			if (type == typeof(FriendRequest)) { value = ReadFriendRequest(node, "FriendRequest"); return true; }
			if (type == typeof(GameAccessResponse)) { value = ReadGameAccessResponse(node, "GameAccessResponse"); return true; }
			if (type == typeof(GameChatBootstrap)) { value = ReadGameChatBootstrap(node, "GameChatBootstrap"); return true; }
			if (type == typeof(GameChatChannel)) { value = ReadGameChatChannel(node, "GameChatChannel"); return true; }
			if (type == typeof(GameCredentialResponse)) { value = ReadGameCredentialResponse(node, "GameCredentialResponse"); return true; }
			if (type == typeof(GameCredentialsResponse)) { value = ReadGameCredentialsResponse(node, "GameCredentialsResponse"); return true; }
			if (type == typeof(GenerateOTPResponse)) { value = ReadGenerateOTPResponse(node, "GenerateOTPResponse"); return true; }
			if (type == typeof(GlobalChat)) { value = ReadGlobalChat(node, "GlobalChat"); return true; }
			if (type == typeof(GrantItemResponse)) { value = ReadGrantItemResponse(node, "GrantItemResponse"); return true; }
			if (type == typeof(GroupResponse)) { value = ReadGroupResponse(node, "GroupResponse"); return true; }
			if (type == typeof(HandoffCredential)) { value = ReadHandoffCredential(node, "HandoffCredential"); return true; }
			if (type == typeof(HandoffEntry)) { value = ReadHandoffEntry(node, "HandoffEntry"); return true; }
			if (type == typeof(IDVerificationRequest)) { value = ReadIDVerificationRequest(node, "IDVerificationRequest"); return true; }
			if (type == typeof(IngestAnalyticsRequest)) { value = ReadIngestAnalyticsRequest(node, "IngestAnalyticsRequest"); return true; }
			if (type == typeof(IngestAnalyticsResponse)) { value = ReadIngestAnalyticsResponse(node, "IngestAnalyticsResponse"); return true; }
			if (type == typeof(Interests)) { value = ReadInterests(node, "Interests"); return true; }
			if (type == typeof(InventoryItemResponse)) { value = ReadInventoryItemResponse(node, "InventoryItemResponse"); return true; }
			if (type == typeof(InventoryResponse)) { value = ReadInventoryResponse(node, "InventoryResponse"); return true; }
			if (type == typeof(InviteRequest)) { value = ReadInviteRequest(node, "InviteRequest"); return true; }
			if (type == typeof(InviteResponse)) { value = ReadInviteResponse(node, "InviteResponse"); return true; }
			if (type == typeof(ItemQuantityRequest)) { value = ReadItemQuantityRequest(node, "ItemQuantityRequest"); return true; }
			if (type == typeof(JoinRequest)) { value = ReadJoinRequest(node, "JoinRequest"); return true; }
			if (type == typeof(JoinResponse)) { value = ReadJoinResponse(node, "JoinResponse"); return true; }
			if (type == typeof(JurisdictionAppealRequest)) { value = ReadJurisdictionAppealRequest(node, "JurisdictionAppealRequest"); return true; }
			if (type == typeof(KeysResponse)) { value = ReadKeysResponse(node, "KeysResponse"); return true; }
			if (type == typeof(ListCommunityMembersResponse)) { value = ReadListCommunityMembersResponse(node, "ListCommunityMembersResponse"); return true; }
			if (type == typeof(ListExternalLinks)) { value = ReadListExternalLinks(node, "ListExternalLinks"); return true; }
			if (type == typeof(ListResponse)) { value = ReadListResponse(node, "ListResponse"); return true; }
			if (type == typeof(ListSessionsResponse)) { value = ReadListSessionsResponse(node, "ListSessionsResponse"); return true; }
			if (type == typeof(ListedSession)) { value = ReadListedSession(node, "ListedSession"); return true; }
			if (type == typeof(LockedFeature)) { value = ReadLockedFeature(node, "LockedFeature"); return true; }
			if (type == typeof(LoginRequest)) { value = ReadLoginRequest(node, "LoginRequest"); return true; }
			if (type == typeof(LoginResponse)) { value = ReadLoginResponse(node, "LoginResponse"); return true; }
			if (type == typeof(MemberChat)) { value = ReadMemberChat(node, "MemberChat"); return true; }
			if (type == typeof(MessageEvent)) { value = ReadMessageEvent(node, "MessageEvent"); return true; }
			if (type == typeof(MessageReportRequest)) { value = ReadMessageReportRequest(node, "MessageReportRequest"); return true; }
			if (type == typeof(MessageResponse)) { value = ReadMessageResponse(node, "MessageResponse"); return true; }
			if (type == typeof(MessageSubmission)) { value = ReadMessageSubmission(node, "MessageSubmission"); return true; }
			if (type == typeof(Motd)) { value = ReadMotd(node, "Motd"); return true; }
			if (type == typeof(Notification)) { value = ReadNotification(node, "Notification"); return true; }
			if (type == typeof(NotificationsSettings)) { value = ReadNotificationsSettings(node, "NotificationsSettings"); return true; }
			if (type == typeof(OnLoadResponse)) { value = ReadOnLoadResponse(node, "OnLoadResponse"); return true; }
			if (type == typeof(OwnedCommunitiesErrorResponse)) { value = ReadOwnedCommunitiesErrorResponse(node, "OwnedCommunitiesErrorResponse"); return true; }
			if (type == typeof(OwnedCommunity)) { value = ReadOwnedCommunity(node, "OwnedCommunity"); return true; }
			if (type == typeof(Pack)) { value = ReadPack(node, "Pack"); return true; }
			if (type == typeof(ParentLinkCancelResponse)) { value = ReadParentLinkCancelResponse(node, "ParentLinkCancelResponse"); return true; }
			if (type == typeof(ParentLinkInviteRequest)) { value = ReadParentLinkInviteRequest(node, "ParentLinkInviteRequest"); return true; }
			if (type == typeof(ParentLinkInviteResponse)) { value = ReadParentLinkInviteResponse(node, "ParentLinkInviteResponse"); return true; }
			if (type == typeof(ParentLinkStatus)) { value = ReadParentLinkStatus(node, "ParentLinkStatus"); return true; }
			if (type == typeof(PlayerStatus)) { value = ReadPlayerStatus(node, "PlayerStatus"); return true; }
			if (type == typeof(PreferenceSettings)) { value = ReadPreferenceSettings(node, "PreferenceSettings"); return true; }
			if (type == typeof(PresenceMessage)) { value = ReadPresenceMessage(node, "PresenceMessage"); return true; }
			if (type == typeof(PrivacySettings)) { value = ReadPrivacySettings(node, "PrivacySettings"); return true; }
			if (type == typeof(Profile)) { value = ReadProfile(node, "Profile"); return true; }
			if (type == typeof(ProfileStudio)) { value = ReadProfileStudio(node, "ProfileStudio"); return true; }
			if (type == typeof(PublicCommunitiesListResponse)) { value = ReadPublicCommunitiesListResponse(node, "PublicCommunitiesListResponse"); return true; }
			if (type == typeof(PublicStudioApp)) { value = ReadPublicStudioApp(node, "PublicStudioApp"); return true; }
			if (type == typeof(PublicStudioAppTag)) { value = ReadPublicStudioAppTag(node, "PublicStudioAppTag"); return true; }
			if (type == typeof(PublicUserProfileResponse)) { value = ReadPublicUserProfileResponse(node, "PublicUserProfileResponse"); return true; }
			if (type == typeof(Purchase)) { value = ReadPurchase(node, "Purchase"); return true; }
			if (type == typeof(PushNotifications)) { value = ReadPushNotifications(node, "PushNotifications"); return true; }
			if (type == typeof(Reaction)) { value = ReadReaction(node, "Reaction"); return true; }
			if (type == typeof(Reactor)) { value = ReadReactor(node, "Reactor"); return true; }
			if (type == typeof(ReenableRequest)) { value = ReadReenableRequest(node, "ReenableRequest"); return true; }
			if (type == typeof(ReferralResponse)) { value = ReadReferralResponse(node, "ReferralResponse"); return true; }
			if (type == typeof(RefreshRequest)) { value = ReadRefreshRequest(node, "RefreshRequest"); return true; }
			if (type == typeof(RemovedFriend)) { value = ReadRemovedFriend(node, "RemovedFriend"); return true; }
			if (type == typeof(ReportRequest)) { value = ReadReportRequest(node, "ReportRequest"); return true; }
			if (type == typeof(ReportTelemetryErrorRequest)) { value = ReadReportTelemetryErrorRequest(node, "ReportTelemetryErrorRequest"); return true; }
			if (type == typeof(ReportTelemetryErrorResponse)) { value = ReadReportTelemetryErrorResponse(node, "ReportTelemetryErrorResponse"); return true; }
			if (type == typeof(RequestAccessRequest)) { value = ReadRequestAccessRequest(node, "RequestAccessRequest"); return true; }
			if (type == typeof(Requirements)) { value = ReadRequirements(node, "Requirements"); return true; }
			if (type == typeof(ResendConfirmationCodeRequest)) { value = ReadResendConfirmationCodeRequest(node, "ResendConfirmationCodeRequest"); return true; }
			if (type == typeof(ResendConfirmationCodeResponse)) { value = ReadResendConfirmationCodeResponse(node, "ResendConfirmationCodeResponse"); return true; }
			if (type == typeof(ReservePurchaseRequest)) { value = ReadReservePurchaseRequest(node, "ReservePurchaseRequest"); return true; }
			if (type == typeof(RespondToChallengeRequest)) { value = ReadRespondToChallengeRequest(node, "RespondToChallengeRequest"); return true; }
			if (type == typeof(RewardClaimResponse)) { value = ReadRewardClaimResponse(node, "RewardClaimResponse"); return true; }
			if (type == typeof(RewardEligibilityResponse)) { value = ReadRewardEligibilityResponse(node, "RewardEligibilityResponse"); return true; }
			if (type == typeof(Role)) { value = ReadRole(node, "Role"); return true; }
			if (type == typeof(Roster)) { value = ReadRoster(node, "Roster"); return true; }
			if (type == typeof(RosterMember)) { value = ReadRosterMember(node, "RosterMember"); return true; }
			if (type == typeof(RunResult)) { value = ReadRunResult(node, "RunResult"); return true; }
			if (type == typeof(Scanning)) { value = ReadScanning(node, "Scanning"); return true; }
			if (type == typeof(ScreenshotItem)) { value = ReadScreenshotItem(node, "ScreenshotItem"); return true; }
			if (type == typeof(SearchMatchResponse)) { value = ReadSearchMatchResponse(node, "SearchMatchResponse"); return true; }
			if (type == typeof(SendChallengeEmailRequest)) { value = ReadSendChallengeEmailRequest(node, "SendChallengeEmailRequest"); return true; }
			if (type == typeof(SendMessageRequest)) { value = ReadSendMessageRequest(node, "SendMessageRequest"); return true; }
			if (type == typeof(ServerClaimRewardRequest)) { value = ReadServerClaimRewardRequest(node, "ServerClaimRewardRequest"); return true; }
			if (type == typeof(SessionInfo)) { value = ReadSessionInfo(node, "SessionInfo"); return true; }
			if (type == typeof(SessionList)) { value = ReadSessionList(node, "SessionList"); return true; }
			if (type == typeof(SessionResponse)) { value = ReadSessionResponse(node, "SessionResponse"); return true; }
			if (type == typeof(SetStatusRequest)) { value = ReadSetStatusRequest(node, "SetStatusRequest"); return true; }
			if (type == typeof(SetUpPasswordRequest)) { value = ReadSetUpPasswordRequest(node, "SetUpPasswordRequest"); return true; }
			if (type == typeof(Shelf)) { value = ReadShelf(node, "Shelf"); return true; }
			if (type == typeof(SignInIdentity)) { value = ReadSignInIdentity(node, "SignInIdentity"); return true; }
			if (type == typeof(SignInMethodsResponse)) { value = ReadSignInMethodsResponse(node, "SignInMethodsResponse"); return true; }
			if (type == typeof(SignInRefusedErrorResponse)) { value = ReadSignInRefusedErrorResponse(node, "SignInRefusedErrorResponse"); return true; }
			if (type == typeof(SignupChallengeInfo)) { value = ReadSignupChallengeInfo(node, "SignupChallengeInfo"); return true; }
			if (type == typeof(SignupRequest)) { value = ReadSignupRequest(node, "SignupRequest"); return true; }
			if (type == typeof(SignupResponse)) { value = ReadSignupResponse(node, "SignupResponse"); return true; }
			if (type == typeof(Standing)) { value = ReadStanding(node, "Standing"); return true; }
			if (type == typeof(StartFederatedLinkResponse)) { value = ReadStartFederatedLinkResponse(node, "StartFederatedLinkResponse"); return true; }
			if (type == typeof(Status)) { value = ReadStatus(node, "Status"); return true; }
			if (type == typeof(StoreApp)) { value = ReadStoreApp(node, "StoreApp"); return true; }
			if (type == typeof(StoreArtItem)) { value = ReadStoreArtItem(node, "StoreArtItem"); return true; }
			if (type == typeof(StoreCard)) { value = ReadStoreCard(node, "StoreCard"); return true; }
			if (type == typeof(StoreFront)) { value = ReadStoreFront(node, "StoreFront"); return true; }
			if (type == typeof(StoreStudio)) { value = ReadStoreStudio(node, "StoreStudio"); return true; }
			if (type == typeof(StudioMemberResponse)) { value = ReadStudioMemberResponse(node, "StudioMemberResponse"); return true; }
			if (type == typeof(StudioOutcome)) { value = ReadStudioOutcome(node, "StudioOutcome"); return true; }
			if (type == typeof(StudioProfileResponse)) { value = ReadStudioProfileResponse(node, "StudioProfileResponse"); return true; }
			if (type == typeof(StudioSuccessor)) { value = ReadStudioSuccessor(node, "StudioSuccessor"); return true; }
			if (type == typeof(SubmitRequest)) { value = ReadSubmitRequest(node, "SubmitRequest"); return true; }
			if (type == typeof(SubscriptionState)) { value = ReadSubscriptionState(node, "SubscriptionState"); return true; }
			if (type == typeof(Summary)) { value = ReadSummary(node, "Summary"); return true; }
			if (type == typeof(SystemRequirements)) { value = ReadSystemRequirements(node, "SystemRequirements"); return true; }
			if (type == typeof(Tag)) { value = ReadTag(node, "Tag"); return true; }
			if (type == typeof(TelemetryAnnotation)) { value = ReadTelemetryAnnotation(node, "TelemetryAnnotation"); return true; }
			if (type == typeof(TelemetryError)) { value = ReadTelemetryError(node, "TelemetryError"); return true; }
			if (type == typeof(TransferCommunityRequest)) { value = ReadTransferCommunityRequest(node, "TransferCommunityRequest"); return true; }
			if (type == typeof(TrustedAdultVerificationRequest)) { value = ReadTrustedAdultVerificationRequest(node, "TrustedAdultVerificationRequest"); return true; }
			if (type == typeof(UnreadCount)) { value = ReadUnreadCount(node, "UnreadCount"); return true; }
			if (type == typeof(UpdateChannelRequest)) { value = ReadUpdateChannelRequest(node, "UpdateChannelRequest"); return true; }
			if (type == typeof(UpdateChannelRow)) { value = ReadUpdateChannelRow(node, "UpdateChannelRow"); return true; }
			if (type == typeof(UpdateCommunityRequest)) { value = ReadUpdateCommunityRequest(node, "UpdateCommunityRequest"); return true; }
			if (type == typeof(UpdateRequest)) { value = ReadUpdateRequest(node, "UpdateRequest"); return true; }
			if (type == typeof(UpdateRoleRequest)) { value = ReadUpdateRoleRequest(node, "UpdateRoleRequest"); return true; }
			if (type == typeof(UpdateUserProfileRequest)) { value = ReadUpdateUserProfileRequest(node, "UpdateUserProfileRequest"); return true; }
			if (type == typeof(UpdateUserProfileResponse)) { value = ReadUpdateUserProfileResponse(node, "UpdateUserProfileResponse"); return true; }
			if (type == typeof(UpdateUserRequest)) { value = ReadUpdateUserRequest(node, "UpdateUserRequest"); return true; }
			if (type == typeof(UserBlock)) { value = ReadUserBlock(node, "UserBlock"); return true; }
			if (type == typeof(UserFeedbackRequest)) { value = ReadUserFeedbackRequest(node, "UserFeedbackRequest"); return true; }
			if (type == typeof(UserFriendSetting)) { value = ReadUserFriendSetting(node, "UserFriendSetting"); return true; }
			if (type == typeof(UserInfo)) { value = ReadUserInfo(node, "UserInfo"); return true; }
			if (type == typeof(UserProfileResponse)) { value = ReadUserProfileResponse(node, "UserProfileResponse"); return true; }
			if (type == typeof(UserRelationship)) { value = ReadUserRelationship(node, "UserRelationship"); return true; }
			if (type == typeof(UserSettingsData)) { value = ReadUserSettingsData(node, "UserSettingsData"); return true; }
			if (type == typeof(ValidateEmailRequest)) { value = ReadValidateEmailRequest(node, "ValidateEmailRequest"); return true; }
			if (type == typeof(ValidateEmailResponse)) { value = ReadValidateEmailResponse(node, "ValidateEmailResponse"); return true; }
			if (type == typeof(VerificationCriteria)) { value = ReadVerificationCriteria(node, "VerificationCriteria"); return true; }
			if (type == typeof(VerificationHandleResponse)) { value = ReadVerificationHandleResponse(node, "VerificationHandleResponse"); return true; }
			if (type == typeof(VerificationOptions)) { value = ReadVerificationOptions(node, "VerificationOptions"); return true; }
			if (type == typeof(VerificationSubject)) { value = ReadVerificationSubject(node, "VerificationSubject"); return true; }
			if (type == typeof(VideoItem)) { value = ReadVideoItem(node, "VideoItem"); return true; }
			if (type == typeof(WebhookResponse)) { value = ReadWebhookResponse(node, "WebhookResponse"); return true; }
			if (type == typeof(WidgetURLResponse)) { value = ReadWidgetURLResponse(node, "WidgetURLResponse"); return true; }
			if (type == typeof(PostAuthHandoffExchangeBody)) { value = ReadPostAuthHandoffExchangeBody(node, "PostAuthHandoffExchangeBody"); return true; }
			value = null;
			return false;
		}
	}

	/// <summary>One REST request, ready for a transport to send.</summary>
	public sealed class RestRequest
	{
		public RestRequest(string method, string path, string? body, string? contentType)
		{
			Method = method;
			Path = path;
			Body = body;
			ContentType = contentType;
		}

		/// <summary>The HTTP method, upper case.</summary>
		public string Method { get; }

		/// <summary>The path and query, relative to the API base URL.</summary>
		public string Path { get; }

		/// <summary>The encoded request body, or null when the operation sends none.</summary>
		public string? Body { get; }

		/// <summary>The body's media type, or null when there is no body.</summary>
		public string? ContentType { get; }
	}

	/// <summary>
	/// The hand-written half of the REST client: base URL, authentication, and
	/// the HTTP stack. Unity, Godot .NET, and a plain .NET host each have a
	/// different one, which is why it is injected rather than named.
	/// </summary>
	public interface IRestApiTransport
	{
		/// <summary>
		/// Sends the request and returns the response body text, or null for an
		/// empty response. A non-2xx response must surface as an exception: the
		/// generated operations only decode success bodies.
		/// </summary>
		Task<string?> SendAsync(RestRequest request, CancellationToken cancellationToken);

		/// <summary>The absolute URL for a path a browser navigates to rather than fetches.</summary>
		Uri Url(string path);
	}

	internal static class RestPath
	{
		/// <summary>The template with each path value encoded in place, then the non-null query values.</summary>
		public static string Build(
			string template,
			(string Name, object? Value)[] pathValues,
			(string Name, object? Value)[] queryValues)
		{
			var path = template;
			foreach (var (name, value) in pathValues)
				path = path.Replace("{" + name + "}", Uri.EscapeDataString(Format(value)));

			var query = new List<string>();
			foreach (var (name, raw) in queryValues)
			{
				if (raw is null) continue;
				if (raw is IEnumerable enumerable && !(raw is string))
				{
					foreach (var value in enumerable)
					{
						if (value is null) continue;
						query.Add(Uri.EscapeDataString(name) + "=" + Uri.EscapeDataString(Format(value)));
					}
					continue;
				}
				query.Add(Uri.EscapeDataString(name) + "=" + Uri.EscapeDataString(Format(raw)));
			}

			return query.Count == 0 ? path : path + "?" + string.Join("&", query);
		}

		internal static string Format(object? value)
		{
			switch (value)
			{
				case null: return "";
				case bool flag: return flag ? "true" : "false";
				case IFormattable formattable: return formattable.ToString(null, CultureInfo.InvariantCulture);
				default: return value.ToString() ?? "";
			}
		}
	}

	internal static class RestForm
	{
		/// <summary>Form-encodes the top-level members of a request DTO, from its JSON.</summary>
		public static string Encode(string json, IHaivenJsonCodec codec)
		{
			var fields = new List<string>();
			foreach (var member in codec.Parse(json).EnumerateObject())
			{
				if (member.Value.Kind == HaivenJsonKind.Null) continue;
				var text = member.Value.Kind == HaivenJsonKind.String
					? member.Value.GetString()
					: member.Value.ToJson();
				fields.Add(Uri.EscapeDataString(member.Key) + "=" + Uri.EscapeDataString(text));
			}
			return string.Join("&", fields);
		}
	}

	/// <summary>Typed operations layered over an injected <see cref="IRestApiTransport"/>.</summary>
	public sealed class RestApi
	{
		private readonly IRestApiTransport transport;
		private readonly IHaivenJsonCodec codec;

		/// <summary>A client over <see cref="HaivenJson.Default"/>, with no environment id.</summary>
		public RestApi(IRestApiTransport transport)
			: this(transport, null, null)
		{
		}

		/// <summary>A client over a specific JSON codec; <c>null</c> means <see cref="HaivenJson.Default"/>.</summary>
		public RestApi(IRestApiTransport transport, IHaivenJsonCodec? codec)
			: this(transport, codec, null)
		{
		}

		/// <summary>A client over a specific JSON codec; <c>null</c> means <see cref="HaivenJson.Default"/>.</summary>
		/// <param name="transport">Sends each request.</param>
		/// <param name="codec">Reads and writes bodies.</param>
		/// <param name="environmentId">The environment id from Studio. The operations on a game's own routes, such as <c>PostGamesSessionsAsync</c>, read the game from it.</param>
		public RestApi(IRestApiTransport transport, IHaivenJsonCodec? codec, string? environmentId)
		{
			this.transport = transport ?? throw new ArgumentNullException(nameof(transport));
			this.codec = codec ?? HaivenJson.Default;
			EnvironmentId = environmentId;
		}

		/// <summary>The JSON codec this client reads and writes bodies with.</summary>
		public IHaivenJsonCodec Codec => codec;

		/// <summary>The environment id the operations on a game's own routes read the game from, or null.</summary>
		public string? EnvironmentId { get; }

		private string AppId() =>
			EnvironmentIds.AppIdPrefix(EnvironmentId) ?? throw new HaivenSdkException(SdkErrorCode.ConfigInvalidEnvironmentId, "This operation needs the environment id from Studio, such as 100427-k3f9x2m7q4wd. Configure the client with it.");

		private string Serialize(Action<IHaivenJsonWriter> write) => codec.Write(write);

		private T Read<T>(string? text, Func<IHaivenJsonNode, string, T> read)
		{
			if (string.IsNullOrEmpty(text)) return default!;
			var node = codec.Parse(text!);
			return node.Kind == HaivenJsonKind.Null ? default! : read(node, "response");
		}

		/// <summary>Get a jurisdiction's age-gate requirements</summary>
		/// <remarks>
		/// <para>Unauthenticated and pre-signup: what a jurisdiction requires before any Haiven account exists to check it against (whether the age gate should even display, the digital consent/civil/minimum ages, approved age-collection methods).</para>
		/// <para>Tags: age-gate.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 503 k-ID unavailable or not configured: internal_error.</para>
		/// </remarks>
		public async Task<AgeGateRequirementsResponse?> GetAgeGateRequirementsAsync(string jurisdiction, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/age-gate/requirements", Array.Empty<(string, object?)>(), new (string, object?)[] { ("jurisdiction", (object?)jurisdiction) });
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadAgeGateRequirementsResponse(node, path));
		}

		/// <summary>Announcements</summary>
		/// <remarks>
		/// <para>Published platform announcements, newest first. Drafts and posts scheduled for later are never listed. `category` narrows the list to news or patch notes.</para>
		/// <para>Tags: announcements.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<AnnouncementPage?> GetAnnouncementsAsync(string? category = null, long? limit = null, long? offset = null, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/announcements", Array.Empty<(string, object?)>(), new (string, object?)[] { ("category", (object?)category), ("limit", (object?)limit), ("offset", (object?)offset) });
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadAnnouncementPage(node, path));
		}

		/// <summary>Unread announcement count</summary>
		/// <remarks>
		/// <para>How many announcements published since the caller signed up they have not opened, for a badge.</para>
		/// <para>Tags: announcements.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<UnreadCount?> GetAnnouncementsUnreadAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/announcements/unread", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadUnreadCount(node, path));
		}

		/// <summary>Announcement</summary>
		/// <remarks>
		/// <para>One published announcement, for a page or a shared link. Answers 404 for a draft, a post scheduled for later or an unknown id. Viewing it does not mark it read.</para>
		/// <para>Tags: announcements.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 404 Not Found: resource_not_found. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<Announcement?> GetAnnouncementsAnnouncementIdAsync(string announcementId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/announcements/{announcement_id}", new (string, object?)[] { ("announcement_id", (object?)announcementId) }, Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadAnnouncement(node, path));
		}

		/// <summary>Mark an announcement read</summary>
		/// <remarks>
		/// <para>Records that the caller opened a published announcement, so it stops counting as unread. Other posts are not affected. Marking a post read again changes nothing. Answers 404 for a draft, a post scheduled for later or an unknown id.</para>
		/// <para>Tags: announcements.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 404 Not Found: resource_not_found. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task PostAnnouncementsAnnouncementIdReadAsync(string announcementId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/announcements/{announcement_id}/read", new (string, object?)[] { ("announcement_id", (object?)announcementId) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Browse and search the store</summary>
		/// <remarks>
		/// <para>The store catalog: published apps, filtered and sorted. Every filter is optional; `tag` may repeat and matches apps carrying every tag given. `released` is whether the game is out: a `day` release that has passed. `sort` defaults to `relevance` with `q` and `new` without; `new` is newest to go live first. Public.</para>
		/// <para>Tags: store.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public Task<AppPage?> GetAppsAsync(string? q, IEnumerable<string>? tag, string? platform, bool? earlyAccess, string? sort, long? limit, long? offset, CancellationToken cancellationToken) =>
			GetAppsAsync(q, tag, platform, earlyAccess, sort, limit, offset, null, cancellationToken);

		/// <summary>Browse and search the store</summary>
		/// <remarks>
		/// <para>The store catalog: published apps, filtered and sorted. Every filter is optional; `tag` may repeat and matches apps carrying every tag given. `released` is whether the game is out: a `day` release that has passed. `sort` defaults to `relevance` with `q` and `new` without; `new` is newest to go live first. Public.</para>
		/// <para>Tags: store.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<AppPage?> GetAppsAsync(string? q = null, IEnumerable<string>? tag = null, string? platform = null, bool? earlyAccess = null, string? sort = null, long? limit = null, long? offset = null, bool? released = null, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/apps", Array.Empty<(string, object?)>(), new (string, object?)[] { ("q", (object?)q), ("tag", (object?)tag), ("platform", (object?)platform), ("earlyAccess", (object?)earlyAccess), ("released", (object?)released), ("sort", (object?)sort), ("limit", (object?)limit), ("offset", (object?)offset) });
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadAppPage(node, path));
		}

		/// <summary>Get all tags in the database</summary>
		/// <remarks>
		/// <para>returns all tags in the database</para>
		/// <para>Tags: apps.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<List<Tag>?> GetAppsTagsAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/apps/tags", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => HaivenJsonRead.List<Tag>(node, path, (node, path) => RestJson.ReadTag(node, path)));
		}

		/// <summary>An app's store page</summary>
		/// <remarks>
		/// <para>An app's store page, by its UUID or its App ID. Public. Published and archived apps have pages. A draft app has a page only by its UUID and only while that UUID is operator-allowlisted; it remains absent from lists, shelves and search. A rejected app has no page. A signed-in caller also learns whether it is on their wishlist and whether they follow it. The read counts as a page view.</para>
		/// <para>Tags: store.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 a bearer was sent and refused: unauthorized. 403 the bearer is a game credential or the account is consent-locked: forbidden. 404 no app with a page has this id: resource_not_found. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<StoreApp?> GetAppsAppIdAsync(string appId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/apps/{app_id}", new (string, object?)[] { ("app_id", (object?)appId) }, Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadStoreApp(node, path));
		}

		/// <summary>Store page community snapshot</summary>
		/// <remarks>
		/// <para>Returns the live communities about a published game for its store page: the official community first, then players' communities by member count. Any app that is not published is a 404.</para>
		/// <para>Tags: app.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_app_id, invalid_limit. 404 Not Found: resource_not_found. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<AppCommunitiesResponse?> GetAppsAppIdCommunitiesAsync(string appId, long? limit = null, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/apps/{app_id}/communities", new (string, object?)[] { ("app_id", (object?)appId) }, new (string, object?)[] { ("limit", (object?)limit) });
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadAppCommunitiesResponse(node, path));
		}

		/// <summary>Follow a game</summary>
		/// <remarks>
		/// <para>Follows the app for its news. Answers 204 whether or not the caller already followed it.</para>
		/// <para>Tags: store.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 404 no published or archived app has this id: resource_not_found. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task PutAppsAppIdFollowAsync(string appId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/apps/{app_id}/follow", new (string, object?)[] { ("app_id", (object?)appId) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("PUT", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Unfollow a game</summary>
		/// <remarks>
		/// <para>Stops following the app. Answers 204 whether or not the caller followed it.</para>
		/// <para>Tags: store.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task DeleteAppsAppIdFollowAsync(string appId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/apps/{app_id}/follow", new (string, object?)[] { ("app_id", (object?)appId) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("DELETE", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Report App</summary>
		/// <remarks>
		/// <para>Reports a published game to Haiven, by its UUID or its App ID. The caller can report the same game once per hour. An allowlisted draft can be reported by its UUID, not by its App ID. **NOTE:** The game's studio is not notified.</para>
		/// <para>Tags: apps.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_app_id, failed_to_decode_json, report_reason_invalid, report_limit_reached. 401 Unauthorized: unauthorized. 404 Not Found: resource_not_found. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task PostAppsAppIdReportAsync(string appId, AppReportRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/apps/{app_id}/report", new (string, object?)[] { ("app_id", (object?)appId) }, Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Put a game on my wishlist</summary>
		/// <remarks>
		/// <para>Adds the app to the caller's wishlist. Answers 204 whether or not it was already there.</para>
		/// <para>Tags: store.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 404 no published or archived app has this id: resource_not_found. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task PutAppsAppIdWishlistAsync(string appId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/apps/{app_id}/wishlist", new (string, object?)[] { ("app_id", (object?)appId) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("PUT", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Take a game off my wishlist</summary>
		/// <remarks>
		/// <para>Removes the app from the caller's wishlist. Answers 204 whether or not it was there.</para>
		/// <para>Tags: store.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task DeleteAppsAppIdWishlistAsync(string appId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/apps/{app_id}/wishlist", new (string, object?)[] { ("app_id", (object?)appId) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("DELETE", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Appeal a ban</summary>
		/// <remarks>
		/// <para>Takes the appealTicket from a sign-in's 403 account_banned and the person's message, and files the ban's one appeal. An admin answers it, and the answer is emailed. A permanent ban can be appealed until the account's deletion date. A temporary one can be appealed for 184 days after it was placed, or until it ends if that is later, but not past the account's deletion date. Once it has ended, the person appeals signed in, with POST /users/me/ban/appeal. The same appeal sent again with the ticket within 15 minutes, by a client that lost the first answer, answers 204 without filing it twice. A missing, unknown or expired ticket answers token_expired_or_not_found, and a blank message or one over 2,000 characters bad_request. A ban already appealed answers ban_already_appealed, and one that has been lifted, or can no longer be appealed, answers ban_appeal_closed.</para>
		/// <para>Tags: auth.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, token_expired_or_not_found, bad_request. 409 Conflict: ban_already_appealed, ban_appeal_closed. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task PostAuthBanAppealAsync(BanAppealRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/auth/ban-appeal", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Complete Cognito SSO federation</summary>
		/// <remarks>
		/// <para>Redeems the authorization code Cognito returned, verifies the ID token and resolves the identity. Requires the state to match the federation_state cookie set at the initiate step (Swagger 2.0 has no cookie parameter location to declare it here). Redirects the browser to the completion URL with a one-use code, whether the sign-in succeeded or failed. The client that started the sign-in redeems the code at POST /auth/sso/result; nothing else about the outcome is put in the URL. Only without a completion URL configured is a failure answered here with the JSON error. A link a signed-in account started from settings always redirects to the completion URL with link=&lt;provider&gt;, successful or not, so the window it ran in can close: its outcome is sent to the account's sockets as account.identity.linked or account.identity.link.failed. A sign-in whose email is an existing account's is never linked automatically.</para>
		/// <para>Tags: auth.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 409 Conflict: email_registered_with_password, email_registered_with_sso, identity_already_linked, provider_already_linked. 503 Service Unavailable: federation_unavailable.</para>
		/// </remarks>
		public Uri GetAuthCallbackUrl(string code, string state)
		{
			return transport.Url(RestPath.Build("/auth/callback", Array.Empty<(string, object?)>(), new (string, object?)[] { ("code", (object?)code), ("state", (object?)state) }));
		}

		/// <summary>Respond to an auth challenge</summary>
		/// <remarks>
		/// <para>Answers a Cognito auth challenge returned by login, using the session from that response. Returns tokens, or the next challenge if the flow is not finished. A login that was linking an SSO sign-in sends its continuation token here too: the link is made once the challenge is cleared, as login does.</para>
		/// <para>Tags: auth.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, username_required, challenge_session_required, challenge_unsupported, challenge_field_required, continuation_invalid. 401 Unauthorized: unauthorized. 403 Forbidden: account_disabled, account_banned. 409 Conflict: identity_already_linked, provider_already_linked. 500 Internal Server Error: internal_error. 503 Service Unavailable: auth_unavailable.</para>
		/// </remarks>
		public async Task<LoginResponse?> PostAuthChallengeAsync(RespondToChallengeRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/auth/challenge", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadLoginResponse(node, path));
		}

		/// <summary>Confirm forgot password request</summary>
		/// <remarks>
		/// <para>Completes a user forgot password flow, then ends every session the account has</para>
		/// <para>Tags: auth.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_json, username_or_email_required, confirmation_code_required, new_password_required, token_expired_or_not_found, password_invalid. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task PostAuthConfirmForgotPasswordAsync(ConfirmForgotPasswordRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/auth/confirm-forgot-password", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Forgot password request</summary>
		/// <remarks>
		/// <para>Starts a user forgot password flow</para>
		/// <para>Tags: auth.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, username_or_email_required. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task PostAuthForgotPasswordAsync(ForgotPasswordRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/auth/forgot-password", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Create a game login handoff code</summary>
		/// <remarks>
		/// <para>Binds the current access token to an integration, exact callback, account, and S256 challenge in a one-use code that expires within 60 seconds and never outlives the token.</para>
		/// <para>Tags: auth.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error. 503 Service Unavailable: internal_error.</para>
		/// </remarks>
		public async Task<CreateHandoffResponse?> PostAuthHandoffAsync(CreateHandoffRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/auth/handoff", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadCreateHandoffResponse(node, path));
		}

		/// <summary>Validate a game login handoff entry</summary>
		/// <remarks>
		/// <para>Validates an integration, completion mode, exact redirect allowlist entry, state, and PKCE challenge before login and returns trusted integration metadata.</para>
		/// <para>Tags: auth.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 503 Service Unavailable: internal_error.</para>
		/// </remarks>
		public async Task<HandoffEntry?> GetAuthHandoffConfigAsync(string? environmentId = null, string? integrationId = null, string? completion = null, string? redirectUri = null, string? state = null, string? codeChallenge = null, string? codeChallengeMethod = null, string? instructionsId = null, string? screenHint = null, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/auth/handoff/config", Array.Empty<(string, object?)>(), new (string, object?)[] { ("environment_id", (object?)environmentId), ("integration_id", (object?)integrationId), ("completion", (object?)completion), ("redirect_uri", (object?)redirectUri), ("state", (object?)state), ("code_challenge", (object?)codeChallenge), ("code_challenge_method", (object?)codeChallengeMethod), ("instructions_id", (object?)instructionsId), ("screen_hint", (object?)screenHint) });
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadHandoffEntry(node, path));
		}

		/// <summary>Read the current handoff credential</summary>
		/// <remarks>
		/// <para>Returns the bearer a game receives for the configured integration: the caller's own access token and its expiry, or, where the deployment opts in, a new revocable game credential. A game credential is durable, with no fixed expiry, so its expiresAt is null; a web bearer has one. Clients must accept both. It never returns a refresh credential.</para>
		/// <para>Tags: auth.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 503 Service Unavailable: internal_error.</para>
		/// </remarks>
		public async Task<HandoffCredential?> GetAuthHandoffCredentialAsync(string? environmentId = null, string? integrationId = null, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/auth/handoff/credential", Array.Empty<(string, object?)>(), new (string, object?)[] { ("environment_id", (object?)environmentId), ("integration_id", (object?)integrationId) });
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadHandoffCredential(node, path));
		}

		/// <summary>Exchange a game login handoff code</summary>
		/// <remarks>
		/// <para>Atomically consumes a one-use code after validating its integration, exact callback, expiry, and S256 verifier. Returns the bearer bound at creation and no refresh credential.</para>
		/// <para>Tags: auth.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error. 503 Service Unavailable: internal_error.</para>
		/// </remarks>
		public async Task<ExchangeHandoffResponse?> PostAuthHandoffExchangeAsync(PostAuthHandoffExchangeBody body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/auth/handoff/exchange", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : RestForm.Encode(Serialize(writer => { RestJson.Write(writer, body); }), codec);
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/x-www-form-urlencoded"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadExchangeHandoffResponse(node, path));
		}

		/// <summary>Login user</summary>
		/// <remarks>
		/// <para>Signs a user in with their username or email and password. With the continuation token of an SSO sign-in that ended in link_required, the provider is linked to the account before the session is issued. A wrong password leaves the token usable. An unknown or expired token, or one for another account, answers continuation_invalid, and a refused link signs nobody in.</para>
		/// <para>Tags: auth.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, username_or_email_required, continuation_invalid. 401 Unauthorized: unauthorized. 403 Forbidden: user_unverified, account_disabled, account_banned. 409 Conflict: identity_already_linked, provider_already_linked. 500 Internal Server Error: internal_error. 503 Service Unavailable: auth_unavailable.</para>
		/// </remarks>
		public async Task<LoginResponse?> PostAuthLoginAsync(LoginRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/auth/login", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadLoginResponse(node, path));
		}

		/// <summary>Logout user</summary>
		/// <remarks>
		/// <para>Ends the single session the presented refresh token belongs to, and signs the account out of every game it has connected so far, whichever browser approved it. Other browser sessions the user has open are left signed in; use the session endpoints to see or end those.</para>
		/// <para>Tags: auth.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 500 Internal Server Error: internal_error, logout_failed.</para>
		/// </remarks>
		public async Task PostAuthLogoutAsync(RefreshRequest? body = null, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/auth/logout", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Email a code that re-enables a disabled account</summary>
		/// <remarks>
		/// <para>Takes the reenableTicket from a sign-in's 403 account_disabled and emails a six-digit code to the account. The code lasts 15 minutes and replaces any earlier one. The ticket lasts 30 minutes from the sign-in that issued it, and a password reset ends it. A missing, unknown or expired ticket, or an account that can no longer be re-enabled, answers token_expired_or_not_found. One code can be sent a minute, and five a day.</para>
		/// <para>Tags: auth.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, token_expired_or_not_found. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task PostAuthReenableAsync(ReenableRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/auth/reenable", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Re-enable a disabled account</summary>
		/// <remarks>
		/// <para>Takes the reenableTicket from a sign-in's 403 account_disabled and the code POST /auth/reenable emailed, and re-enables the account. Sign in again afterwards. A wrong or expired code, a missing or expired ticket, more than five attempts with one ticket or ten a day, or an account that can no longer be re-enabled all answer token_expired_or_not_found. The same ticket sent again within 15 minutes of the confirm that re-enabled the account answers 204, for a client that lost the first answer.</para>
		/// <para>Tags: auth.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, token_expired_or_not_found. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task PostAuthReenableConfirmAsync(ConfirmReenableRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/auth/reenable/confirm", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Refresh user session</summary>
		/// <remarks>
		/// <para>Refresh user, using their refresh cookie</para>
		/// <para>Tags: auth.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized, failed_to_decode_json. 403 Forbidden: account_disabled, account_banned. 503 Service Unavailable: auth_unavailable.</para>
		/// </remarks>
		public async Task<LoginResponse?> PostAuthRefreshAsync(RefreshRequest? body = null, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/auth/refresh", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadLoginResponse(node, path));
		}

		/// <summary>Create a new account</summary>
		/// <remarks>
		/// <para>Creates the account for an email already verified via validate-email/confirm. A password signup is also signed in: the response carries the tokens POST /auth/login returns and sets the refresh cookie.</para>
		/// <para>Tags: auth.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, email_required, email_invalid, password_required, password_invalid, username_invalid, date_of_birth_required, date_of_birth_invalid, jurisdiction_required, jurisdiction_invalid. 403 Forbidden: forbidden. 409 Conflict: email_exists, user_exists, email_registered_with_sso, email_registered_with_password, identity_already_linked, jurisdiction_mismatch. 500 Internal Server Error: internal_error, user_creation_failed. 503 Age assurance (k-ID) unavailable: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<SignupResponse?> PostAuthSignupAsync(SignupRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/auth/signup", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadSignupResponse(node, path));
		}

		/// <summary>Confirm signup email verification code</summary>
		/// <remarks>
		/// <para>Confirms the 6-digit token sent by validate-email, unblocking account creation for that email. Secret must be the value validate-email/resend-code returned for this email.</para>
		/// <para>Tags: auth.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, confirmation_code_required. 403 Forbidden: forbidden. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task PostAuthSignupConfirmAsync(ConfirmValidationCodeRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/auth/signup/confirm", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Resend signup email verification code</summary>
		/// <remarks>
		/// <para>Emails a new token for the in-flight verification, replacing the old one without extending its expiry; starts a new verification if none is in flight (expired, or deleted after too many wrong tokens). Secret must be the value validate-email/resend-code returned for this email.</para>
		/// <para>Tags: auth.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, username_required. 403 Forbidden: forbidden. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<ResendConfirmationCodeResponse?> PostAuthSignupResendCodeAsync(ResendConfirmationCodeRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/auth/signup/resend-code", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadResendConfirmationCodeResponse(node, path));
		}

		/// <summary>Start signup email verification</summary>
		/// <remarks>
		/// <para>Checks the email is not already registered and emails it a 6-digit verification token, valid for 30 minutes. A new call replaces any verification in flight for the email, with a new token and secret. An email registered to an account that signs in only with SSO answers email_registered_with_sso: the player signs in with it and adds a password from settings.</para>
		/// <para>Tags: auth.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, email_required, email_invalid. 409 Conflict: email_exists, email_registered_with_sso. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<ValidateEmailResponse?> PostAuthSignupValidateEmailAsync(ValidateEmailRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/auth/signup/validate-email", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadValidateEmailResponse(node, path));
		}

		/// <summary>Continue SSO federation after Cognito's sign-out</summary>
		/// <remarks>
		/// <para>Cognito's /logout returns the browser here after clearing Cognito's own session, for a sign-in or link that asked for the account chooser. This URL is the app client's registered sign-out URL. Redirects to Cognito's authorize endpoint for the sign-in the federation_state cookie names (Swagger 2.0 has no cookie parameter location to declare it here), without using the state up. A failure redirects to the completion URL with a code, as the callback does, and is only answered here without a completion URL configured.</para>
		/// <para>Tags: auth.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: federation_state_invalid. 503 Service Unavailable: federation_unavailable.</para>
		/// </remarks>
		public Uri GetAuthSsoContinueUrl()
		{
			return transport.Url(RestPath.Build("/auth/sso/continue", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>()));
		}

		/// <summary>Redeem an SSO sign-in's outcome</summary>
		/// <remarks>
		/// <para>The client calls this with the code the callback put in its URL and the verifier whose S256 hash started the sign-in. A code is redeemed once, within 5 minutes; an unknown, used or expired code, or the wrong verifier, answers federation_state_invalid. A failed sign-in answers with the error the callback hit: the same status, code and request id. Otherwise it answers how the sign-in ended, for a signup or link_required outcome the continuation token for the next step, and for a signed_in outcome the tokens, in the body and the refresh cookie as POST /auth/login answers them.</para>
		/// <para>Tags: auth.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, federation_state_invalid, federation_provider_invalid. 401 Unauthorized: federation_exchange_failed, unauthorized. 403 Forbidden: account_disabled, account_banned. 409 Conflict: email_registered_with_password, email_registered_with_sso, identity_already_linked, provider_already_linked. 500 Internal Server Error: internal_error. 503 Service Unavailable: federation_unavailable, auth_unavailable.</para>
		/// </remarks>
		public async Task<FederatedResultResponse?> PostAuthSsoResultAsync(FederatedResultRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/auth/sso/result", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadFederatedResultResponse(node, path));
		}

		/// <summary>Begin Cognito SSO federation</summary>
		/// <remarks>
		/// <para>Redirects to Cognito's hosted authorize endpoint for the named provider (google or apple), sending the browser straight to that provider. code_challenge is the S256 hash of a secret the client keeps: only the client presenting that secret can redeem the sign-in's outcome at POST /auth/sso/result. With prompt=select_account, and where Cognito's sign-out is configured, the browser first goes through Cognito's /logout to clear Cognito's own session, which returns it to GET /auth/sso/continue. Answers federation_unavailable when SSO is not configured for this environment. client=mobile and client=desktop return to the HTTPS mobile completion page (FEDERATION_MOBILE_COMPLETION_URL) instead of the web one; for desktop the page is given client=desktop, and client_state when sent, alongside the code, on success and failure alike. client_state is only accepted with client=desktop.</para>
		/// <para>Tags: auth.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, unsupported_pkce, federation_provider_invalid. 503 Service Unavailable: federation_unavailable.</para>
		/// </remarks>
		public Uri GetAuthSsoProviderUrl(string provider, string codeChallenge, string codeChallengeMethod, string? prompt = null, string? client = null, string? clientState = null)
		{
			return transport.Url(RestPath.Build("/auth/sso/{provider}", new (string, object?)[] { ("provider", (object?)provider) }, new (string, object?)[] { ("code_challenge", (object?)codeChallenge), ("code_challenge_method", (object?)codeChallengeMethod), ("prompt", (object?)prompt), ("client", (object?)client), ("client_state", (object?)clientState) }));
		}

		/// <summary>Avatar frame catalog</summary>
		/// <remarks>
		/// <para>Returns every equippable avatar frame and the URL of its image, so a client can render any frame reference a profile carries.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<AvatarFramesResponse?> GetAvatarFramesAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/avatar-frames", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadAvatarFramesResponse(node, path));
		}

		/// <summary>List or look up catalog offers</summary>
		/// <remarks>
		/// <para>Without offerCode: the published catalogue, paged in offer code order; pass nextCursor back as after. With one or more offerCode (at most 50): every version of those codes that was ever published, unpaged, so an order for a retired version still resolves. Payments names an order by offerCode and catalogOfferVersion; a client joins the order to this list on that pair for its label and thumbnail.</para>
		/// <para>Tags: catalog.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<CatalogPage?> GetCatalogOffersAsync(IEnumerable<string>? offerCode = null, string? after = null, long? limit = null, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/catalog/offers", Array.Empty<(string, object?)>(), new (string, object?)[] { ("offerCode", (object?)offerCode), ("after", (object?)after), ("limit", (object?)limit) });
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadCatalogPage(node, path));
		}

		/// <summary>Updates user last read</summary>
		/// <remarks>
		/// <para>Updates users last read for a channel</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_channel_id, invalid_message_id. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden. 404 Not Found: resource_not_found. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task PostChatChannelsChannelIdLastReadMessageIdAsync(string channelId, string messageId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/channels/{channel_id}/last-read/{message_id}", new (string, object?)[] { ("channel_id", (object?)channelId), ("message_id", (object?)messageId) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Get channel messages</summary>
		/// <remarks>
		/// <para>Returns a paginated list of messages for the requested channel. **NOTE:** If a parentMessageId is not provided this will only return top level messages. A game credential reads only a session channel of its own app, and a child in that session also needs the age permission for the session's visibility, as on the socket.</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_channel_id, invalid_before_message_id, invalid_parent_message_id, invalid_limit. 401 Unauthorized: unauthorized. 403 not_channel_member; an age code when the caller's age does not allow the channel's chat; or forbidden for a child in a game session without the age permission: forbidden, not_channel_member, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 500 Internal Server Error: internal_error. 503 auth_unavailable or age_assurance_unavailable: the caller's age permission could not be checked: auth_unavailable, age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<FetchMessagesResponse?> GetChatChannelsChannelIdMessagesAsync(string channelId, string? beforeMessageId = null, string? parentMessageId = null, long? limit = null, CancellationToken cancellationToken = default, string? afterMessageId = null)
		{
			var requestPath = RestPath.Build("/chat/channels/{channel_id}/messages", new (string, object?)[] { ("channel_id", (object?)channelId) }, new (string, object?)[] { ("beforeMessageId", (object?)beforeMessageId), ("afterMessageId", (object?)afterMessageId), ("parentMessageId", (object?)parentMessageId), ("limit", (object?)limit) });
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadFetchMessagesResponse(node, path));
		}

		/// <summary>Get users communities</summary>
		/// <remarks>
		/// <para>Returns an array of the users communities and their channels</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<List<CommunitiesListResponse>?> GetChatCommunitiesAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => HaivenJsonRead.List<CommunitiesListResponse>(node, path, (node, path) => RestJson.ReadCommunitiesListResponse(node, path)));
		}

		/// <summary>Create new chat community</summary>
		/// <remarks>
		/// <para>Creates and returns a new chat community owned by the caller. Visibility is required; a public community is open unless joinPolicy says invite_only, and private with open is 400. With `appId` it is a player's community about that game, which must be published, and its name cannot contain "official".</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, invalid_community_name, invalid_visibility, invalid_join_policy, app_not_published, official_name_reserved. 401 Unauthorized: unauthorized. 403 The caller's age does not allow communities: age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<CommunityResponse?> PostChatCommunitiesAsync(CreateCommunityRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadCommunityResponse(node, path));
		}

		/// <summary>Community Discovery</summary>
		/// <remarks>
		/// <para>Used to discover public accessible communities. The official community of a game that is not yet published is unlisted, like the game: it is joinable by id but left out here. A private community is never listed; an invite-only one is listed with joinPolicy invite_only and cannot be previewed or joined from here.</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 403 The caller's age does not allow communities: age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public Task<List<PublicCommunitiesListResponse>?> GetChatCommunitiesDiscoveryAsync(string? beforeCommunityId, long? limit, CancellationToken cancellationToken) =>
			GetChatCommunitiesDiscoveryAsync(beforeCommunityId, limit, null, cancellationToken);

		/// <summary>Community Discovery</summary>
		/// <remarks>
		/// <para>Used to discover public accessible communities. The official community of a game that is not yet published is unlisted, like the game: it is joinable by id but left out here. A private community is never listed; an invite-only one is listed with joinPolicy invite_only and cannot be previewed or joined from here.</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 403 The caller's age does not allow communities: age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<List<PublicCommunitiesListResponse>?> GetChatCommunitiesDiscoveryAsync(string? beforeCommunityId = null, long? limit = null, string? query = null, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/discovery", Array.Empty<(string, object?)>(), new (string, object?)[] { ("query", (object?)query), ("beforeCommunityId", (object?)beforeCommunityId), ("limit", (object?)limit) });
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => HaivenJsonRead.List<PublicCommunitiesListResponse>(node, path, (node, path) => RestJson.ReadPublicCommunitiesListResponse(node, path)));
		}

		/// <summary>Community Discovery End Preview</summary>
		/// <remarks>
		/// <para>Used to end a preview of a public accessible community.</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task PostChatCommunitiesDiscoveryCommunityIdEndPreviewAsync(string communityId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/discovery/{community_id}/end-preview", new (string, object?)[] { ("community_id", (object?)communityId) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Community Discovery Preview</summary>
		/// <remarks>
		/// <para>Used to preview a public, open community. An invite-only community is 403 and a private one is 404, the same as one that does not exist.</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_community_id. 401 Unauthorized: unauthorized. 403 The community is invite only, or the caller's age does not allow communities: community_invite_only, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 404 Not Found: resource_not_found. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<CommunitiesListResponse?> PostChatCommunitiesDiscoveryCommunityIdPreviewAsync(string communityId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/discovery/{community_id}/preview", new (string, object?)[] { ("community_id", (object?)communityId) }, Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadCommunitiesListResponse(node, path));
		}

		/// <summary>Get community</summary>
		/// <remarks>
		/// <para>Returns the requested community if the calling user is a member</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<CommunitiesListResponse?> GetChatCommunitiesCommunityIdAsync(string communityId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}", new (string, object?)[] { ("community_id", (object?)communityId) }, Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadCommunitiesListResponse(node, path));
		}

		/// <summary>Update chat community</summary>
		/// <remarks>
		/// <para>Updates and returns an existing chat community. The name and `appId` take community.edit. Visibility and join policy are the owner's alone: anyone else gets 403. Private without a join policy makes the community invite only, and private with open is 400. A game's official community stays public and open (409). `appId` links a player's community to a published game and null unlinks it; it is refused on a studio's community and on a game's official community. A player's community linked to a game cannot have "official" in its name.</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, invalid_community_id, invalid_community_name, invalid_visibility, invalid_join_policy, invalid_app_id, app_not_published, official_name_reserved, bad_request. 401 Unauthorized: unauthorized. 403 The caller lacks the permission, or their age does not allow communities: forbidden, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 409 The community is a game's official community, which stays public and open: official_community_must_stay_public. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<CommunityResponse?> PatchChatCommunitiesCommunityIdAsync(string communityId, UpdateCommunityRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}", new (string, object?)[] { ("community_id", (object?)communityId) }, Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("PATCH", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadCommunityResponse(node, path));
		}

		/// <summary>Delete chat community</summary>
		/// <remarks>
		/// <para>Deletes a chat community. Only its owner may delete it. An owner whose age does not allow communities may delete it only when no member could take it over; otherwise they transfer it. Members and previewers receive chat.community.deleted and stop receiving its events.</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 403 The caller does not own the community, or their age does not allow communities and a member could take it over: forbidden, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task DeleteChatCommunitiesCommunityIdAsync(string communityId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}", new (string, object?)[] { ("community_id", (object?)communityId) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("DELETE", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Get community channels</summary>
		/// <remarks>
		/// <para>Returns the channels of the community the caller can see, each with canSend. A caller with community.manage_channels also gets each channel's audience.</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_community_id. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden, not_community_member. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<List<ChannelResponse>?> GetChatCommunitiesCommunityIdChannelsAsync(string communityId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}/channels", new (string, object?)[] { ("community_id", (object?)communityId) }, Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => HaivenJsonRead.List<ChannelResponse>(node, path, (node, path) => RestJson.ReadChannelResponse(node, path)));
		}

		/// <summary>Create a new channel</summary>
		/// <remarks>
		/// <para>Creates and Returns a new channel for the community</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, invalid_community_id, invalid_channel_name. 401 Unauthorized: unauthorized. 403 The caller lacks the permission, or their age does not allow communities: forbidden, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<CreateChannelRow?> PostChatCommunitiesCommunityIdChannelsAsync(string communityId, CreateChannelRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}/channels", new (string, object?)[] { ("community_id", (object?)communityId) }, Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadCreateChannelRow(node, path));
		}

		/// <summary>Updates a channel</summary>
		/// <remarks>
		/// <para>Updates and Returns a existing channel</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, invalid_community_id, invalid_channel_name. 401 Unauthorized: unauthorized. 403 The caller lacks the permission, or their age does not allow communities: forbidden, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 404 Not Found: resource_not_found. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<UpdateChannelRow?> PatchChatCommunitiesCommunityIdChannelsChannelIdAsync(string communityId, string channelId, UpdateChannelRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}/channels/{channel_id}", new (string, object?)[] { ("community_id", (object?)communityId), ("channel_id", (object?)channelId) }, Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("PATCH", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadUpdateChannelRow(node, path));
		}

		/// <summary>Set who can see and post in a channel</summary>
		/// <remarks>
		/// <para>Replaces the channel's view and send settings. Each is everyone, or listed: only the given roles and groups of the community, and the owner. The everyone role can't be listed. Needs community.manage_channels and sight of the channel; a manager who can't see it gets 404. Online members who gain or lose sight of the channel are sent chat.channel or chat.channel.removed.</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, invalid_community_id, invalid_channel_id, invalid_channel_audience. 401 Unauthorized: unauthorized. 403 The caller lacks the permission, or their age does not allow communities: forbidden, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 404 Not Found: resource_not_found. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<ChannelAudience?> PutChatCommunitiesCommunityIdChannelsChannelIdAudienceAsync(string communityId, string channelId, ChannelAudience body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}/channels/{channel_id}/audience", new (string, object?)[] { ("community_id", (object?)communityId), ("channel_id", (object?)channelId) }, Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("PUT", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadChannelAudience(node, path));
		}

		/// <summary>Get community groups</summary>
		/// <remarks>
		/// <para>Returns an array of groups for the community</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_community_id. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden, not_community_member. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<List<GroupResponse>?> GetChatCommunitiesCommunityIdGroupsAsync(string communityId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}/groups", new (string, object?)[] { ("community_id", (object?)communityId) }, Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => HaivenJsonRead.List<GroupResponse>(node, path, (node, path) => RestJson.ReadGroupResponse(node, path)));
		}

		/// <summary>Create community group</summary>
		/// <remarks>
		/// <para>Creates and returns a new group for the community</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, invalid_community_id, invalid_group_name, invalid_emoji. 401 Unauthorized: unauthorized. 403 The caller lacks the permission, or their age does not allow communities: forbidden, emoji_not_owned, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<GroupResponse?> PostChatCommunitiesCommunityIdGroupsAsync(string communityId, CreateGroupRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}/groups", new (string, object?)[] { ("community_id", (object?)communityId) }, Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadGroupResponse(node, path));
		}

		/// <summary>Update community group</summary>
		/// <remarks>
		/// <para>Updates and returns a group for the community</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, invalid_community_id, invalid_group_id, invalid_group_name, invalid_emoji. 401 Unauthorized: unauthorized. 403 The caller lacks the permission, or their age does not allow communities: forbidden, emoji_not_owned, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 404 Not Found: resource_not_found. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<GroupResponse?> PatchChatCommunitiesCommunityIdGroupsGroupIdAsync(string communityId, string groupId, CreateGroupRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}/groups/{group_id}", new (string, object?)[] { ("community_id", (object?)communityId), ("group_id", (object?)groupId) }, Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("PATCH", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadGroupResponse(node, path));
		}

		/// <summary>Delete community group</summary>
		/// <remarks>
		/// <para>Deletes a community group</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_community_id, invalid_group_id. 401 Unauthorized: unauthorized. 403 The caller lacks the permission, or their age does not allow communities: forbidden, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task DeleteChatCommunitiesCommunityIdGroupsGroupIdAsync(string communityId, string groupId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}/groups/{group_id}", new (string, object?)[] { ("community_id", (object?)communityId), ("group_id", (object?)groupId) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("DELETE", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>List community group members</summary>
		/// <remarks>
		/// <para>Returns a page of a community group's members, lowest user id first. Pass the `nextCursor` from a response back as `afterUserId` to get the following page; a null `nextCursor` is the end of the group.</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_community_id, invalid_group_id, invalid_member_id, invalid_limit. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden, not_community_member. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<CommunityGroupMembersPage?> GetChatCommunitiesCommunityIdGroupsGroupIdMembersAsync(string communityId, string groupId, string? afterUserId = null, long? limit = null, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}/groups/{group_id}/members", new (string, object?)[] { ("community_id", (object?)communityId), ("group_id", (object?)groupId) }, new (string, object?)[] { ("afterUserId", (object?)afterUserId), ("limit", (object?)limit) });
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadCommunityGroupMembersPage(node, path));
		}

		/// <summary>Add community group member</summary>
		/// <remarks>
		/// <para>Adds a user to a community group</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_community_id, invalid_group_id, invalid_user_id. 401 Unauthorized: unauthorized. 403 The caller lacks the permission, or their age does not allow communities: forbidden, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task PostChatCommunitiesCommunityIdGroupsGroupIdMembersUserIdAsync(string communityId, string groupId, string userId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}/groups/{group_id}/members/{user_id}", new (string, object?)[] { ("community_id", (object?)communityId), ("group_id", (object?)groupId), ("user_id", (object?)userId) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Remove community group member</summary>
		/// <remarks>
		/// <para>Removes a user from a community group</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_community_id, invalid_group_id, invalid_user_id. 401 Unauthorized: unauthorized. 403 The caller lacks the permission, or their age does not allow communities: forbidden, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task DeleteChatCommunitiesCommunityIdGroupsGroupIdMembersUserIdAsync(string communityId, string groupId, string userId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}/groups/{group_id}/members/{user_id}", new (string, object?)[] { ("community_id", (object?)communityId), ("group_id", (object?)groupId), ("user_id", (object?)userId) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("DELETE", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Create community image</summary>
		/// <remarks>
		/// <para>Creates a community icon or cover image and returns a presigned upload URL. The image serves only once it is completed and has cleared review.</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, invalid_community_id, image_fields_required, invalid_image_type, unsupported_content_type. 401 Unauthorized: unauthorized. 403 The caller lacks the permission, or their age does not allow communities: forbidden, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<CreateImageItemResponse?> PostChatCommunitiesCommunityIdImagesAsync(string communityId, CreateCommunityImageRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}/images", new (string, object?)[] { ("community_id", (object?)communityId) }, Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadCreateImageItemResponse(node, path));
		}

		/// <summary>Mark community image complete</summary>
		/// <remarks>
		/// <para>Marks a community image as uploaded and promotes it once it has cleared review. Answers 202 while a verdict is pending and 422 when the image was rejected.</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, invalid_community_id. 401 Unauthorized: unauthorized. 403 The caller lacks the permission, or their age does not allow communities: forbidden, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 404 Not Found: resource_not_found. 409 Conflict: upload_missing, upload_content_type_mismatch. 422 Unprocessable Entity: media_rejected. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<Scanning?> PostChatCommunitiesCommunityIdImagesCompleteAsync(string communityId, CompleteCommunityImageRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}/images/complete", new (string, object?)[] { ("community_id", (object?)communityId) }, Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadScanning(node, path));
		}

		/// <summary>Clear community image</summary>
		/// <remarks>
		/// <para>Removes the community's icon or cover. Clearing an image the community does not have succeeds.</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_community_id, invalid_image_type. 401 Unauthorized: unauthorized. 403 The caller lacks the permission, or their age does not allow communities: forbidden, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task DeleteChatCommunitiesCommunityIdImagesImageTypeAsync(string communityId, string imageType, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}/images/{image_type}", new (string, object?)[] { ("community_id", (object?)communityId), ("image_type", (object?)imageType) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("DELETE", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>List community invites</summary>
		/// <remarks>
		/// <para>Returns a list of all invites for the following community</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<List<InviteResponse>?> GetChatCommunitiesCommunityIdInvitesAsync(string communityId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}/invites", new (string, object?)[] { ("community_id", (object?)communityId) }, Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => HaivenJsonRead.List<InviteResponse>(node, path, (node, path) => RestJson.ReadInviteResponse(node, path)));
		}

		/// <summary>Creates new community invite</summary>
		/// <remarks>
		/// <para>This will create a new community invite with the provided details</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 403 The caller lacks the permission, or their age does not allow communities: forbidden, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 404 Not Found: resource_not_found. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<InviteResponse?> PostChatCommunitiesCommunityIdInvitesAsync(string communityId, CreateCommunityInviteRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}/invites", new (string, object?)[] { ("community_id", (object?)communityId) }, Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadInviteResponse(node, path));
		}

		/// <summary>Join community</summary>
		/// <remarks>
		/// <para>Adds calling user as a member to the community. Only a public, open community can be joined here; the others are joined through an invite.</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_community_id. 401 Unauthorized: unauthorized. 403 The community is invite only, or the caller's age does not allow communities: community_invite_only, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 404 The community does not exist, is archived, or is private: resource_not_found. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task PostChatCommunitiesCommunityIdJoinAsync(string communityId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}/join", new (string, object?)[] { ("community_id", (object?)communityId) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>List community join requests</summary>
		/// <remarks>
		/// <para>Returns a page of the community's pending join requests, oldest first, to its owner alone. Requesters the owner cannot interact with are left out. Pass the `nextCursor` from a response back as `afterRequestId` to get the following page; a null `nextCursor` is the end of the list.</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_community_id, bad_request, invalid_limit. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<CommunityJoinRequestsPage?> GetChatCommunitiesCommunityIdJoinRequestsAsync(string communityId, string? afterRequestId = null, long? limit = null, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}/join-requests", new (string, object?)[] { ("community_id", (object?)communityId) }, new (string, object?)[] { ("afterRequestId", (object?)afterRequestId), ("limit", (object?)limit) });
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadCommunityJoinRequestsPage(node, path));
		}

		/// <summary>Request to join community</summary>
		/// <remarks>
		/// <para>Asks the owner of a public, invite-only community to let the caller in, and notifies them. An open community is joined instead (409), and a private one is 404, the same as one that does not exist. A player has one request per community. Asking again while it waits, or within 24 hours after the owner denied it, is 409 join_request_pending either way: the player is never told of a deny.</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_community_id. 401 Unauthorized: unauthorized. 403 The caller's age does not allow communities: age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 404 The community does not exist, is archived, or is private: resource_not_found. 409 The community is open, the caller is a member, or a request is pending: community_open, already_community_member, join_request_pending. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task PostChatCommunitiesCommunityIdJoinRequestsAsync(string communityId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}/join-requests", new (string, object?)[] { ("community_id", (object?)communityId) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Approve community join request</summary>
		/// <remarks>
		/// <para>Joins the requester to the community, as accepting an invite would. Only the owner may approve.</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_community_id, bad_request. 401 Unauthorized: unauthorized. 403 The caller lacks the permission, or their age does not allow communities: forbidden, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 404 No pending request with this id in the community: request_not_found. 500 Internal Server Error: internal_error. 503 The requester's age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task PostChatCommunitiesCommunityIdJoinRequestsRequestIdApproveAsync(string communityId, string requestId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}/join-requests/{request_id}/approve", new (string, object?)[] { ("community_id", (object?)communityId), ("request_id", (object?)requestId) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Deny community join request</summary>
		/// <remarks>
		/// <para>Refuses the request without telling the requester, who may ask again 24 hours later. Only the owner may deny.</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_community_id, bad_request. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden. 404 No pending request with this id in the community: request_not_found. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task PostChatCommunitiesCommunityIdJoinRequestsRequestIdDenyAsync(string communityId, string requestId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}/join-requests/{request_id}/deny", new (string, object?)[] { ("community_id", (object?)communityId), ("request_id", (object?)requestId) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Get community members</summary>
		/// <remarks>
		/// <para>Returns a page of the community's members, oldest membership first. Pass the `nextCursor` from a response back as `afterMemberId` to get the following page; a null `nextCursor` is the end of the roster. Members of the community and users currently previewing it may both read the roster.</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_community_id, invalid_member_id, invalid_limit. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden, not_community_member. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<CommunityMembersPage?> GetChatCommunitiesCommunityIdMembersAsync(string communityId, string? afterMemberId = null, long? limit = null, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}/members", new (string, object?)[] { ("community_id", (object?)communityId) }, new (string, object?)[] { ("afterMemberId", (object?)afterMemberId), ("limit", (object?)limit) });
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadCommunityMembersPage(node, path));
		}

		/// <summary>Remove community member</summary>
		/// <remarks>
		/// <para>Removes a current member from the community</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_community_id, invalid_member_id, cannot_remove_owner. 401 Unauthorized: unauthorized. 403 The caller lacks the permission to remove someone else, or their age does not allow communities: forbidden, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task DeleteChatCommunitiesCommunityIdMembersMemberIdAsync(string communityId, string memberId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}/members/{member_id}", new (string, object?)[] { ("community_id", (object?)communityId), ("member_id", (object?)memberId) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("DELETE", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Transfer chat community ownership</summary>
		/// <remarks>
		/// <para>Hands the community to another member, who becomes its owner with every owner right. Only the owner of a community they own directly may transfer it; one owned by a studio can't be. The new owner must be an active member whose account is in good standing, with no block between the two. The previous owner stays a member with the roles they already hold. Members receive chat.community.updated with the new ownerUserId.</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, invalid_community_id, invalid_user_id, community_transfer_self_forbidden. 401 Unauthorized: unauthorized. 403 Not the owner, also when the community changed hands or was deleted during the request, or feature_disabled: transferring a community is switched off: forbidden, feature_disabled. 404 No member by that id who can take the community. A community deleted between the request's first two reads answers 404 too.: user_not_found. 409 The community is owned by a studio: community_owned_by_studio. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<CommunityResponse?> PutChatCommunitiesCommunityIdOwnerAsync(string communityId, TransferCommunityRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}/owner", new (string, object?)[] { ("community_id", (object?)communityId) }, Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("PUT", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadCommunityResponse(node, path));
		}

		/// <summary>Report Community</summary>
		/// <remarks>
		/// <para>Reports a community to Haiven, with the same reasons as a player or message. The caller can report the same community once per hour, and can't report one they own. **NOTE:** The community's owner is not notified. 503 `temporarily_unavailable` when deletions keep the report waiting longer than 5 seconds. Nothing was filed: retry shortly.</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 404 Not Found: resource_not_found. 500 Internal Server Error: internal_error. 503 Service Unavailable: temporarily_unavailable.</para>
		/// </remarks>
		public async Task PostChatCommunitiesCommunityIdReportAsync(string communityId, CommunityReportRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}/report", new (string, object?)[] { ("community_id", (object?)communityId) }, Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Get community stats</summary>
		/// <remarks>
		/// <para>Returns the community's activity summary: open reports, message rate and last activity. Restricted to callers holding community.view_insights, which is the owner unless a role has been granted it. messagesPerDay is the mean over the trailing seven days and previousMessagesPerDay the mean over the seven days before; lastActiveAt is null for a community with no visible messages.</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_community_id. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<CommunityStatsResponse?> GetChatCommunitiesCommunityIdStatsAsync(string communityId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/communities/{community_id}/stats", new (string, object?)[] { ("community_id", (object?)communityId) }, Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadCommunityStatsResponse(node, path));
		}

		/// <summary>List User DMs</summary>
		/// <remarks>
		/// <para>Returns a list of a users DMs **NOTE:** DMs with a blocked user are omitted, the friend carries a leftAt once they have left the dm, and a DM with someone no longer a friend is readOnly: its history is readable but sends are refused</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<List<DMListing>?> GetChatMeAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/me", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => HaivenJsonRead.List<DMListing>(node, path, (node, path) => RestJson.ReadDMListing(node, path)));
		}

		/// <summary>Leave DM</summary>
		/// <remarks>
		/// <para>Leaves a DM the user is a member of **NOTE:** The other member keeps the conversation and is notified over the websocket</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_channel_id. 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task PostChatMeChannelIdLeaveAsync(string channelId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/me/{channel_id}/leave", new (string, object?)[] { ("channel_id", (object?)channelId) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Create new chat dm</summary>
		/// <remarks>
		/// <para>Creates and returns a new chat dm with the requested user **NOTE:** The two users must be friends, and a user cannot dm themselves A friend whose account is disabled, banned or locked by a failed parental consent answers user_not_found. Deleting an account ends its friendships, so a deleted friend answers not_friends.</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_user_id, dm_self_forbidden. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden, not_friends, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 404 Not Found: user_not_found. 500 Internal Server Error: internal_error. 503 Service Unavailable: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<DM?> PostChatMeUserIdAsync(string userId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/me/{user_id}", new (string, object?)[] { ("user_id", (object?)userId) }, Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadDM(node, path));
		}

		/// <summary>Create message</summary>
		/// <remarks>
		/// <para>Creates and returns a new message</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, content_required, invalid_channel_id, invalid_parent_message_id, invalid_emoji. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden, not_channel_member, emoji_not_owned, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 500 Internal Server Error: internal_error. 503 The age check could not be made: auth_unavailable, age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<MessageSubmission?> PostChatMessagesAsync(SendMessageRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/messages", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadMessageSubmission(node, path));
		}

		/// <summary>Edit message</summary>
		/// <remarks>
		/// <para>Edits and returns a message</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, content_required, invalid_message_id, invalid_emoji. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden, not_message_author, emoji_not_owned, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 500 Internal Server Error: internal_error. 503 The age check could not be made: auth_unavailable, age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<MessageSubmission?> PatchChatMessagesAsync(EditMessageRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/messages", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("PATCH", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadMessageSubmission(node, path));
		}

		/// <summary>Delete message</summary>
		/// <remarks>
		/// <para>Delete a message The user must be the message author or have the correct community permissions</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_message_id. 401 Unauthorized: unauthorized. 403 The caller is not the author and cannot moderate the channel, or their age does not allow communities: forbidden, not_message_author, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 404 Not Found: message_not_found. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<MessageEvent?> DeleteChatMessagesMessageIdAsync(string messageId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/messages/{message_id}", new (string, object?)[] { ("message_id", (object?)messageId) }, Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("DELETE", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadMessageEvent(node, path));
		}

		/// <summary>Add my reaction to a message</summary>
		/// <remarks>
		/// <para>Adds the caller's reaction with one emoji. The caller must be able to send in the message's channel. Adding the same reaction twice is not an error. A message holds up to 20 different emoji.</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_message_id, invalid_emoji. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden, not_channel_member, emoji_not_owned, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 404 Not Found: message_not_found. 409 Conflict: reaction_limit_reached. 500 Internal Server Error: internal_error. 503 The age check could not be made: auth_unavailable, age_assurance_unavailable.</para>
		/// </remarks>
		public async Task PutChatMessagesMessageIdReactionsEmojiAsync(string messageId, string emoji, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/messages/{message_id}/reactions/{emoji}", new (string, object?)[] { ("message_id", (object?)messageId), ("emoji", (object?)emoji) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("PUT", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Remove my reaction from a message</summary>
		/// <remarks>
		/// <para>Removes the caller's reaction with one emoji. It succeeds whether or not the reaction existed.</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_message_id, invalid_emoji. 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task DeleteChatMessagesMessageIdReactionsEmojiAsync(string messageId, string emoji, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/messages/{message_id}/reactions/{emoji}", new (string, object?)[] { ("message_id", (object?)messageId), ("emoji", (object?)emoji) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("DELETE", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Report Message</summary>
		/// <remarks>
		/// <para>Reports a chat message to Haiven. The reported author and a snapshot of the message are resolved server-side, so only the reason and details are accepted from the caller. The caller must be a current member of the message's channel or, on a session channel, a former participant of that session reporting a message created during their participation. A game credential may report only a message in a session channel of its own app; any other message answers 403 message_not_accessible. A caller can report a given message only once. **NOTE:** The author of the reported message is not notified.</para>
		/// <para>Tags: chat.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, report_reason_invalid, report_self_forbidden, report_limit_reached. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden, message_not_accessible. 404 Not Found: message_not_found. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task PostChatMessagesMessageIdReportAsync(string messageId, MessageReportRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/chat/messages/{message_id}/report", new (string, object?)[] { ("message_id", (object?)messageId) }, Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Grant a subscriber reward from a game server</summary>
		/// <remarks>
		/// <para>Records the game server's grant of one reward to a player against the player's current paid subscription period, as server_confirmed by the presented environment key. The rules are those of POST /users/me/rewards/claims. Through a registered sandbox environment the grant is a sandbox claim: it needs a player in the game's studio, has no subscription period, and can be made once until the reward is removed. To confirm a claim the player's client already made, use the confirm route instead: a second claim of the same reward is reward_already_claimed. A new sandbox claim returns 503 until every serving task can read both claim tables.</para>
		/// <para>Tags: integrations, rewards.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 A malformed claim, an unknown integrationId, or a rewardRef that is not an active reward of the integration: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 403 reward_not_eligible: forbidden. 409 reward_already_claimed or reward_claim_conflict: resource_already_exists. 500 Internal Server Error: internal_error. 503 internal_error: internal_error.</para>
		/// </remarks>
		public async Task<RewardClaimResponse?> PostEnvironmentsRewardsClaimsAsync(ServerClaimRewardRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/environments/rewards/claims", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadRewardClaimResponse(node, path));
		}

		/// <summary>Confirm a player's reward claim from a game server</summary>
		/// <remarks>
		/// <para>Upgrades a client_reported claim of the key's own integration to server_confirmed. Confirming twice returns the confirmed claim. A claim of another integration is reported as not found.</para>
		/// <para>Tags: integrations, rewards.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 404 Not Found: resource_not_found. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<RewardClaimResponse?> PostEnvironmentsRewardsClaimsClaimIdConfirmAsync(string claimId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/environments/rewards/claims/{claim_id}/confirm", new (string, object?)[] { ("claim_id", (object?)claimId) }, Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadRewardClaimResponse(node, path));
		}

		/// <summary>Get my access to a game</summary>
		/// <remarks>
		/// <para>Returns whether the authenticated player may launch the game with this App ID, and why. An itemless game answers basis free when its admin free marker is set or a studio-set zero price has taken effect. Listed access items take precedence. The owner or a current member of a studio that owns the game gets basis granted when a purchase, a held access item, or free access does not already supply a basis. A game that is missing answers 404, and so does any game but the credential's own for a game credential. An unpublished game answers its own game credential and the caller's studio; a web bearer outside the studio gets 404. 403 forbidden means the bearer is a web token where only a game credential is accepted. 401 means the bearer was refused (missing, invalid, expired, or no account behind it) and the player must sign in again; 503 auth_unavailable means the bearer verified but the account could not be read, and the client retries. 429 rate_limited carries Retry-After in seconds.</para>
		/// <para>Tags: games.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden. 404 Not Found: resource_not_found. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error. 503 Service Unavailable: auth_unavailable.</para>
		/// </remarks>
		public async Task<GameAccessResponse?> GetGamesAccessAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/games/{game_id}/access", new (string, object?)[] { ("game_id", (object?)AppId()) }, Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadGameAccessResponse(node, path));
		}

		/// <summary>List sessions I can join</summary>
		/// <remarks>
		/// <para>Open public sessions, and friends sessions of a host who is the caller's friend, newest first, 50 a page. Sessions the caller's age group, a block or a signed-out account could not join are left out, and mixed-age sessions are never listed.</para>
		/// <para>Tags: sessions.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden. 404 Not Found: session_not_found. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error. 503 Service Unavailable: auth_unavailable.</para>
		/// </remarks>
		public async Task<SessionList?> GetGamesSessionsAsync(string? cursor = null, long? limit = null, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/games/{game_id}/sessions", new (string, object?)[] { ("game_id", (object?)AppId()) }, new (string, object?)[] { ("cursor", (object?)cursor), ("limit", (object?)limit) });
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadSessionList(node, path));
		}

		/// <summary>Create a peer-to-peer session</summary>
		/// <remarks>
		/// <para>Opens a session with the caller as host, bound to the caller's game socket named by connectionId. The server decides the age group and the relay policy; public, child and mixed-age sessions are always relay-only. A repeated admissionId with the same body and resumeToken returns the first answer; with anything else it is 409 already_in_session. 409 connection_not_bound means connectionId is not a live game socket of this game and integration.</para>
		/// <para>Tags: sessions.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden, game_access_required, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 404 Not Found: session_not_found. 409 Conflict: connection_not_bound, already_in_session. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error. 503 Service Unavailable: auth_unavailable, relay_unavailable.</para>
		/// </remarks>
		public async Task<CreateResponse?> PostGamesSessionsAsync(CreateRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/games/{game_id}/sessions", new (string, object?)[] { ("game_id", (object?)AppId()) }, Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadCreateResponse(node, path));
		}

		/// <summary>Get a session's roster</summary>
		/// <remarks>
		/// <para>The session and its current members, for a current member only. The host SDK reads it every 30 seconds to reconcile its connections.</para>
		/// <para>Tags: sessions.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 403 Forbidden: forbidden. 404 Not Found: session_not_found. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error. 503 Service Unavailable: auth_unavailable.</para>
		/// </remarks>
		public async Task<Roster?> GetGamesSessionsSessionIdAsync(string sessionId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/games/{game_id}/sessions/{session_id}", new (string, object?)[] { ("game_id", (object?)AppId()), ("session_id", (object?)sessionId) }, Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadRoster(node, path));
		}

		/// <summary>Update a session</summary>
		/// <remarks>
		/// <para>The host locks or unlocks the session, changes its visibility within its relay policy, or replaces its metadata. A change to private generates a new joinCode and a change away from private clears it. Every member receives session.updated.</para>
		/// <para>Tags: sessions.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden. 404 Not Found: session_not_found. 409 Conflict: session_update_refused. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error. 503 Service Unavailable: auth_unavailable.</para>
		/// </remarks>
		public async Task<Roster?> PatchGamesSessionsSessionIdAsync(string sessionId, UpdateRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/games/{game_id}/sessions/{session_id}", new (string, object?)[] { ("game_id", (object?)AppId()), ("session_id", (object?)sessionId) }, Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("PATCH", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadRoster(node, path));
		}

		/// <summary>Declare a session chat</summary>
		/// <remarks>
		/// <para>With memberUserIds, creates a chat that only the listed players read and send on: a team, a two-player private chat or a small group. With {"kind":"global","key":"..."}, the host defines a global chat. Current and later participants join it. The key is unique in the session, and a session can have at most 16 game-defined global chats. chatChannelId on create, join and the roster identifies the automatic global chat. The roster lists additional game-defined global chats as globalChats. Any signed-in current participant may declare a member chat. For a global declaration, a current participant who is not the host gets 403 forbidden, and an outsider gets 404 session_not_found. A member list holds 2 to 16 current members, each once, the caller among them, and never changes. A global chat sends no memberUserIds. The 201 body and session.chat.declared carry kind, and a game-defined global chat also carries key. A member who blocked the declarer sees neither the declaration event nor the chat in memberChats. The declaration still succeeds. 404 resource_not_found answers a listed player who is not a current member or who is signed out, the same for both. 400 bad_request answers a seventeenth game-defined global chat. 409 resource_already_exists answers a global chat key the session already has. A child is listed whatever its parent allows. Sending, reading and receiving member-chat messages require the direct-message permission and a parental allowlist covering every other member. Global chats use the session's visibility rule.</para>
		/// <para>Tags: sessions.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden. 404 Not Found: session_not_found, resource_not_found. 409 Conflict: resource_already_exists. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error. 503 Service Unavailable: auth_unavailable.</para>
		/// </remarks>
		public async Task<DeclareChatResponse?> PostGamesSessionsSessionIdChatsAsync(string sessionId, DeclareChatRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/games/{game_id}/sessions/{session_id}/chats", new (string, object?)[] { ("game_id", (object?)AppId()), ("session_id", (object?)sessionId) }, Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadDeclareChatResponse(node, path));
		}

		/// <summary>Invite a friend to a session</summary>
		/// <remarks>
		/// <para>Sends the friend a Haiven notification with the game and the session. An invite lets the friend join a friends or private session. 404 resource_not_found answers a user who is not the caller's friend, is blocked, or fails the session's age rule.</para>
		/// <para>Tags: sessions.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden. 404 Not Found: session_not_found, resource_not_found. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error. 503 Service Unavailable: auth_unavailable.</para>
		/// </remarks>
		public async Task PostGamesSessionsSessionIdInvitesAsync(string sessionId, InviteRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/games/{game_id}/sessions/{session_id}/invites", new (string, object?)[] { ("game_id", (object?)AppId()), ("session_id", (object?)sessionId) }, Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Join a peer-to-peer session</summary>
		/// <remarks>
		/// <para>Admits the caller as a guest, bound to the caller's game socket named by connectionId. 404 session_not_found answers a missing session and every hidden refusal alike: age group, block, visibility and the mixed-age rule. 403 game_access_required comes after those checks, so it never reveals a hidden session; the SDK offers the store page.</para>
		/// <para>Tags: sessions.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden, kicked_from_session, game_access_required, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 404 Not Found: session_not_found. 409 Conflict: connection_not_bound, already_in_session, session_locked, session_full. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error. 503 Service Unavailable: auth_unavailable.</para>
		/// </remarks>
		public async Task<JoinResponse?> PostGamesSessionsSessionIdMembersAsync(string sessionId, JoinRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/games/{game_id}/sessions/{session_id}/members", new (string, object?)[] { ("game_id", (object?)AppId()), ("session_id", (object?)sessionId) }, Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadJoinResponse(node, path));
		}

		/// <summary>Leave a session</summary>
		/// <remarks>
		/// <para>Ends the caller's participation. The host's leave closes the session for every member.</para>
		/// <para>Tags: sessions.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 403 Forbidden: forbidden. 404 Not Found: session_not_found. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error. 503 Service Unavailable: auth_unavailable.</para>
		/// </remarks>
		public async Task DeleteGamesSessionsSessionIdMembersMeAsync(string sessionId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/games/{game_id}/sessions/{session_id}/members/me", new (string, object?)[] { ("game_id", (object?)AppId()), ("session_id", (object?)sessionId) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("DELETE", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Kick a member</summary>
		/// <remarks>
		/// <para>The host ends a guest's participation. The guest cannot rejoin this session.</para>
		/// <para>Tags: sessions.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden. 404 Not Found: session_not_found. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error. 503 Service Unavailable: auth_unavailable.</para>
		/// </remarks>
		public async Task DeleteGamesSessionsSessionIdMembersUserIdAsync(string sessionId, string userId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/games/{game_id}/sessions/{session_id}/members/{user_id}", new (string, object?)[] { ("game_id", (object?)AppId()), ("session_id", (object?)sessionId), ("user_id", (object?)userId) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("DELETE", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>k-ID webhook receiver</summary>
		/// <remarks>
		/// <para>Receives signed event callbacks from k-ID. Not part of the public API surface.</para>
		/// <para>Tags: webhooks.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Invalid or missing signature: unauthorized. 500 A database write or cache invalidation failed; retry expected: internal_error. 503 Webhook receiver not configured: internal_error.</para>
		/// </remarks>
		public async Task PostHooksKidAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/hooks/kid", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Submit webhook form</summary>
		/// <remarks>
		/// <para>Accepts form submissions and stores them in the database</para>
		/// <para>Tags: webhooks.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 player-beta and early-developer need an email: bad_request, failed_to_decode_json, invalid_form_request, unsupported_content_type, hook_name_required, email_required. 404 Unknown hook: resource_not_found. 409 already_on_waitlist: the email already joined this hook's waitlist: already_on_waitlist. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<WebhookResponse?> PostHooksNameAsync(string name, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/hooks/{name}", new (string, object?)[] { ("name", (object?)name) }, Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadWebhookResponse(node, path));
		}

		/// <summary>Grant a subscriber reward from a game server</summary>
		/// <remarks>
		/// <para>Deprecated.</para>
		/// <para>Records the game server's grant of one reward to a player against the player's current paid subscription period, as server_confirmed by the presented environment key. The rules are those of POST /users/me/rewards/claims. Through a registered sandbox environment the grant is a sandbox claim: it needs a player in the game's studio, has no subscription period, and can be made once until the reward is removed. To confirm a claim the player's client already made, use the confirm route instead: a second claim of the same reward is reward_already_claimed. A new sandbox claim returns 503 until every serving task can read both claim tables. Use POST /environments/rewards/claims. The /integrations path is a deprecated alias, served through the v0.1.0 SDK general release after the 0.1.0-preview line. Retirement can be tested in the v0.2.0 previews after consumer migration and contract compatibility checks.</para>
		/// <para>Tags: integrations, rewards.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 A malformed claim, an unknown integrationId, or a rewardRef that is not an active reward of the integration: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 403 reward_not_eligible: forbidden. 409 reward_already_claimed or reward_claim_conflict: resource_already_exists. 500 Internal Server Error: internal_error. 503 internal_error: internal_error.</para>
		/// </remarks>
		public async Task<RewardClaimResponse?> PostIntegrationsRewardsClaimsAsync(ServerClaimRewardRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/integrations/rewards/claims", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadRewardClaimResponse(node, path));
		}

		/// <summary>Confirm a player's reward claim from a game server</summary>
		/// <remarks>
		/// <para>Deprecated.</para>
		/// <para>Upgrades a client_reported claim of the key's own integration to server_confirmed. Confirming twice returns the confirmed claim. A claim of another integration is reported as not found. Use POST /environments/rewards/claims/{claim_id}/confirm. The /integrations path is a deprecated alias, served through the v0.1.0 SDK general release after the 0.1.0-preview line. Retirement can be tested in the v0.2.0 previews after consumer migration and contract compatibility checks.</para>
		/// <para>Tags: integrations, rewards.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 404 Not Found: resource_not_found. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<RewardClaimResponse?> PostIntegrationsRewardsClaimsClaimIdConfirmAsync(string claimId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/integrations/rewards/claims/{claim_id}/confirm", new (string, object?)[] { ("claim_id", (object?)claimId) }, Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadRewardClaimResponse(node, path));
		}

		/// <summary>Get invite</summary>
		/// <remarks>
		/// <para>Returns the details for an invite so the frontend can preview it before the user accepts.</para>
		/// <para>Tags: invites.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 404 Not Found: resource_not_found. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<InviteResponse?> GetInvitesCodeAsync(string code, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/invites/{code}", new (string, object?)[] { ("code", (object?)code) }, Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadInviteResponse(node, path));
		}

		/// <summary>Accept invite</summary>
		/// <remarks>
		/// <para>Accepts an invite and joins the user to the related studio or community</para>
		/// <para>Tags: invites.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_invite_code, dev_eula_required. 401 Unauthorized: unauthorized. 403 Forbidden: age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 404 Not Found: resource_not_found. 500 Internal Server Error: internal_error. 503 Service Unavailable: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task PostInvitesCodeAsync(string code, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/invites/{code}", new (string, object?)[] { ("code", (object?)code) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Delete invite</summary>
		/// <remarks>
		/// <para>Deletes an invite if it was created by the requesting user or the requesting user has the correct permissions. Deleting someone else's community invite also needs the caller's age to allow communities.</para>
		/// <para>Tags: invites.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task DeleteInvitesCodeAsync(string code, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/invites/{code}", new (string, object?)[] { ("code", (object?)code) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("DELETE", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Accept a legal document</summary>
		/// <remarks>
		/// <para>Records the caller's agreement to the current version of a document. Accepting a version that is no longer current is refused rather than recorded.</para>
		/// <para>Tags: legal.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 404 Not Found: resource_not_found. 409 Conflict: legal_version_stale. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task PostLegalAcceptAsync(AcceptRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/legal/accept", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Get the current legal document</summary>
		/// <remarks>
		/// <para>Returns the current published document of a type, or 204 when none is published. Public: the signup page reads this before an account exists.</para>
		/// <para>Tags: legal.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<DocumentResponse?> GetLegalTypeAsync(string type, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/legal/{type}", new (string, object?)[] { ("type", (object?)type) }, Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadDocumentResponse(node, path));
		}

		/// <summary>Permalink to the current legal document</summary>
		/// <remarks>
		/// <para>Redirects to the current published PDF, or 204 when none is published. The CDN URL is version-scoped, so this is the only link that stays valid across a version bump -- it is what the marketing site should point at.</para>
		/// <para>Tags: legal.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task GetLegalTypePdfAsync(string type, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/legal/{type}/pdf", new (string, object?)[] { ("type", (object?)type) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>The current Message of the Day, before sign-in</summary>
		/// <remarks>
		/// <para>Returns the active platform Message of the Day for a game whose player has not linked a Haiven account yet, so the game can show it next to its sign-in prompt. Send the public Environment ID used by the login handoff. An unknown ID returns 400. Answers 204 when no message is active. A signed-in SDK connection receives the same message as the `motd` WebSocket event.</para>
		/// <para>Tags: motd.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<Motd?> GetMotdAsync(string? environmentId = null, string? integrationId = null, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/motd", Array.Empty<(string, object?)>(), new (string, object?)[] { ("environment_id", (object?)environmentId), ("integration_id", (object?)integrationId) });
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadMotd(node, path));
		}

		/// <summary>OnLoad notifications for the current user</summary>
		/// <remarks>
		/// <para>Returns the full notification list and the unread subset for the authenticated user. Intended to be called by clients on connect/boot to seed local state before subscribing for live updates over the websocket.</para>
		/// <para>Tags: notifications.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<OnLoadResponse?> GetNotificationsAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/notifications", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadOnLoadResponse(node, path));
		}

		/// <summary>List unread notifications for the current user</summary>
		/// <remarks>
		/// <para>Tags: notifications.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<List<Notification>?> GetNotificationsUnreadAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/notifications/unread", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => HaivenJsonRead.List<Notification>(node, path, (node, path) => RestJson.ReadNotification(node, path)));
		}

		/// <summary>List available permission definitions for a scope</summary>
		/// <remarks>
		/// <para>Returns the definitions of permissions that can be assigned to a scope</para>
		/// <para>Tags: permissions.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized.</para>
		/// </remarks>
		public async Task<List<Definition>?> GetPermissionsDefinitionsAsync(string scope, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/permissions/definitions", Array.Empty<(string, object?)>(), new (string, object?)[] { ("scope", (object?)scope) });
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => HaivenJsonRead.List<Definition>(node, path, (node, path) => RestJson.ReadDefinition(node, path)));
		}

		/// <summary>List roles for a resource</summary>
		/// <remarks>
		/// <para>Returns all roles defined for the given community, studio, or app</para>
		/// <para>Tags: permissions.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<List<Role>?> GetPermissionsResourceIdRolesAsync(string resourceId, string scope, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/permissions/{resource_id}/roles", new (string, object?)[] { ("resource_id", (object?)resourceId) }, new (string, object?)[] { ("scope", (object?)scope) });
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => HaivenJsonRead.List<Role>(node, path, (node, path) => RestJson.ReadRole(node, path)));
		}

		/// <summary>Create a role for a resource</summary>
		/// <remarks>
		/// <para>Creates a new role with the given permissions for a community, studio, or app</para>
		/// <para>Tags: permissions.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 403 The caller lacks the permission, or, for a community's roles, their age does not allow communities: forbidden, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<Role?> PostPermissionsResourceIdRolesAsync(string resourceId, string scope, CreateRoleRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/permissions/{resource_id}/roles", new (string, object?)[] { ("resource_id", (object?)resourceId) }, new (string, object?)[] { ("scope", (object?)scope) });
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadRole(node, path));
		}

		/// <summary>Update a role</summary>
		/// <remarks>
		/// <para>Updates the name, color, icon and/or permissions of an existing role. The everyone role takes only permissions, color and icon.</para>
		/// <para>Tags: permissions.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 403 The caller lacks the permission, or, for a community's roles, their age does not allow communities: forbidden, role_not_owned, role_not_in_scope, system_role_forbidden, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<Role?> PatchPermissionsResourceIdRolesRoleIdAsync(string resourceId, string roleId, string scope, UpdateRoleRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/permissions/{resource_id}/roles/{role_id}", new (string, object?)[] { ("resource_id", (object?)resourceId), ("role_id", (object?)roleId) }, new (string, object?)[] { ("scope", (object?)scope) });
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("PATCH", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadRole(node, path));
		}

		/// <summary>Delete a role</summary>
		/// <remarks>
		/// <para>Deletes a role from the given community, studio, or app</para>
		/// <para>Tags: permissions.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 403 The caller lacks the permission, or, for a community's roles, their age does not allow communities: forbidden, role_not_owned, role_not_in_scope, system_role_forbidden, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task DeletePermissionsResourceIdRolesRoleIdAsync(string resourceId, string roleId, string scope, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/permissions/{resource_id}/roles/{role_id}", new (string, object?)[] { ("resource_id", (object?)resourceId), ("role_id", (object?)roleId) }, new (string, object?)[] { ("scope", (object?)scope) });
			await transport.SendAsync(new RestRequest("DELETE", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Assign a role to a member</summary>
		/// <remarks>
		/// <para>Assigns an existing role to a member of the given community, studio, or app scope.</para>
		/// <para>Tags: permissions.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 403 The caller lacks the permission, or, for a community's roles, their age does not allow communities: forbidden, role_not_owned, role_not_in_scope, system_role_forbidden, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task PostPermissionsResourceIdRolesRoleIdMembersUserIdAsync(string resourceId, string roleId, string userId, string scope, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/permissions/{resource_id}/roles/{role_id}/members/{user_id}", new (string, object?)[] { ("resource_id", (object?)resourceId), ("role_id", (object?)roleId), ("user_id", (object?)userId) }, new (string, object?)[] { ("scope", (object?)scope) });
			await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Revoke a role from a member</summary>
		/// <remarks>
		/// <para>Removes a role from a member of the given community, studio, or app scope.</para>
		/// <para>Tags: permissions.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 403 The caller lacks the permission, or, for a community's roles, their age does not allow communities: forbidden, role_not_owned, role_not_in_scope, system_role_forbidden, age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task DeletePermissionsResourceIdRolesRoleIdMembersUserIdAsync(string resourceId, string roleId, string userId, string scope, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/permissions/{resource_id}/roles/{role_id}/members/{user_id}", new (string, object?)[] { ("resource_id", (object?)resourceId), ("role_id", (object?)roleId), ("user_id", (object?)userId) }, new (string, object?)[] { ("scope", (object?)scope) });
			await transport.SendAsync(new RestRequest("DELETE", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Get the offline snapshot keys</summary>
		/// <remarks>
		/// <para>Returns the key set that verifies signed offline snapshots: a JWS with typ haiven-offline-keys+jwt, signed by a root key built into the SDK, over the public signing keys. keySet is null when both offline snapshots are off. Caches may keep the answer for an hour (Cache-Control: public, max-age=3600). The route takes no credential. 429 rate_limited carries Retry-After in seconds.</para>
		/// <para>Tags: public.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<KeysResponse?> GetPublicOfflineKeysAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/public/offline/keys", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadKeysResponse(node, path));
		}

		/// <summary>Gets Public studio profile</summary>
		/// <remarks>
		/// <para>Returns a publice studio profile using the provided studio slug</para>
		/// <para>Tags: public.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 404 Not Found: resource_not_found. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<StudioProfileResponse?> GetPublicStudiosSlugAsync(string slug, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/public/studios/{slug}", new (string, object?)[] { ("slug", (object?)slug) }, Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadStudioProfileResponse(node, path));
		}

		/// <summary>Gets public user profile</summary>
		/// <remarks>
		/// <para>Returns a public user profile using the provided username. Authentication is optional: an anonymous caller sees profiles set to public, and a signed-in caller also sees the profiles of friends who allow it, along with the user's presence. A profile the caller may not see answers 200 with identity fields only.</para>
		/// <para>Tags: public.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: username_required. 401 Unauthorized: unauthorized. 404 Not Found: user_not_found. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<PublicUserProfileResponse?> GetPublicUsersUsernameAsync(string username, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/public/users/{username}", new (string, object?)[] { ("username", (object?)username) }, Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadPublicUserProfileResponse(node, path));
		}

		/// <summary>Ingest SDK analytics events</summary>
		/// <remarks>
		/// <para>Accepts a batch of SDK analytics events. A current valid event is stored exactly once, keyed by its eventId, so a batch can be retried after a failure. An account under the minor floor keeps only Essential game.launch and sdk.health events, with no player, no session and no host properties beyond sdk.health status. Every other valid event for that account, and every legacy player-action type, is counted in accepted and not stored, including on retry. Invalid events are refused one by one and listed in rejected. Every other event is stored, except a discard described above. A 400 means the whole batch can never succeed: an empty or oversized batch, an unknown integrationId, or an unsupported context value. A bearer token is optional. When present it must be valid, and it attributes the events to its account; the body never names a player. A game credential is accepted for its own integrationId only; another one answers 403 forbidden.</para>
		/// <para>Tags: analytics.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<IngestAnalyticsResponse?> PostSdkAnalyticsEventsAsync(IngestAnalyticsRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/sdk/analytics/events", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadIngestAnalyticsResponse(node, path));
		}

		/// <summary>Report an SDK error</summary>
		/// <remarks>
		/// <para>Accepts one bounded, retry-safe SDK error report. Stack traces and arbitrary metadata are not accepted. Message is optional. Each annotation requires provenance and context, and neither should contain secrets. A stored report answers accepted true the first time and duplicate true on retry. A report from an account under the minor floor is not stored: it answers accepted true and duplicate false on every attempt, including a retry. Annotations identify their provenance as user or agent. A bearer token is optional; when present it must be valid and attributes the report to its account. A game credential is accepted for its own runtime.integrationId only; another one answers 403 forbidden.</para>
		/// <para>Tags: telemetry.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<ReportTelemetryErrorResponse?> PostSdkTelemetryErrorsAsync(ReportTelemetryErrorRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/sdk/telemetry/errors", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadReportTelemetryErrorResponse(node, path));
		}

		/// <summary>Protected Search</summary>
		/// <remarks>
		/// <para>Used to search all publicly accessible and private objects. Users and username need the caller's age to allow friend discovery, and communities to allow communities; otherwise that type is left out, as for a signed-out caller. This is designed to be fast and return quickly as a result it will always return a 200. The client should inspect the response body to determine a success state.</para>
		/// <para>Tags: search.</para>
		/// </remarks>
		public async Task<SearchMatchResponse?> GetSearchAsync(string query, string mode, string types, string? limit = null, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/search", Array.Empty<(string, object?)>(), new (string, object?)[] { ("query", (object?)query), ("mode", (object?)mode), ("types", (object?)types), ("limit", (object?)limit) });
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadSearchMatchResponse(node, path));
		}

		/// <summary>The store front</summary>
		/// <remarks>
		/// <para>Everything the store page shows in one call: the featured hero and the shelves under it. Public.</para>
		/// <para>Tags: store.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<StoreFront?> GetStoreAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/store", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadStoreFront(node, path));
		}

		/// <summary>Store Search</summary>
		/// <remarks>
		/// <para>Used to search all publicly accessible objects. This is designed to be fast and return quickly as a result it will always return a 200. The client should inspect the response body to determine a success state.</para>
		/// <para>Tags: search.</para>
		/// </remarks>
		public async Task<SearchMatchResponse?> GetStoreSearchAsync(string query, string mode, string types, string? limit = null, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/store/search", Array.Empty<(string, object?)>(), new (string, object?)[] { ("query", (object?)query), ("mode", (object?)mode), ("types", (object?)types), ("limit", (object?)limit) });
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadSearchMatchResponse(node, path));
		}

		/// <summary>Get my subscription</summary>
		/// <remarks>
		/// <para>returns the caller's subscription status, access end, the purchaseRevision a new purchase must quote, and any open purchase</para>
		/// <para>Tags: subscriptions.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<SubscriptionState?> GetSubscriptionsMeAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/subscriptions/me", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadSubscriptionState(node, path));
		}

		/// <summary>Reserve a subscription period for Credits</summary>
		/// <remarks>
		/// <para>reserves the next period and authorizes its funding; the client then buys fundingOfferCode in payments if it lacks the Credits, and pays before acceptBefore</para>
		/// <para>Tags: subscriptions.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json. 401 Unauthorized: unauthorized. 409 Conflict: stale_purchase_revision, purchase_in_progress. 500 Internal Server Error: internal_error. 503 Service Unavailable: purchase_unavailable.</para>
		/// </remarks>
		public async Task<Purchase?> PostSubscriptionsMePurchasesAsync(ReservePurchaseRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/subscriptions/me/purchases", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadPurchase(node, path));
		}

		/// <summary>Pay a reserved subscription period with Credits</summary>
		/// <remarks>
		/// <para>sends the one spend of the reservation to payments and returns at once; the outcome arrives from payments. A repeated call sends nothing and returns the current state. After acceptBefore the reservation is cancelled and 409 accept_before_expired is returned.</para>
		/// <para>Tags: subscriptions.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request. 401 Unauthorized: unauthorized. 404 Not Found: resource_not_found. 409 Conflict: accept_before_expired. 500 Internal Server Error: internal_error. 503 Service Unavailable: purchase_unavailable.</para>
		/// </remarks>
		public async Task<Purchase?> PostSubscriptionsMePurchasesPurchaseIntentIdPayAsync(string purchaseIntentId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/subscriptions/me/purchases/{purchase_intent_id}/pay", new (string, object?)[] { ("purchase_intent_id", (object?)purchaseIntentId) }, Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadPurchase(node, path));
		}

		/// <summary>Username Taken</summary>
		/// <remarks>
		/// <para>Used during signup to check if a user name is taken, and at sign-in to check whether the username or email entered belongs to an account. An email matches only an account with a username and password sign-in. Where logins restore a missing account record, a password user left in Cognito without one also matches, so the player can sign in and have it restored.</para>
		/// <para>Tags: search.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 500 Internal Server Error: internal_error. 503 Service Unavailable: internal_error.</para>
		/// </remarks>
		public async Task<SearchMatchResponse?> GetUsernameTakenAsync(string query, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/username-taken", Array.Empty<(string, object?)>(), new (string, object?)[] { ("query", (object?)query) });
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadSearchMatchResponse(node, path));
		}

		/// <summary>Get current users session</summary>
		/// <remarks>
		/// <para>returns the current users session for the frontend</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<CurrentUserSessionResponse?> GetUsersMeAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadCurrentUserSessionResponse(node, path));
		}

		/// <summary>Updates a user</summary>
		/// <remarks>
		/// <para>Updates only the user's display name. The email cannot be changed here, and an email field is ignored.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<CurrentUserSessionResponse?> PatchUsersMeAsync(UpdateUserRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("PATCH", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadCurrentUserSessionResponse(node, path));
		}

		/// <summary>Get the caller's age-gate status</summary>
		/// <remarks>
		/// <para>Returns Haiven's stored age classification plus, when a k-id session or pending consent challenge is linked, live detail fetched from k-id (session-level consent state, challenge url/OTP). lockedFeatures lists the features the age gate refuses the caller now, each with the code a refused request carries, so a client can show a lock before a request is refused. It is empty when nothing is locked and absent when it could not be worked out. Never includes k-id's own permission lists or identifiers.</para>
		/// <para>Tags: age-gate.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<AgeGateStatus?> GetUsersMeAgeGateAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/age-gate", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadAgeGateStatus(node, path));
		}

		/// <summary>Generate a fresh OTP for the caller's pending consent challenge</summary>
		/// <remarks>
		/// <para>Tags: age-gate.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 404 No pending challenge: resource_not_found. 503 k-ID unavailable or not configured: internal_error.</para>
		/// </remarks>
		public async Task<GenerateOTPResponse?> PostUsersMeAgeGateChallengeGenerateOtpAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/age-gate/challenge/generate-otp", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadGenerateOTPResponse(node, path));
		}

		/// <summary>Request a new parental consent after a failed one</summary>
		/// <remarks>
		/// <para>For an account a failed parental consent locked: once the wait shown as consentRetryAt in GET /users/me/age-gate is over, starts a new consent challenge from the stored date of birth and jurisdiction. The lock stays until the new consent passes. While it waits for the parent, the challenge can be sent again with send-email or generate-otp, and another retry answers age_gate_nothing_to_retry. A retry that needs no consent lifts the lock at once.</para>
		/// <para>Tags: age-gate.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 409 Nothing to retry, a retry is already waiting for the parent, the wait is not over, or no stored jurisdiction: age_gate_nothing_to_retry, age_gate_retry_not_yet, age_gate_jurisdiction_unknown. 503 k-ID unavailable or not configured: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<AgeCheckResponse?> PostUsersMeAgeGateChallengeRetryAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/age-gate/challenge/retry", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadAgeCheckResponse(node, path));
		}

		/// <summary>(Re)send the caller's pending consent challenge by email</summary>
		/// <remarks>
		/// <para>Sends or resends the caller's own pending VPC consent challenge to a parent/guardian email. Resolves the challenge server-side from the caller's session -- a request cannot name someone else's challenge.</para>
		/// <para>Tags: age-gate.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 404 No pending challenge: resource_not_found. 503 k-ID unavailable or not configured: internal_error.</para>
		/// </remarks>
		public async Task PostUsersMeAgeGateChallengeSendEmailAsync(SendChallengeEmailRequest? body = null, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/age-gate/challenge/send-email", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Run the age gate for an existing account</summary>
		/// <remarks>
		/// <para>For an account with no age band yet (created before age assurance, or reset by k-ID's Session.Delete): runs the same k-ID age gate signup runs and stores the result the same way, including a parental-consent challenge for a Digital Minor. A date of birth or jurisdiction already stored is reused and may be omitted; a different one is refused.</para>
		/// <para>Tags: age-gate.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, date_of_birth_required, date_of_birth_invalid, jurisdiction_required, jurisdiction_invalid. 401 Unauthorized: unauthorized. 409 Already classified, or conflicts with stored details: age_gate_already_classified, age_gate_details_on_file. 503 k-ID unavailable or not configured: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<AgeCheckResponse?> PostUsersMeAgeGateCheckAsync(AgeCheckRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/age-gate/check", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadAgeCheckResponse(node, path));
		}

		/// <summary>Enable a feature the player may turn on themselves</summary>
		/// <remarks>
		/// <para>Turns on the feature a player_opt_in_required refusal named, at the player's request. k-ID turns it on at once (status unlocked). status none means it is not a feature of the caller's that waits on their own say, including a name that is not a feature at all.</para>
		/// <para>Tags: age-gate.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Malformed body, or k-ID rejected the request: failed_to_decode_json, age_gate_vendor_rejected. 401 Unauthorized: unauthorized. 404 No k-ID session linked: age_gate_no_active_session. 503 k-ID unavailable or not configured: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<AgeGateUpgradeResponse?> PostUsersMeAgeGateEnableFeatureAsync(EnableFeatureRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/age-gate/enable-feature", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadAgeGateUpgradeResponse(node, path));
		}

		/// <summary>Cancel the caller's pending Verified Parent Linking invite</summary>
		/// <remarks>
		/// <para>Tags: age-gate.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 404 No pending invite: resource_not_found. 503 k-ID unavailable or not configured: internal_error.</para>
		/// </remarks>
		public async Task<ParentLinkCancelResponse?> PostUsersMeAgeGateParentLinkCancelAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/age-gate/parent-link/cancel", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadParentLinkCancelResponse(node, path));
		}

		/// <summary>Send a Verified Parent Linking (VPL) invite</summary>
		/// <remarks>
		/// <para>Non-blocking, opt-in: the caller keeps full access while this resolves. Distinct from the VPC consent gate. Requires an active session and that k-id has enabled VPL for this organization.</para>
		/// <para>Tags: age-gate.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 404 No active session: resource_not_found. 503 k-ID unavailable or not configured: internal_error.</para>
		/// </remarks>
		public async Task<ParentLinkInviteResponse?> PostUsersMeAgeGateParentLinkInviteAsync(ParentLinkInviteRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/age-gate/parent-link/invite", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadParentLinkInviteResponse(node, path));
		}

		/// <summary>Get the status of the caller's most recent Verified Parent Linking invite</summary>
		/// <remarks>
		/// <para>Tags: age-gate.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 404 No tracked invite: resource_not_found. 503 k-ID unavailable or not configured: internal_error.</para>
		/// </remarks>
		public async Task<ParentLinkStatus?> GetUsersMeAgeGateParentLinkStatusAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/age-gate/parent-link/status", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadParentLinkStatus(node, path));
		}

		/// <summary>Ask a parent to approve the caller's locked features</summary>
		/// <remarks>
		/// <para>Asks k-ID for a parent's approval of the caller's features that wait on one, and has k-ID email the request to parentEmail. status challenge carries the request's url and one-time password, for a parent who is with the player; none means nothing waits on a parent; unlocked means k-ID turned the features on without asking. The result arrives as agegate.updated with reason permissions_changed. The features are chosen server-side.</para>
		/// <para>Tags: age-gate.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Missing or malformed parentEmail, or k-ID rejected the request: bad_request, failed_to_decode_json, email_invalid, age_gate_vendor_rejected. 401 Unauthorized: unauthorized. 404 No k-ID session linked: age_gate_no_active_session. 503 k-ID unavailable or not configured: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<AgeGateUpgradeResponse?> PostUsersMeAgeGateRequestAccessAsync(RequestAccessRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/age-gate/request-access", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadAgeGateUpgradeResponse(node, path));
		}

		/// <summary>Unlock the caller's features that wait on their own verified age</summary>
		/// <remarks>
		/// <para>Asks k-ID to turn on the caller's features that are locked until the player proves their age. k-ID turns them on at once when the player's age is already proven (status unlocked), or answers with a check to complete at challenge.url (status challenge). status none means k-ID turned nothing on and asked for no check: nothing is waiting on the player's age, or the age the player has already proven is below what the features need, so they stay locked and lockedFeatures still lists them. The features are chosen server-side; the request names none.</para>
		/// <para>Tags: age-gate.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 k-ID rejected the request: age_gate_vendor_rejected. 401 Unauthorized: unauthorized. 404 No k-ID session linked: age_gate_no_active_session. 503 k-ID unavailable or not configured: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<AgeGateUpgradeResponse?> PostUsersMeAgeGateUpgradeAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/age-gate/upgrade", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadAgeGateUpgradeResponse(node, path));
		}

		/// <summary>Perform access age verification</summary>
		/// <remarks>
		/// <para>Runs k-ID's general-purpose verification waterfall for the caller's own account. jurisdiction is always the account's own stored country_code, never accepted from the request.</para>
		/// <para>Tags: age-gate.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 409 No stored jurisdiction on this account: resource_already_exists. 503 k-ID unavailable or not configured: internal_error.</para>
		/// </remarks>
		public async Task<VerificationHandleResponse?> PostUsersMeAgeGateVerificationAccessAgeVerificationAsync(AccessAgeVerificationRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/age-gate/verification/access-age-verification", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadVerificationHandleResponse(node, path));
		}

		/// <summary>Perform an age appeal</summary>
		/// <remarks>
		/// <para>Tags: age-gate.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 409 No stored jurisdiction on this account: resource_already_exists. 503 k-ID unavailable or not configured: internal_error.</para>
		/// </remarks>
		public async Task<VerificationHandleResponse?> PostUsersMeAgeGateVerificationAgeAppealAsync(AgeAppealRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/age-gate/verification/age-appeal", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadVerificationHandleResponse(node, path));
		}

		/// <summary>Perform AgeKey verification</summary>
		/// <remarks>
		/// <para>Tags: age-gate.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 409 No stored jurisdiction on this account: resource_already_exists. 503 k-ID unavailable or not configured: internal_error.</para>
		/// </remarks>
		public async Task<VerificationHandleResponse?> PostUsersMeAgeGateVerificationAgeKeyAsync(AgeKeyVerificationRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/age-gate/verification/age-key", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadVerificationHandleResponse(node, path));
		}

		/// <summary>Perform ConnectID verification</summary>
		/// <remarks>
		/// <para>Only available for Australia -- enforced by k-ID, not by this endpoint.</para>
		/// <para>Tags: age-gate.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 409 No stored jurisdiction on this account: resource_already_exists. 503 k-ID unavailable or not configured: internal_error.</para>
		/// </remarks>
		public async Task<VerificationHandleResponse?> PostUsersMeAgeGateVerificationConnectIdAsync(ConnectIDVerificationRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/age-gate/verification/connect-id", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadVerificationHandleResponse(node, path));
		}

		/// <summary>Perform credit card verification</summary>
		/// <remarks>
		/// <para>Tags: age-gate.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 409 No stored jurisdiction on this account: resource_already_exists. 503 k-ID unavailable or not configured: internal_error.</para>
		/// </remarks>
		public async Task<VerificationHandleResponse?> PostUsersMeAgeGateVerificationCreditCardAsync(CreditCardVerificationRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/age-gate/verification/credit-card", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadVerificationHandleResponse(node, path));
		}

		/// <summary>Perform a custom (k-ID-dashboard-configured) age verification scenario</summary>
		/// <remarks>
		/// <para>Tags: age-gate.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Missing scenarioId: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 409 No stored jurisdiction on this account: resource_already_exists. 503 k-ID unavailable or not configured: internal_error.</para>
		/// </remarks>
		public async Task<VerificationHandleResponse?> PostUsersMeAgeGateVerificationCustomAsync(CustomAgeVerificationRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/age-gate/verification/custom", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadVerificationHandleResponse(node, path));
		}

		/// <summary>Perform facial age estimation</summary>
		/// <remarks>
		/// <para>Tags: age-gate.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 409 No stored jurisdiction on this account: resource_already_exists. 503 k-ID unavailable or not configured: internal_error.</para>
		/// </remarks>
		public async Task<VerificationHandleResponse?> PostUsersMeAgeGateVerificationFacialAgeEstimationAsync(FacialAgeEstimationRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/age-gate/verification/facial-age-estimation", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadVerificationHandleResponse(node, path));
		}

		/// <summary>Perform ID document verification</summary>
		/// <remarks>
		/// <para>Tags: age-gate.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 409 No stored jurisdiction on this account: resource_already_exists. 503 k-ID unavailable or not configured: internal_error.</para>
		/// </remarks>
		public async Task<VerificationHandleResponse?> PostUsersMeAgeGateVerificationIdAsync(IDVerificationRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/age-gate/verification/id", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadVerificationHandleResponse(node, path));
		}

		/// <summary>Appeal the account's stored jurisdiction</summary>
		/// <remarks>
		/// <para>claimedJurisdiction is the one field on this whole surface that legitimately comes from the caller rather than the account's own stored value -- asserting a different jurisdiction is the entire point of an appeal.</para>
		/// <para>Tags: age-gate.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Missing claimedJurisdiction: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 409 No stored jurisdiction on this account: resource_already_exists. 503 k-ID unavailable or not configured: internal_error.</para>
		/// </remarks>
		public async Task<VerificationHandleResponse?> PostUsersMeAgeGateVerificationJurisdictionAppealAsync(JurisdictionAppealRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/age-gate/verification/jurisdiction-appeal", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadVerificationHandleResponse(node, path));
		}

		/// <summary>Perform trusted adult verification</summary>
		/// <remarks>
		/// <para>subjectEmail is required for this endpoint, unlike every sibling verification endpoint.</para>
		/// <para>Tags: age-gate.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Missing subjectEmail: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 409 No stored jurisdiction on this account: resource_already_exists. 503 k-ID unavailable or not configured: internal_error.</para>
		/// </remarks>
		public async Task<VerificationHandleResponse?> PostUsersMeAgeGateVerificationTrustedAdultAsync(TrustedAdultVerificationRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/age-gate/verification/trusted-adult", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadVerificationHandleResponse(node, path));
		}

		/// <summary>Generate the hosted age gate widget URL</summary>
		/// <remarks>
		/// <para>Tags: age-gate.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 409 No stored jurisdiction on this account: resource_already_exists. 503 k-ID unavailable or not configured: internal_error.</para>
		/// </remarks>
		public async Task<WidgetURLResponse?> PostUsersMeAgeGateWidgetsAgeGateAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/age-gate/widgets/age-gate", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadWidgetURLResponse(node, path));
		}

		/// <summary>Generate the hosted data-notices widget URL</summary>
		/// <remarks>
		/// <para>Tags: age-gate.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 409 No stored jurisdiction on this account: resource_already_exists. 503 k-ID unavailable or not configured: internal_error.</para>
		/// </remarks>
		public async Task<WidgetURLResponse?> PostUsersMeAgeGateWidgetsDirectNoticesAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/age-gate/widgets/direct-notices", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadWidgetURLResponse(node, path));
		}

		/// <summary>Generate the hosted end-to-end (age gate + VPC) widget URL</summary>
		/// <remarks>
		/// <para>Tags: age-gate.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 409 No stored jurisdiction on this account: resource_already_exists. 503 k-ID unavailable or not configured: internal_error.</para>
		/// </remarks>
		public async Task<WidgetURLResponse?> PostUsersMeAgeGateWidgetsE2eAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/age-gate/widgets/e2e", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadWidgetURLResponse(node, path));
		}

		/// <summary>Read the caller's latest ban</summary>
		/// <remarks>
		/// <para>Returns the latest ban on the account and its appeal, or a null ban when there is none. A ban in force refuses the session, so a ban read here has ended, or an approved appeal ended it. appealable says whether it can still be appealed, until appealDeadline, with POST /users/me/ban/appeal and the ban's id. appealResolution is approved or rejected once an admin has answered the appeal.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<AccountBanResponse?> GetUsersMeBanAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/ban", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadAccountBanResponse(node, path));
		}

		/// <summary>Appeal the caller's latest ban</summary>
		/// <remarks>
		/// <para>Files the one appeal of the latest ban on the account, once it has ended: while it is in force, the refused sign-in's appealTicket and POST /auth/ban-appeal file it. An admin answers it, and the answer is emailed. banId is the id GET /users/me/ban returned. When it is no longer the latest ban, because a newer one replaced it or a lift left an earlier ban as the latest, it answers ban_changed, and the client reads the ban again before appealing. A missing banId, or a blank message or one over 2,000 characters, answers bad_request. A ban already appealed answers ban_already_appealed, and no ban, or one that can no longer be appealed, answers ban_appeal_closed.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, bad_request. 401 Unauthorized: unauthorized. 409 Conflict: ban_changed, ban_already_appealed, ban_appeal_closed. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task PostUsersMeBanAppealAsync(AccountBanAppealRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/ban/appeal", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>List My blocked users</summary>
		/// <remarks>
		/// <para>Returns the users the calling user has blocked, newest first, with each one's username, display name, profile image and avatar frame.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<List<BlockedUser>?> GetUsersMeBlockAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/block", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => HaivenJsonRead.List<BlockedUser>(node, path, (node, path) => RestJson.ReadBlockedUser(node, path)));
		}

		/// <summary>Block User</summary>
		/// <remarks>
		/// <para>Blocks the user for the calling user</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 404 Not Found: resource_not_found. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<UserBlock?> PostUsersMeBlockUserIdAsync(string userId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/block/{user_id}", new (string, object?)[] { ("user_id", (object?)userId) }, Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadUserBlock(node, path));
		}

		/// <summary>The caller's latest data export</summary>
		/// <remarks>
		/// <para>The account's latest export, from the export button or support, or null when it has none. downloadable is the newest archive that can still be downloaded, the one /download links, or null when there is none: while a newer request is queued, building or failed it is an older export, so show its date. nextAllowedAt is when the 24 hours since the last request from the button end, or null when they have. A request still answers 409 `data_export_pending` while that export is queued or building, which `export` doesn't show when support queued one since.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 403 feature_disabled: data exports are switched off: feature_disabled. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<DataExportStatusResponse?> GetUsersMeDataExportAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/data-export", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadDataExportStatusResponse(node, path));
		}

		/// <summary>Request a copy of the caller's data</summary>
		/// <remarks>
		/// <para>Queues an export of everything the account holds. It is built in the next daily run, at 04:00 UTC, and kept for 7 days. The account is emailed at once that it is coming, and again when it is ready. One export can be requested every 24 hours, counted from the last request: 429 `data_export_too_soon` says when in `nextAllowedAt` and `Retry-After`. Support can queue one sooner. 409 `data_export_pending` while the last one is still being built.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 403 feature_disabled: data exports are switched off: feature_disabled. 409 Conflict: data_export_pending. 429 Too Many Requests: data_export_too_soon, rate_limited. 500 Internal Server Error: internal_error. 503 Service Unavailable: data_export_unavailable.</para>
		/// </remarks>
		public async Task<DataExportStatusResponse?> PostUsersMeDataExportAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/data-export", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadDataExportStatusResponse(node, path));
		}

		/// <summary>Download the caller's newest ready data export</summary>
		/// <remarks>
		/// <para>A link that downloads the ZIP archive of the account's newest ready export for 5 minutes, also while a later request is queued or has failed. Ask again for a new link while the export is ready; downloading doesn't affect when the next export can be requested. 409 `data_export_not_ready` when no export is ready: none was built, or the last one built has expired.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 403 feature_disabled: data exports are switched off: feature_disabled. 409 Conflict: data_export_not_ready. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error. 503 Service Unavailable: data_export_unavailable.</para>
		/// </remarks>
		public async Task<DataExportDownloadResponse?> GetUsersMeDataExportDownloadAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/data-export/download", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadDataExportDownloadResponse(node, path));
		}

		/// <summary>Disable the caller's account</summary>
		/// <remarks>
		/// <para>Disables the account and signs it out everywhere. Signing in before deleteAfter leads to re-enabling it; after deleteAfter its profile is deleted. Financial and safety records are kept, as the Privacy Policy describes. Messages in communities and direct messages stay, shown as from a deleted user, unless they are deleted while the account is active. An account that owns communities directly is refused with 409 account_owns_communities, which lists them: each must be deleted or transferred to another member first. Communities owned through a studio don't count. Each studio the account owns goes to a member who can manage its members, or with no such member is frozen and deleted with the account; GET /users/me/disable/preview says which.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 403 feature_disabled: disabling an account is switched off: feature_disabled. 409 Conflict: account_owns_communities. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<DisableAccountResponse?> PutUsersMeDisableAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/disable", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("PUT", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadDisableAccountResponse(node, path));
		}

		/// <summary>Preview disabling the caller's account</summary>
		/// <remarks>
		/// <para>Says what disabling the account now would do to each studio it owns. A studio goes to newOwner: the member who joined first among those whose roles let them manage members, and whose account is in good standing. When newOwner is null, the studio is frozen until the account is re-enabled, its published games and its communities are archived, and it is deleted with the account. A studio the disable would leave as it is isn't listed. The disable picks the new owner again when it runs.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 403 feature_disabled: disabling an account is switched off: feature_disabled. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<DisablePreviewResponse?> GetUsersMeDisablePreviewAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/disable/preview", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadDisablePreviewResponse(node, path));
		}

		/// <summary>List the emoji I own</summary>
		/// <remarks>
		/// <para>Returns the emoji packs the user owns. Standard emoji are not listed.</para>
		/// <para>Tags: emoji.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<ListResponse?> GetUsersMeEmojiAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/emoji", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadListResponse(node, path));
		}

		/// <summary>Get my entitlements</summary>
		/// <remarks>
		/// <para>Returns the authenticated account's active item, subscription and founder entitlements, read in one statement. Every record carries source: haiven for what Haiven gave the player, game for an item a game defined or lists for access. A web bearer gets the whole account and projectionVersion. A game credential gets Haiven's records and its own game's, never another game's, and no projectionVersion. A credential through the game's Sandbox ID gets item records from the game's sandbox inventory instead: only what that game's Sandbox ID granted, so no Haiven item; subscription and founder records are the player's own. A game's answer carries revision, the first 16 hex characters of the SHA-256 of its records ordered by code, which is also the ETag, with Cache-Control: private, no-cache. A request whose If-None-Match names it answers 304 with no body. snapshot, the signed offline copy of the records, is present while the deployment's offline entitlements snapshot is on. The response never contains payment-provider, billing, ledger, or source-operation identifiers. 401 means the bearer was refused and the player must sign in again; 503 auth_unavailable means the bearer verified but the account could not be read, and the client retries. 429 rate_limited carries Retry-After in seconds.</para>
		/// <para>Tags: users, entitlements.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error. 503 Service Unavailable: auth_unavailable.</para>
		/// </remarks>
		public async Task<AccountEntitlementsResponse?> GetUsersMeEntitlementsAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/entitlements", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadAccountEntitlementsResponse(node, path));
		}

		/// <summary>Feedback for the current user</summary>
		/// <remarks>
		/// <para>Processes feedback from the current user about the Haiven platform. **NOTE:** The total request body can be no larger than 40MB and all screenshots cannot exceed 30MB Feedback with the child_safety category is emailed to the moderation inbox instead of support, or to support when no moderation inbox is set.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task PostUsersMeFeedbackAsync(UserFeedbackRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/feedback", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>The games I follow</summary>
		/// <remarks>
		/// <para>The games the caller follows as store cards, newest follow first.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<AppPage?> GetUsersMeFollowsAsync(long? limit = null, long? offset = null, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/follows", Array.Empty<(string, object?)>(), new (string, object?)[] { ("limit", (object?)limit), ("offset", (object?)offset) });
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadAppPage(node, path));
		}

		/// <summary>List My Friends</summary>
		/// <remarks>
		/// <para>Returns all friends for the current user</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<List<FriendListing>?> GetUsersMeFriendsAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/friends", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => HaivenJsonRead.List<FriendListing>(node, path, (node, path) => RestJson.ReadFriendListing(node, path)));
		}

		/// <summary>List My Friend Requests</summary>
		/// <remarks>
		/// <para>Returns all friend requests targeting the current user</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<List<FriendRequest>?> GetUsersMeFriendsRequestsAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/friends/requests", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => HaivenJsonRead.List<FriendRequest>(node, path, (node, path) => RestJson.ReadFriendRequest(node, path)));
		}

		/// <summary>List Pending Friend Requests</summary>
		/// <remarks>
		/// <para>Returns all pending friend requests the current user has sent to others</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<List<FriendRequest>?> GetUsersMeFriendsRequestsPendingAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/friends/requests/pending", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => HaivenJsonRead.List<FriendRequest>(node, path, (node, path) => RestJson.ReadFriendRequest(node, path)));
		}

		/// <summary>Create Friend Request</summary>
		/// <remarks>
		/// <para>Creates a new friend request for the target user. If the target already has a pending request to the caller it is accepted instead, so the returned status may be `accepted` rather than `pending`. A request the target previously declined may be re-sent once an hour; refusals until then answer 429 with a Retry-After header.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 403 The caller's age does not allow friend requests: age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 404 Not Found: user_not_found. 409 Conflict: resource_already_exists. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<UserRelationship?> PostUsersMeFriendsRequestsUserIdAsync(string userId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/friends/requests/{user_id}", new (string, object?)[] { ("user_id", (object?)userId) }, Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadUserRelationship(node, path));
		}

		/// <summary>Remove Friend</summary>
		/// <remarks>
		/// <para>Removes a users friend using the provided relationship ID. A declined request is not removable — it holds the sender's re-request cooldown — and answers 404 like any relationship that is not the caller's.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 404 Not Found: resource_not_found. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<RemovedFriend?> DeleteUsersMeFriendsRelationshipIdAsync(string relationshipId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/friends/{relationship_id}", new (string, object?)[] { ("relationship_id", (object?)relationshipId) }, Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("DELETE", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadRemovedFriend(node, path));
		}

		/// <summary>Accept Friend Request</summary>
		/// <remarks>
		/// <para>Accepts a friend request from the calling user</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 403 The caller's age does not allow friend requests: age_verification_required, parental_consent_required, child_lite_access_available, own_age_verification_required, player_opt_in_required, jurisdiction_prohibited. 404 No such request, or the sender's age no longer allows it: request_not_found. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error. 503 The age check could not be made: age_assurance_unavailable.</para>
		/// </remarks>
		public async Task<UserRelationship?> PostUsersMeFriendsRelationshipIdRequestsAcceptAsync(string relationshipId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/friends/{relationship_id}/requests/accept", new (string, object?)[] { ("relationship_id", (object?)relationshipId) }, Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadUserRelationship(node, path));
		}

		/// <summary>Decline Friend Request</summary>
		/// <remarks>
		/// <para>Declines a friend request from the calling user</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task PostUsersMeFriendsRelationshipIdRequestsDeclineAsync(string relationshipId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/friends/{relationship_id}/requests/decline", new (string, object?)[] { ("relationship_id", (object?)relationshipId) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Set Friend Settings</summary>
		/// <remarks>
		/// <para>Sets a users friend settings using the provided relationship ID</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 404 Not Found: resource_not_found. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<UserFriendSetting?> PatchUsersMeFriendsRelationshipIdSettingsAsync(string relationshipId, FriendOptions body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/friends/{relationship_id}/settings", new (string, object?)[] { ("relationship_id", (object?)relationshipId) }, Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("PATCH", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadUserFriendSetting(node, path));
		}

		/// <summary>List my connected games</summary>
		/// <remarks>
		/// <para>Deprecated.</para>
		/// <para>Deprecated: a game credential issued now is stateless and has no record, so it is never listed. Lists only credentials issued before then: every live one plus at most 100 issued in the last 30 days, newest first, each with its finite expiresAt. The list empties as those expire; the route goes with them. A game credential cannot call this route.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 403 Forbidden: forbidden. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error. 503 Service Unavailable: internal_error.</para>
		/// </remarks>
		public async Task<GameCredentialsResponse?> GetUsersMeGameCredentialsAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/game-credentials", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadGameCredentialsResponse(node, path));
		}

		/// <summary>Sign out of all games by integration (deprecated)</summary>
		/// <remarks>
		/// <para>Deprecated.</para>
		/// <para>Deprecated, because disconnecting one game now signs out of all of them: use POST /users/me/game-credentials/sign-out. This signs the caller out of all games, as that route does, whichever integration it names.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error. 503 Service Unavailable: internal_error.</para>
		/// </remarks>
		public async Task DeleteUsersMeGameCredentialsAsync(string integrationId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/game-credentials", Array.Empty<(string, object?)>(), new (string, object?)[] { ("integration_id", (object?)integrationId) });
			await transport.SendAsync(new RestRequest("DELETE", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Sign out of all games</summary>
		/// <remarks>
		/// <para>Ends every game credential the caller has been issued so far, on every device, and closes the game sockets they opened. It advances the account's game logout watermark, as website logout does, without ending the web session. A game can get a new credential through the login handoff afterwards. A game credential cannot call this route.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 403 Forbidden: forbidden. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error. 503 Service Unavailable: internal_error.</para>
		/// </remarks>
		public async Task PostUsersMeGameCredentialsSignOutAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/game-credentials/sign-out", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Sign out of all games by a legacy credential (deprecated)</summary>
		/// <remarks>
		/// <para>Deprecated.</para>
		/// <para>Deprecated, because one credential can no longer be revoked alone: use POST /users/me/game-credentials/sign-out. When credential_id is one of the caller's credentials issued before game credentials became stateless, this signs the caller out of all games, as that route does. Any other ID is not found. A game can get a new credential through the login handoff while the caller's web session is active.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 403 Forbidden: forbidden. 404 Not Found: resource_not_found. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error. 503 Service Unavailable: internal_error.</para>
		/// </remarks>
		public async Task DeleteUsersMeGameCredentialsCredentialIdAsync(string credentialId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/game-credentials/{credential_id}", new (string, object?)[] { ("credential_id", (object?)credentialId) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("DELETE", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>My game library</summary>
		/// <remarks>
		/// <para>The games the caller holds, as store cards: every game with a store page that they hold an unrevoked grant for, bought or given. A game with no access items needs no grant, so a free one is not listed. Filters match the catalog's: `tag` may repeat and matches games carrying every tag given. `sort` is `recent` (newest to join the library first, the default) or `name`.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<AppPage?> GetUsersMeGamesAsync(string? q = null, IEnumerable<string>? tag = null, string? platform = null, string? sort = null, long? limit = null, long? offset = null, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/games", Array.Empty<(string, object?)>(), new (string, object?)[] { ("q", (object?)q), ("tag", (object?)tag), ("platform", (object?)platform), ("sort", (object?)sort), ("limit", (object?)limit), ("offset", (object?)offset) });
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadAppPage(node, path));
		}

		/// <summary>Create user image</summary>
		/// <remarks>
		/// <para>Creates a user profile or background image and returns a pre-signed upload URL</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, image_fields_required, invalid_image_type, unsupported_content_type. 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<CreateImageItemResponse?> PostUsersMeImagesAsync(CreateUserImageRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/images", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadCreateImageItemResponse(node, path));
		}

		/// <summary>Mark user image complete</summary>
		/// <remarks>
		/// <para>Marks a user image as successfully uploaded to S3</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 409 Conflict: upload_missing, upload_content_type_mismatch. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<Scanning?> PostUsersMeImagesCompleteAsync(CompleteUserImageRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/images/complete", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadScanning(node, path));
		}

		/// <summary>Clear user image</summary>
		/// <remarks>
		/// <para>Removes the caller's profile or background image, along with an upload of it still in review. A client shows its default avatar for a profile without an image. Clearing an image the user does not have succeeds.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_image_type. 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task DeleteUsersMeImagesImageTypeAsync(string imageType, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/images/{image_type}", new (string, object?)[] { ("image_type", (object?)imageType) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("DELETE", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>User Interests</summary>
		/// <remarks>
		/// <para>Returns the requesting user's tailored-experience interests, defaulting to all false if never set</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<Interests?> GetUsersMeInterestsAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/interests", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadInterests(node, path));
		}

		/// <summary>Update user Interests</summary>
		/// <remarks>
		/// <para>Replaces the requesting user's tailored-experience interests</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<Interests?> PatchUsersMeInterestsAsync(Interests body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/interests", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("PATCH", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadInterests(node, path));
		}

		/// <summary>Get my inventory</summary>
		/// <remarks>
		/// <para>Returns the items the authenticated account holds, read in one statement: each durable item once with quantity 1, and each consumable whose balance is above zero. Every record carries source: haiven for what Haiven gave the player, game for an item a game defined or lists for access. A web bearer gets every item with its kind. For a game item, appId identifies the game that defined it or, if none did, a game that lists it for access. gameId is a deprecated alias of that appId and carries the same number, served through the v0.1.0 SDK general release after the 0.1.0-preview line. Retirement can be tested in the v0.2.0 previews after consumer migration and contract compatibility checks. A game credential gets Haiven's items and its own game's items, with consumeAccess on each consumable, and neither id. A credential through the game's Sandbox ID gets the game's sandbox inventory instead: only what that game's Sandbox ID granted, kept apart from the player's live items on every deployment, so no Haiven item. A game's answer carries revision, the first 16 hex characters of the SHA-256 of its records ordered by ref, which is also the ETag, with Cache-Control: private, no-cache. A request whose If-None-Match names it answers 304 with no body. snapshot, the signed offline copy of the records, is present while the deployment's offline inventory snapshot is on. 401 means the bearer was refused and the player must sign in again; 503 auth_unavailable means the bearer verified but the account could not be read, and the client retries. 429 rate_limited carries Retry-After in seconds.</para>
		/// <para>Tags: users, inventory.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error. 503 Service Unavailable: auth_unavailable.</para>
		/// </remarks>
		public async Task<InventoryResponse?> GetUsersMeInventoryAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/inventory", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadInventoryResponse(node, path));
		}

		/// <summary>Get User Invites</summary>
		/// <remarks>
		/// <para>Returns all active invites targeted at the current user</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<List<InviteResponse>?> GetUsersMeInvitesAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/invites", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => HaivenJsonRead.List<InviteResponse>(node, path, (node, path) => RestJson.ReadInviteResponse(node, path)));
		}

		/// <summary>Update Marketing Opt In</summary>
		/// <remarks>
		/// <para>Updates the authenticated user's marketing opt-in preference.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task PutUsersMeMarketingOptInAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/marketing-opt-in", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("PUT", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Change current user password</summary>
		/// <remarks>
		/// <para>Allows current user only to change their password. Every other session the user has is ended; the one making the request stays signed in. Every game the account has connected is signed out.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: invalid_json, previous_password_required, new_password_required, passwords_match. 401 Unauthorized: unauthorized. 429 Too Many Requests: rate_limited. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task PostUsersMePasswordAsync(ChangePasswordRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/password", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Get My Presence</summary>
		/// <remarks>
		/// <para>Returns the current users unmasked presence and status</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<PresenceMessage?> GetUsersMePresenceAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/presence", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadPresenceMessage(node, path));
		}

		/// <summary>Set User Presence</summary>
		/// <remarks>
		/// <para>Sets the current users presence</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<Availability?> PostUsersMePresenceAvailabilityAsync(Availability body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/presence/availability", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadAvailability(node, path));
		}

		/// <summary>Clear User Presence</summary>
		/// <remarks>
		/// <para>Clears the current users presence</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task PostUsersMePresenceAvailabilityClearAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/presence/availability/clear", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Set User Status</summary>
		/// <remarks>
		/// <para>Sets the current users status</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 403 Forbidden: emoji_not_owned. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<Status?> PostUsersMePresenceStatusAsync(SetStatusRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/presence/status", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadStatus(node, path));
		}

		/// <summary>Clear User Status</summary>
		/// <remarks>
		/// <para>Clears the current users status</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task PostUsersMePresenceStatusClearAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/presence/status/clear", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Users Profile</summary>
		/// <remarks>
		/// <para>Returns the current users profile</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<UserProfileResponse?> GetUsersMeProfileAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/profile", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadUserProfileResponse(node, path));
		}

		/// <summary>Update users profile</summary>
		/// <remarks>
		/// <para>Updates the current users profile. An absent field is left alone; an empty bio or headline clears it. Avatar frames are selected after server-side ownership validation.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, bio_too_long, headline_too_long, invalid_visibility, avatar_frame_invalid. 401 Unauthorized: unauthorized. 403 Avatar frame is not owned: avatar_frame_not_owned. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<UpdateUserProfileResponse?> PatchUsersMeProfileAsync(UpdateUserProfileRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/profile", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("PATCH", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadUpdateUserProfileResponse(node, path));
		}

		/// <summary>Get user referral</summary>
		/// <remarks>
		/// <para>Returns the current users referral code. If the user doesn't already have a referral code one will be created and returned.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<ReferralResponse?> GetUsersMeReferralsAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/referrals", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadReferralResponse(node, path));
		}

		/// <summary>List My blocked users</summary>
		/// <remarks>
		/// <para>Reports the user for the calling user Only the calling user can be provided as the reporter if another userID is provided the API will override it.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, report_reason_invalid, report_self_forbidden, report_limit_reached. 404 Not Found: resource_not_found. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task PostUsersMeReportAsync(ReportRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/report", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Claim a subscriber reward</summary>
		/// <remarks>
		/// <para>Records the authenticated player's claim of one reward of one game against their current paid subscription period, as client_reported. A reward is claimed once per player, game and period. A claim has no effect on the refund of the purchase that paid for the period: a refund reverses only what that purchase granted, and a claimed reward stays with the player. A registered sandbox keeps claims apart from live rewards. An eligible member of the owning studio can claim the sandbox reward once until the reward is removed, independently of live claims and subscription periods. Retrying with the same claimId returns the recorded claim with 200; the same claimId for a different claim is reward_claim_conflict. A new sandbox claim returns 503 until every serving task can read both claim tables. A sandbox claim already recorded is returned. Once the studio has defined any reward for the integration in the Studio Dashboard, rewardRef must name one of its active rewards, or the claim is a 400; an integration without defined rewards accepts any rewardRef.</para>
		/// <para>Tags: users, rewards.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 A malformed claim, an unknown integrationId, or a rewardRef that is not an active reward of the integration: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 403 reward_not_eligible: forbidden. 409 reward_already_claimed or reward_claim_conflict: resource_already_exists. 500 Internal Server Error: internal_error. 503 internal_error: internal_error.</para>
		/// </remarks>
		public async Task<RewardClaimResponse?> PostUsersMeRewardsClaimsAsync(ClaimRewardRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/rewards/claims", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadRewardClaimResponse(node, path));
		}

		/// <summary>Get my subscriber-reward eligibility</summary>
		/// <remarks>
		/// <para>Returns whether the authenticated account may receive subscriber rewards, and the statuses games may see, read from the same versioned entitlement projection as GET /users/me/entitlements. A status such as founder does not make an account eligible; statuses report it separately. statuses[].code is an open vocabulary: a client keeps working when a code it does not know appears. A game branches on eligible or basis, never on a subscription product code. The route is on the game credential route list: it takes a game credential, and a web bearer only where the deployment allows one on game routes (development and sandbox); elsewhere a web bearer answers 403 forbidden. projectionVersion is left out of the answer to a game credential. To a game credential of a registered sandbox environment the answer has sandbox true, and a player outside the game's studio is not eligible.</para>
		/// <para>Tags: users, rewards.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 403 Forbidden: forbidden. 500 Internal Server Error: internal_error. 503 Service Unavailable: auth_unavailable.</para>
		/// </remarks>
		public async Task<RewardEligibilityResponse?> GetUsersMeRewardsEligibilityAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/rewards/eligibility", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadRewardEligibilityResponse(node, path));
		}

		/// <summary>List active sessions</summary>
		/// <remarks>
		/// <para>Lists the caller's active sessions, newest first, with the device and address each was opened from. Sessions opened before session tracking existed appear once they next refresh.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<ListSessionsResponse?> GetUsersMeSessionsAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/sessions", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadListSessionsResponse(node, path));
		}

		/// <summary>End all sessions</summary>
		/// <remarks>
		/// <para>Ends every session the caller has, including the one making the request. The caller's refresh cookie is cleared with them.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task DeleteUsersMeSessionsAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/sessions", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("DELETE", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>End one session</summary>
		/// <remarks>
		/// <para>Ends a single session by id, revoking its refresh token, and signs the account out of every game it has connected so far. A session id that is not the caller's reports as not found. Ending the session the request was made from also clears the caller's refresh cookie.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 404 Not Found: resource_not_found. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task DeleteUsersMeSessionsSessionIdAsync(string sessionId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/sessions/{session_id}", new (string, object?)[] { ("session_id", (object?)sessionId) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("DELETE", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>User Settings</summary>
		/// <remarks>
		/// <para>Returns the requesting users settings</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<UserSettingsData?> GetUsersMeSettingsAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/settings", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadUserSettingsData(node, path));
		}

		/// <summary>Update user Settings</summary>
		/// <remarks>
		/// <para>Update the current users settings NOTE: till settings are implemented fully this just returns status ok</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task PatchUsersMeSettingsAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/settings", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("PATCH", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>List the caller's sign-in methods</summary>
		/// <remarks>
		/// <para>Whether the account has a username and password sign-in, and the Google and Apple identities linked to it with the email each provider gave, oldest first.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error. 503 Service Unavailable: auth_unavailable.</para>
		/// </remarks>
		public async Task<SignInMethodsResponse?> GetUsersMeSignInMethodsAsync(CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/sign-in-methods", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadSignInMethodsResponse(node, path));
		}

		/// <summary>Add a password sign-in</summary>
		/// <remarks>
		/// <para>Gives an account that signs in only with SSO a username and password sign-in, under its existing Haiven username. The email is the account's own, or a different address verified first with validate-email and confirm, which then becomes the account's. An account that already has a password answers password_already_set.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: failed_to_decode_json, email_required, email_invalid, password_required, password_invalid. 401 Unauthorized: unauthorized. 403 Forbidden: email_not_verified. 409 Conflict: password_already_set, email_exists. 500 Internal Server Error: internal_error. 503 Service Unavailable: auth_unavailable.</para>
		/// </remarks>
		public async Task PostUsersMeSignInMethodsPasswordAsync(SetUpPasswordRequest body, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/sign-in-methods/password", Array.Empty<(string, object?)>(), Array.Empty<(string, object?)>());
			var requestBody = body is null ? null : Serialize(writer => { RestJson.Write(writer, body); });
			await transport.SendAsync(new RestRequest("POST", requestPath, requestBody, requestBody is null ? null : "application/json"), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Begin linking an SSO provider</summary>
		/// <remarks>
		/// <para>Starts Cognito federation for the named provider (google or apple) to link it to the caller's account, and returns the URL to send the browser to. The response sets the federation_state cookie the callback checks, so it must be requested from the browser that follows the URL. Open the popup the flow runs in before calling this, or the browser blocks it. The callback links the identity whatever its email, sends the outcome to the account's sockets as account.identity.linked or account.identity.link.failed (with the error code, such as identity_already_linked), and redirects the popup to the completion URL with link=&lt;provider&gt; either way. An account that already has an identity from the provider answers provider_already_linked here.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: federation_provider_invalid. 401 Unauthorized: unauthorized. 409 Conflict: provider_already_linked. 500 Internal Server Error: internal_error. 503 Service Unavailable: federation_unavailable.</para>
		/// </remarks>
		public async Task<StartFederatedLinkResponse?> PostUsersMeSignInMethodsSsoProviderAsync(string provider, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/sign-in-methods/sso/{provider}", new (string, object?)[] { ("provider", (object?)provider) }, Array.Empty<(string, object?)>());
			var responseText = await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadStartFederatedLinkResponse(node, path));
		}

		/// <summary>Unlink an SSO provider</summary>
		/// <remarks>
		/// <para>Removes the caller's Google or Apple identity. It deletes the identity's Cognito user, which ends every session signed in through it, including the caller's own if they signed in with this provider. An account without a password must keep at least one identity, so removing the last one answers last_sign_in_method; an account with no identity from the provider answers resource_not_found.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: federation_provider_invalid. 401 Unauthorized: unauthorized. 404 Not Found: resource_not_found. 409 Conflict: last_sign_in_method. 500 Internal Server Error: internal_error. 503 Service Unavailable: auth_unavailable.</para>
		/// </remarks>
		public async Task DeleteUsersMeSignInMethodsSsoProviderAsync(string provider, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/sign-in-methods/sso/{provider}", new (string, object?)[] { ("provider", (object?)provider) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("DELETE", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>Unblock User</summary>
		/// <remarks>
		/// <para>Unblocks the user for the calling user</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task PostUsersMeUnblockUserIdAsync(string userId, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/unblock/{user_id}", new (string, object?)[] { ("user_id", (object?)userId) }, Array.Empty<(string, object?)>());
			await transport.SendAsync(new RestRequest("POST", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}

		/// <summary>My wishlist</summary>
		/// <remarks>
		/// <para>The caller's wishlist as store cards, newest addition first.</para>
		/// <para>Tags: users.</para>
		/// <para>Error codes (open: an unlisted code is still possible): 400 Bad Request: bad_request, failed_to_decode_json. 401 Unauthorized: unauthorized. 500 Internal Server Error: internal_error.</para>
		/// </remarks>
		public async Task<AppPage?> GetUsersMeWishlistAsync(long? limit = null, long? offset = null, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/users/me/wishlist", Array.Empty<(string, object?)>(), new (string, object?)[] { ("limit", (object?)limit), ("offset", (object?)offset) });
			var responseText = await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
			return Read(responseText, (node, path) => RestJson.ReadAppPage(node, path));
		}

		/// <summary>Establish WebSocket Connection</summary>
		/// <remarks>
		/// <para>Upgrade the connection to a WebSocket hub. Clients should connect using `wss://haiven.gg/v0/ws` and a documented surface-major subprotocol. A page on another origin also sends `integration_id`, the public launch integration id whose stored web origins include that page. Same-host and empty Origin need no integration id. Listed origins are exact; a wildcard is ignored.</para>
		/// <para>Tags: websocket.</para>
		/// </remarks>
		public async Task GetWsAsync(string? integrationId = null, CancellationToken cancellationToken = default)
		{
			var requestPath = RestPath.Build("/ws", Array.Empty<(string, object?)>(), new (string, object?)[] { ("integration_id", (object?)integrationId) });
			await transport.SendAsync(new RestRequest("GET", requestPath, null, null), cancellationToken).ConfigureAwait(false);
		}
	}
}
