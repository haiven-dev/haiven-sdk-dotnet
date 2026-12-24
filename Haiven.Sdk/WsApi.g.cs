// Generated from the public Haiven gaming WebSocket API v0 AsyncAPI
// description. Do not edit by hand.

#nullable enable

using System;
using System.Collections.Generic;
using Haiven.Sdk.Json;

namespace Haiven.Sdk
{
	/// <summary>Every wire type the generated surface names. The set stays open: see WsEventRouter.Dispatch.</summary>
	public static class WsTypes
	{
		/// <summary><c>account.identity.link.failed</c>: a server event.</summary>
		public const string AccountIdentityLinkFailed = "account.identity.link.failed";
		/// <summary><c>account.identity.linked</c>: a server event.</summary>
		public const string AccountIdentityLinked = "account.identity.linked";
		/// <summary><c>agegate.updated</c>: a server event.</summary>
		public const string AgegateUpdated = "agegate.updated";
		/// <summary><c>chat.channel</c>: a server event.</summary>
		public const string ChatChannel = "chat.channel";
		/// <summary><c>chat.channel.active</c>: a client request.</summary>
		public const string ChatChannelActive = "chat.channel.active";
		/// <summary><c>chat.channel.deleted</c>: a server event.</summary>
		public const string ChatChannelDeleted = "chat.channel.deleted";
		/// <summary><c>chat.channel.removed</c>: a server event.</summary>
		public const string ChatChannelRemoved = "chat.channel.removed";
		/// <summary><c>chat.channel.updated</c>: a server event.</summary>
		public const string ChatChannelUpdated = "chat.channel.updated";
		/// <summary><c>chat.community.deleted</c>: a server event.</summary>
		public const string ChatCommunityDeleted = "chat.community.deleted";
		/// <summary><c>chat.community.member.joined</c>: a server event.</summary>
		public const string ChatCommunityMemberJoined = "chat.community.member.joined";
		/// <summary><c>chat.community.member.left</c>: a server event.</summary>
		public const string ChatCommunityMemberLeft = "chat.community.member.left";
		/// <summary><c>chat.community.updated</c>: a server event.</summary>
		public const string ChatCommunityUpdated = "chat.community.updated";
		/// <summary><c>chat.dm.left</c>: a server event.</summary>
		public const string ChatDmLeft = "chat.dm.left";
		/// <summary><c>chat.dm.new</c>: a server event.</summary>
		public const string ChatDmNew = "chat.dm.new";
		/// <summary><c>chat.edit</c>: a client request, the reply to a request.</summary>
		public const string ChatEdit = "chat.edit";
		/// <summary><c>chat.message</c>: a server event.</summary>
		public const string ChatMessage = "chat.message";
		/// <summary><c>chat.message.deleted</c>: a server event.</summary>
		public const string ChatMessageDeleted = "chat.message.deleted";
		/// <summary><c>chat.message.moderated</c>: a server event.</summary>
		public const string ChatMessageModerated = "chat.message.moderated";
		/// <summary><c>chat.message.reaction</c>: a server event.</summary>
		public const string ChatMessageReaction = "chat.message.reaction";
		/// <summary><c>chat.message.updated</c>: a server event.</summary>
		public const string ChatMessageUpdated = "chat.message.updated";
		/// <summary><c>chat.send</c>: a client request, the reply to a request.</summary>
		public const string ChatSend = "chat.send";
		/// <summary><c>chat.typing</c>: a client request, a server event.</summary>
		public const string ChatTyping = "chat.typing";
		/// <summary><c>entitlements.updated</c>: a server event.</summary>
		public const string EntitlementsUpdated = "entitlements.updated";
		/// <summary><c>friends.removed</c>: a server event.</summary>
		public const string FriendsRemoved = "friends.removed";
		/// <summary><c>friends.request.accepted</c>: a server event.</summary>
		public const string FriendsRequestAccepted = "friends.request.accepted";
		/// <summary><c>friends.request.new</c>: a server event.</summary>
		public const string FriendsRequestNew = "friends.request.new";
		/// <summary><c>motd</c>: a server event.</summary>
		public const string Motd = "motd";
		/// <summary><c>notifications.delete</c>: a server event.</summary>
		public const string NotificationsDelete = "notifications.delete";
		/// <summary><c>notifications.get</c>: a client request, the reply to a request.</summary>
		public const string NotificationsGet = "notifications.get";
		/// <summary><c>notifications.list</c>: a client request, the reply to a request.</summary>
		public const string NotificationsList = "notifications.list";
		/// <summary><c>notifications.list.unread</c>: a client request, the reply to a request.</summary>
		public const string NotificationsListUnread = "notifications.list.unread";
		/// <summary><c>notifications.new</c>: a server event.</summary>
		public const string NotificationsNew = "notifications.new";
		/// <summary><c>notifications.read</c>: a client request, the reply to a request.</summary>
		public const string NotificationsRead = "notifications.read";
		/// <summary><c>notifications.update</c>: a client request, the reply to a request.</summary>
		public const string NotificationsUpdate = "notifications.update";
		/// <summary><c>p2p.ice.servers</c>: a client request, the reply to a request.</summary>
		public const string P2pIceServers = "p2p.ice.servers";
		/// <summary><c>p2p.signal</c>: a client request, the reply to a request.</summary>
		public const string P2pSignal = "p2p.signal";
		/// <summary><c>p2p.signal.ack</c>: a client request, the reply to a request, a server event.</summary>
		public const string P2pSignalAck = "p2p.signal.ack";
		/// <summary><c>p2p.signal.received</c>: a server event.</summary>
		public const string P2pSignalReceived = "p2p.signal.received";
		/// <summary><c>ping</c>: a client request.</summary>
		public const string Ping = "ping";
		/// <summary><c>pong</c>: the reply to a request.</summary>
		public const string Pong = "pong";
		/// <summary><c>presence.updated</c>: a server event.</summary>
		public const string PresenceUpdated = "presence.updated";
		/// <summary><c>session.chat.declared</c>: a server event.</summary>
		public const string SessionChatDeclared = "session.chat.declared";
		/// <summary><c>session.closed</c>: a server event.</summary>
		public const string SessionClosed = "session.closed";
		/// <summary><c>session.member.joined</c>: a server event.</summary>
		public const string SessionMemberJoined = "session.member.joined";
		/// <summary><c>session.member.left</c>: a server event.</summary>
		public const string SessionMemberLeft = "session.member.left";
		/// <summary><c>session.peer.connected</c>: a client request, the reply to a request.</summary>
		public const string SessionPeerConnected = "session.peer.connected";
		/// <summary><c>session.resume</c>: a client request, the reply to a request.</summary>
		public const string SessionResume = "session.resume";
		/// <summary><c>session.updated</c>: a server event.</summary>
		public const string SessionUpdated = "session.updated";
	}

	/// <summary>
	/// Typed requests layered over the hand-written session. Each method returns the
	/// frame it queued, whose RequestId the reply echoes.
	/// </summary>
	public sealed class WsApi
	{
		private readonly Func<string, object?, ClientFrame> send;

		public WsApi(Func<string, object?, ClientFrame> send)
		{
			this.send = send ?? throw new ArgumentNullException(nameof(send));
		}

		public WsApi(HaivenSessionCore session)
			: this((session ?? throw new ArgumentNullException(nameof(session))).Send)
		{
		}

		/// <summary>
		/// Decodes a reply or event payload as any generated contract type, a list of one,
		/// a scalar, or <see cref="IHaivenJsonNode"/>; default when the frame carries none.
		/// Other types go to the configured codec, which only the reflective adapter
		/// (Haiven.Sdk.SystemTextJson) can satisfy. Prefer the typed <c>Decode...Reply</c>
		/// methods: they name their reader.
		/// </summary>
		public static T? Decode<T>(ServerFrame frame)
		{
			if (frame is null) throw new ArgumentNullException(nameof(frame));
			if (frame.Payload is null || frame.Payload.Kind == HaivenJsonKind.Null) return default;
			return (T)HaivenJsonRead.Known(typeof(T), frame.Payload, "payload", frame.Codec)!;
		}

		/// <summary>Decodes a payload with a generated reader; default when the frame carries none.</summary>
		public static T? Decode<T>(ServerFrame frame, Func<IHaivenJsonNode, string, T> read)
		{
			if (frame is null) throw new ArgumentNullException(nameof(frame));
			if (read is null) throw new ArgumentNullException(nameof(read));
			if (frame.Payload is null || frame.Payload.Kind == HaivenJsonKind.Null) return default;
			return read(frame.Payload, "payload");
		}

		/// <summary>Sends <c>chat.channel.active</c>. Answered only when refused, with an error code.</summary>
		/// <remarks>
		/// <para>Schema: chat-active-channel/v0</para>
		/// <para>Error codes (open: an unlisted code is still possible): age_assurance_unavailable, age_verification_required, child_lite_access_available, forbidden, internal_error, invalid_payload, jurisdiction_prohibited, not_channel_member, own_age_verification_required, parental_consent_required, player_opt_in_required.</para>
		/// </remarks>
		public ClientFrame ChatChannelActive(string payload) =>
			send(WsTypes.ChatChannelActive, payload ?? throw new ArgumentNullException(nameof(payload)));

		/// <summary>Sends <c>chat.edit</c>. Answered by <c>chat.edit</c> (V0.ChatMessageSubmission), or refused with an error code. Fans out <c>chat.message.updated</c>.</summary>
		/// <remarks>
		/// <para>Schema: chat-edit-request/v0</para>
		/// <para>Error codes (open: an unlisted code is still possible): age_assurance_unavailable, age_verification_required, child_lite_access_available, emoji_not_owned, forbidden, internal_error, invalid_emoji, invalid_payload, jurisdiction_prohibited, message_not_found, own_age_verification_required, parental_consent_required, player_opt_in_required.</para>
		/// </remarks>
		public ClientFrame ChatEdit(Haiven.Sdk.Contracts.V0.ChatEditRequest payload) =>
			send(WsTypes.ChatEdit, payload ?? throw new ArgumentNullException(nameof(payload)));

		/// <summary>The payload of a successful <c>chat.edit</c> reply.</summary>
		public static Haiven.Sdk.Contracts.V0.ChatMessageSubmission? DecodeChatEditReply(ServerFrame frame) => Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadChatMessageSubmission);

		/// <summary>Sends <c>chat.send</c>. Answered by <c>chat.send</c> (V0.ChatMessageSubmission), or refused with an error code. Fans out <c>chat.message</c>.</summary>
		/// <remarks>
		/// <para>Schema: chat-send-request/v0</para>
		/// <para>Error codes (open: an unlisted code is still possible): age_assurance_unavailable, age_verification_required, child_lite_access_available, client_message_id_conflict, client_message_id_invalid, content_required, content_too_long, emoji_not_owned, forbidden, internal_error, invalid_channel_id, invalid_emoji, invalid_parent_message_id, invalid_payload, jurisdiction_prohibited, not_channel_member, own_age_verification_required, parental_consent_required, player_opt_in_required.</para>
		/// </remarks>
		public ClientFrame ChatSend(Haiven.Sdk.Contracts.V0.ChatSendRequest payload) =>
			send(WsTypes.ChatSend, payload ?? throw new ArgumentNullException(nameof(payload)));

		/// <summary>The payload of a successful <c>chat.send</c> reply.</summary>
		public static Haiven.Sdk.Contracts.V0.ChatMessageSubmission? DecodeChatSendReply(ServerFrame frame) => Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadChatMessageSubmission);

		/// <summary>Sends <c>chat.typing</c>. Answered only when refused, with an error code. Fans out <c>chat.typing</c>.</summary>
		/// <remarks>
		/// <para>Schema: chat-typing/v0</para>
		/// <para>Error codes (open: an unlisted code is still possible): age_assurance_unavailable, age_verification_required, child_lite_access_available, forbidden, internal_error, invalid_payload, jurisdiction_prohibited, not_channel_member, own_age_verification_required, parental_consent_required, player_opt_in_required.</para>
		/// </remarks>
		public ClientFrame ChatTyping(Haiven.Sdk.Contracts.V0.ChatTyping payload) =>
			send(WsTypes.ChatTyping, payload ?? throw new ArgumentNullException(nameof(payload)));

		/// <summary>Sends <c>notifications.get</c>. Answered by <c>notifications.get</c> (V0.Notification), or refused with an error code.</summary>
		/// <remarks>
		/// <para>Schema: notification-get-request/v0</para>
		/// <para>Error codes (open: an unlisted code is still possible): db_failed, internal_error, invalid_payload.</para>
		/// </remarks>
		public ClientFrame NotificationsGet(Haiven.Sdk.Contracts.V0.NotificationGetRequest payload) =>
			send(WsTypes.NotificationsGet, payload ?? throw new ArgumentNullException(nameof(payload)));

		/// <summary>The payload of a successful <c>notifications.get</c> reply.</summary>
		public static Haiven.Sdk.Contracts.V0.Notification? DecodeNotificationsGetReply(ServerFrame frame) => Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadNotification);

		/// <summary>Sends <c>notifications.list</c>. Answered by <c>notifications.list</c> (V0.NotificationList), or refused with an error code.</summary>
		/// <remarks>
		/// <para>Error codes (open: an unlisted code is still possible): db_failed, internal_error, invalid_payload.</para>
		/// </remarks>
		public ClientFrame NotificationsList() => send(WsTypes.NotificationsList, null);

		/// <summary>The payload of a successful <c>notifications.list</c> reply.</summary>
		public static System.Collections.Generic.List<Haiven.Sdk.Contracts.V0.NotificationListItem>? DecodeNotificationsListReply(ServerFrame frame) => Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadNotificationList);

		/// <summary>Sends <c>notifications.list.unread</c>. Answered by <c>notifications.list.unread</c> (V0.NotificationList), or refused with an error code.</summary>
		/// <remarks>
		/// <para>Error codes (open: an unlisted code is still possible): db_failed, internal_error, invalid_payload.</para>
		/// </remarks>
		public ClientFrame NotificationsListUnread() => send(WsTypes.NotificationsListUnread, null);

		/// <summary>The payload of a successful <c>notifications.list.unread</c> reply.</summary>
		public static System.Collections.Generic.List<Haiven.Sdk.Contracts.V0.NotificationListItem>? DecodeNotificationsListUnreadReply(ServerFrame frame) => Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadNotificationList);

		/// <summary>Sends <c>notifications.read</c>. Answered by <c>notifications.read</c>, or refused with an error code.</summary>
		/// <remarks>
		/// <para>Schema: notification-read-request/v0</para>
		/// <para>Error codes (open: an unlisted code is still possible): db_failed, internal_error, invalid_payload.</para>
		/// </remarks>
		public ClientFrame NotificationsRead(Haiven.Sdk.Contracts.V0.NotificationReadRequest payload) =>
			send(WsTypes.NotificationsRead, payload ?? throw new ArgumentNullException(nameof(payload)));

		/// <summary>Sends <c>notifications.update</c>. Answered by <c>notifications.update</c> (V0.Notification), or refused with an error code.</summary>
		/// <remarks>
		/// <para>Schema: notification-update-request/v0</para>
		/// <para>Error codes (open: an unlisted code is still possible): db_failed, internal_error, invalid_payload.</para>
		/// </remarks>
		public ClientFrame NotificationsUpdate(Haiven.Sdk.Contracts.V0.NotificationUpdateRequest payload) =>
			send(WsTypes.NotificationsUpdate, payload ?? throw new ArgumentNullException(nameof(payload)));

		/// <summary>The payload of a successful <c>notifications.update</c> reply.</summary>
		public static Haiven.Sdk.Contracts.V0.Notification? DecodeNotificationsUpdateReply(ServerFrame frame) => Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadNotification);

		/// <summary>Sends <c>p2p.ice.servers</c>. Answered by <c>p2p.ice.servers</c> (V0.P2pIceServersReply), or refused with an error code.</summary>
		/// <remarks>
		/// <para>Error codes (open: an unlisted code is still possible): internal_error, rate_limited, relay_unavailable, session_not_found.</para>
		/// </remarks>
		public ClientFrame P2pIceServers() => send(WsTypes.P2pIceServers, null);

		/// <summary>The payload of a successful <c>p2p.ice.servers</c> reply.</summary>
		public static Haiven.Sdk.Contracts.V0.P2pIceServersReply? DecodeP2pIceServersReply(ServerFrame frame) => Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadP2pIceServersReply);

		/// <summary>Sends <c>p2p.signal</c>. Answered by <c>p2p.signal</c>, or refused with an error code.</summary>
		/// <remarks>
		/// <para>Schema: p2p-signal/v0</para>
		/// <para>Error codes (open: an unlisted code is still possible): internal_error, invalid_payload, peer_not_in_session, rate_limited, session_not_found.</para>
		/// </remarks>
		public ClientFrame P2pSignal(Haiven.Sdk.Contracts.V0.P2pSignal payload) =>
			send(WsTypes.P2pSignal, payload ?? throw new ArgumentNullException(nameof(payload)));

		/// <summary>Sends <c>p2p.signal.ack</c>. Answered by <c>p2p.signal.ack</c>, or refused with an error code. Fans out <c>p2p.signal.ack</c>.</summary>
		/// <remarks>
		/// <para>Schema: p2p-signal-ack/v0</para>
		/// <para>Error codes (open: an unlisted code is still possible): internal_error, invalid_payload, peer_not_in_session, rate_limited, session_not_found.</para>
		/// </remarks>
		public ClientFrame P2pSignalAck(Haiven.Sdk.Contracts.V0.P2pSignalAck payload) =>
			send(WsTypes.P2pSignalAck, payload ?? throw new ArgumentNullException(nameof(payload)));

		/// <summary>Sends <c>session.peer.connected</c>. Answered by <c>session.peer.connected</c>, or refused with an error code.</summary>
		/// <remarks>
		/// <para>Schema: session-peer-connected/v0</para>
		/// <para>Error codes (open: an unlisted code is still possible): internal_error, invalid_payload, rate_limited, session_not_found.</para>
		/// </remarks>
		public ClientFrame SessionPeerConnected(Haiven.Sdk.Contracts.V0.SessionPeerConnected payload) =>
			send(WsTypes.SessionPeerConnected, payload ?? throw new ArgumentNullException(nameof(payload)));

		/// <summary>Sends <c>session.resume</c>. Answered by <c>session.resume</c> (V0.SessionResumeReply), or refused with an error code.</summary>
		/// <remarks>
		/// <para>Schema: session-resume-request/v0</para>
		/// <para>Error codes (open: an unlisted code is still possible): internal_error, invalid_payload, rate_limited, session_not_found.</para>
		/// </remarks>
		public ClientFrame SessionResume(Haiven.Sdk.Contracts.V0.SessionResumeRequest payload) =>
			send(WsTypes.SessionResume, payload ?? throw new ArgumentNullException(nameof(payload)));

		/// <summary>The payload of a successful <c>session.resume</c> reply.</summary>
		public static Haiven.Sdk.Contracts.V0.SessionResumeReply? DecodeSessionResumeReply(ServerFrame frame) => Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadSessionResumeReply);

		/// <summary>Sends <c>ping</c>. Answered by <c>pong</c>, or refused with an error code.</summary>
		/// <remarks>
		/// <para>Error codes (open: an unlisted code is still possible): rate_limited.</para>
		/// </remarks>
		public ClientFrame TransportPing() => send(WsTypes.Ping, null);
	}

	/// <summary>
	/// Routes server events to handlers by wire type. The type set is open: Dispatch
	/// returns false for an event registered after this build shipped, for a reply,
	/// and for a known event nobody subscribed to, so the host can take its
	/// unhandled-frame path instead of losing the frame.
	/// </summary>
	public sealed class WsEventRouter
	{
		private readonly Dictionary<string, List<Action<ServerFrame>>> handlers =
			new Dictionary<string, List<Action<ServerFrame>>>();

		/// <summary>Subscribes to one event type with the raw frame; returns the unsubscribe.</summary>
		public Action On(string type, Action<ServerFrame> handler)
		{
			if (type is null) throw new ArgumentNullException(nameof(type));
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			if (!handlers.TryGetValue(type, out var list))
			{
				list = new List<Action<ServerFrame>>();
				handlers[type] = list;
			}
			list.Add(handler);
			return () => list.Remove(handler);
		}

		/// <summary><c>account.identity.link.failed</c>, carrying V0.AccountIdentityLinkFailed.</summary>
		/// <remarks>
		/// <para>Schema: account-identity-link-failed/v0</para>
		/// </remarks>
		public Action OnAccountIdentityLinkFailed(Action<Haiven.Sdk.Contracts.V0.AccountIdentityLinkFailed> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.AccountIdentityLinkFailed, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadAccountIdentityLinkFailed) ?? throw new HaivenJsonException("haiven: account.identity.link.failed arrived without a payload")));
		}

		/// <summary><c>account.identity.linked</c>, carrying V0.AccountIdentityLinked.</summary>
		/// <remarks>
		/// <para>Schema: account-identity-linked/v0</para>
		/// </remarks>
		public Action OnAccountIdentityLinked(Action<Haiven.Sdk.Contracts.V0.AccountIdentityLinked> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.AccountIdentityLinked, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadAccountIdentityLinked) ?? throw new HaivenJsonException("haiven: account.identity.linked arrived without a payload")));
		}

		/// <summary><c>agegate.updated</c>, carrying V0.AgegateUpdated.</summary>
		/// <remarks>
		/// <para>Schema: agegate-updated/v0</para>
		/// </remarks>
		public Action OnAgegateUpdated(Action<Haiven.Sdk.Contracts.V0.AgegateUpdated> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.AgegateUpdated, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadAgegateUpdated) ?? throw new HaivenJsonException("haiven: agegate.updated arrived without a payload")));
		}

		/// <summary><c>chat.channel</c>, carrying V0.ChatChannel.</summary>
		/// <remarks>
		/// <para>Schema: chat-channel/v0</para>
		/// </remarks>
		public Action OnChatChannel(Action<Haiven.Sdk.Contracts.V0.ChatChannel> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.ChatChannel, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadChatChannel) ?? throw new HaivenJsonException("haiven: chat.channel arrived without a payload")));
		}

		/// <summary><c>chat.channel.deleted</c>, carrying V0.ChatChannel.</summary>
		/// <remarks>
		/// <para>Schema: chat-channel/v0</para>
		/// </remarks>
		public Action OnChatChannelDeleted(Action<Haiven.Sdk.Contracts.V0.ChatChannel> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.ChatChannelDeleted, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadChatChannel) ?? throw new HaivenJsonException("haiven: chat.channel.deleted arrived without a payload")));
		}

		/// <summary><c>chat.channel.removed</c>, carrying V0.ChatChannelRemoved.</summary>
		/// <remarks>
		/// <para>Schema: chat-channel-removed/v0</para>
		/// </remarks>
		public Action OnChatChannelRemoved(Action<Haiven.Sdk.Contracts.V0.ChatChannelRemoved> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.ChatChannelRemoved, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadChatChannelRemoved) ?? throw new HaivenJsonException("haiven: chat.channel.removed arrived without a payload")));
		}

		/// <summary><c>chat.channel.updated</c>, carrying V0.ChatChannel.</summary>
		/// <remarks>
		/// <para>Schema: chat-channel/v0</para>
		/// </remarks>
		public Action OnChatChannelUpdated(Action<Haiven.Sdk.Contracts.V0.ChatChannel> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.ChatChannelUpdated, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadChatChannel) ?? throw new HaivenJsonException("haiven: chat.channel.updated arrived without a payload")));
		}

		/// <summary><c>chat.community.deleted</c>, carrying V0.ChatCommunityDeleted.</summary>
		/// <remarks>
		/// <para>Schema: chat-community-deleted/v0</para>
		/// </remarks>
		public Action OnChatCommunityDeleted(Action<Haiven.Sdk.Contracts.V0.ChatCommunityDeleted> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.ChatCommunityDeleted, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadChatCommunityDeleted) ?? throw new HaivenJsonException("haiven: chat.community.deleted arrived without a payload")));
		}

		/// <summary><c>chat.community.member.joined</c>, carrying V0.ChatCommunityMember.</summary>
		/// <remarks>
		/// <para>Schema: chat-community-member/v0</para>
		/// </remarks>
		public Action OnChatCommunityMemberJoined(Action<Haiven.Sdk.Contracts.V0.ChatCommunityMember> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.ChatCommunityMemberJoined, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadChatCommunityMember) ?? throw new HaivenJsonException("haiven: chat.community.member.joined arrived without a payload")));
		}

		/// <summary><c>chat.community.member.left</c>, carrying V0.ChatCommunityMember.</summary>
		/// <remarks>
		/// <para>Schema: chat-community-member/v0</para>
		/// </remarks>
		public Action OnChatCommunityMemberLeft(Action<Haiven.Sdk.Contracts.V0.ChatCommunityMember> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.ChatCommunityMemberLeft, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadChatCommunityMember) ?? throw new HaivenJsonException("haiven: chat.community.member.left arrived without a payload")));
		}

		/// <summary><c>chat.community.updated</c>, carrying V0.ChatCommunityUpdate.</summary>
		/// <remarks>
		/// <para>Schema: chat-community-update/v0</para>
		/// </remarks>
		public Action OnChatCommunityUpdated(Action<Haiven.Sdk.Contracts.V0.ChatCommunityUpdate> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.ChatCommunityUpdated, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadChatCommunityUpdate) ?? throw new HaivenJsonException("haiven: chat.community.updated arrived without a payload")));
		}

		/// <summary><c>chat.dm.left</c>, carrying V0.ChatDm.</summary>
		/// <remarks>
		/// <para>Schema: chat-dm/v0</para>
		/// </remarks>
		public Action OnChatDmLeft(Action<Haiven.Sdk.Contracts.V0.ChatDm> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.ChatDmLeft, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadChatDm) ?? throw new HaivenJsonException("haiven: chat.dm.left arrived without a payload")));
		}

		/// <summary><c>chat.dm.new</c>, carrying V0.ChatDm.</summary>
		/// <remarks>
		/// <para>Schema: chat-dm/v0</para>
		/// </remarks>
		public Action OnChatDmNew(Action<Haiven.Sdk.Contracts.V0.ChatDm> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.ChatDmNew, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadChatDm) ?? throw new HaivenJsonException("haiven: chat.dm.new arrived without a payload")));
		}

		/// <summary><c>chat.message</c>, carrying V0.ChatMessage.</summary>
		/// <remarks>
		/// <para>Schema: chat-message/v0</para>
		/// </remarks>
		public Action OnChatMessage(Action<Haiven.Sdk.Contracts.V0.ChatMessage> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.ChatMessage, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadChatMessage) ?? throw new HaivenJsonException("haiven: chat.message arrived without a payload")));
		}

		/// <summary><c>chat.message.deleted</c>, carrying V0.ChatMessage.</summary>
		/// <remarks>
		/// <para>Schema: chat-message/v0</para>
		/// </remarks>
		public Action OnChatMessageDeleted(Action<Haiven.Sdk.Contracts.V0.ChatMessage> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.ChatMessageDeleted, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadChatMessage) ?? throw new HaivenJsonException("haiven: chat.message.deleted arrived without a payload")));
		}

		/// <summary><c>chat.message.moderated</c>, carrying V0.ChatMessageModerated.</summary>
		/// <remarks>
		/// <para>Schema: chat-message-moderated/v0</para>
		/// </remarks>
		public Action OnChatMessageModerated(Action<Haiven.Sdk.Contracts.V0.ChatMessageModerated> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.ChatMessageModerated, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadChatMessageModerated) ?? throw new HaivenJsonException("haiven: chat.message.moderated arrived without a payload")));
		}

		/// <summary><c>chat.message.reaction</c>, carrying V0.ChatMessageReaction.</summary>
		/// <remarks>
		/// <para>Schema: chat-message-reaction/v0</para>
		/// </remarks>
		public Action OnChatMessageReaction(Action<Haiven.Sdk.Contracts.V0.ChatMessageReaction> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.ChatMessageReaction, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadChatMessageReaction) ?? throw new HaivenJsonException("haiven: chat.message.reaction arrived without a payload")));
		}

		/// <summary><c>chat.message.updated</c>, carrying V0.ChatMessage.</summary>
		/// <remarks>
		/// <para>Schema: chat-message/v0</para>
		/// </remarks>
		public Action OnChatMessageUpdated(Action<Haiven.Sdk.Contracts.V0.ChatMessage> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.ChatMessageUpdated, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadChatMessage) ?? throw new HaivenJsonException("haiven: chat.message.updated arrived without a payload")));
		}

		/// <summary><c>chat.typing</c>, carrying V0.ChatTyping.</summary>
		/// <remarks>
		/// <para>Schema: chat-typing/v0</para>
		/// </remarks>
		public Action OnChatTyping(Action<Haiven.Sdk.Contracts.V0.ChatTyping> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.ChatTyping, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadChatTyping) ?? throw new HaivenJsonException("haiven: chat.typing arrived without a payload")));
		}

		/// <summary><c>entitlements.updated</c>, carrying V0.EntitlementsUpdated.</summary>
		/// <remarks>
		/// <para>Schema: entitlements-updated/v0</para>
		/// </remarks>
		public Action OnEntitlementsUpdated(Action<Haiven.Sdk.Contracts.V0.EntitlementsUpdated> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.EntitlementsUpdated, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadEntitlementsUpdated) ?? throw new HaivenJsonException("haiven: entitlements.updated arrived without a payload")));
		}

		/// <summary><c>friends.removed</c>, carrying V0.FriendRemoved.</summary>
		/// <remarks>
		/// <para>Schema: friend-removed/v0</para>
		/// </remarks>
		public Action OnFriendsRemoved(Action<Haiven.Sdk.Contracts.V0.FriendRemoved> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.FriendsRemoved, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadFriendRemoved) ?? throw new HaivenJsonException("haiven: friends.removed arrived without a payload")));
		}

		/// <summary><c>friends.request.accepted</c>, carrying V0.FriendRelationship.</summary>
		/// <remarks>
		/// <para>Schema: friend-relationship/v0</para>
		/// </remarks>
		public Action OnFriendsRequestAccepted(Action<Haiven.Sdk.Contracts.V0.FriendRelationship> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.FriendsRequestAccepted, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadFriendRelationship) ?? throw new HaivenJsonException("haiven: friends.request.accepted arrived without a payload")));
		}

		/// <summary><c>friends.request.new</c>, carrying V0.FriendRequest.</summary>
		/// <remarks>
		/// <para>Schema: friend-request/v0</para>
		/// </remarks>
		public Action OnFriendsRequestNew(Action<Haiven.Sdk.Contracts.V0.FriendRequest> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.FriendsRequestNew, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadFriendRequest) ?? throw new HaivenJsonException("haiven: friends.request.new arrived without a payload")));
		}

		/// <summary><c>motd</c>, carrying V0.Motd.</summary>
		/// <remarks>
		/// <para>Schema: motd/v0</para>
		/// </remarks>
		public Action OnMotd(Action<Haiven.Sdk.Contracts.V0.Motd> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.Motd, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadMotd) ?? throw new HaivenJsonException("haiven: motd arrived without a payload")));
		}

		/// <summary><c>notifications.delete</c>, carrying V0.NotificationDelete.</summary>
		/// <remarks>
		/// <para>Schema: notification-delete/v0</para>
		/// </remarks>
		public Action OnNotificationsDelete(Action<Haiven.Sdk.Contracts.V0.NotificationDelete> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.NotificationsDelete, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadNotificationDelete) ?? throw new HaivenJsonException("haiven: notifications.delete arrived without a payload")));
		}

		/// <summary><c>notifications.new</c>, carrying V0.Notification.</summary>
		/// <remarks>
		/// <para>Schema: notification/v0</para>
		/// </remarks>
		public Action OnNotificationsNew(Action<Haiven.Sdk.Contracts.V0.Notification> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.NotificationsNew, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadNotification) ?? throw new HaivenJsonException("haiven: notifications.new arrived without a payload")));
		}

		/// <summary><c>p2p.signal.ack</c>, carrying V0.P2pSignalAckEvent.</summary>
		/// <remarks>
		/// <para>Schema: p2p-signal-ack-event/v0</para>
		/// </remarks>
		public Action OnP2pSignalAck(Action<Haiven.Sdk.Contracts.V0.P2pSignalAckEvent> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.P2pSignalAck, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadP2pSignalAckEvent) ?? throw new HaivenJsonException("haiven: p2p.signal.ack arrived without a payload")));
		}

		/// <summary><c>p2p.signal.received</c>, carrying V0.P2pSignalReceived.</summary>
		/// <remarks>
		/// <para>Schema: p2p-signal-received/v0</para>
		/// </remarks>
		public Action OnP2pSignalReceived(Action<Haiven.Sdk.Contracts.V0.P2pSignalReceived> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.P2pSignalReceived, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadP2pSignalReceived) ?? throw new HaivenJsonException("haiven: p2p.signal.received arrived without a payload")));
		}

		/// <summary><c>presence.updated</c>, carrying V0.Presence.</summary>
		/// <remarks>
		/// <para>Schema: presence/v0</para>
		/// </remarks>
		public Action OnPresenceUpdated(Action<Haiven.Sdk.Contracts.V0.Presence> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.PresenceUpdated, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadPresence) ?? throw new HaivenJsonException("haiven: presence.updated arrived without a payload")));
		}

		/// <summary><c>session.chat.declared</c>, carrying V0.SessionChatDeclared.</summary>
		/// <remarks>
		/// <para>Schema: session-chat-declared/v0</para>
		/// </remarks>
		public Action OnSessionChatDeclared(Action<Haiven.Sdk.Contracts.V0.SessionChatDeclared> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.SessionChatDeclared, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadSessionChatDeclared) ?? throw new HaivenJsonException("haiven: session.chat.declared arrived without a payload")));
		}

		/// <summary><c>session.closed</c>, carrying V0.SessionClosed.</summary>
		/// <remarks>
		/// <para>Schema: session-closed/v0</para>
		/// </remarks>
		public Action OnSessionClosed(Action<Haiven.Sdk.Contracts.V0.SessionClosed> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.SessionClosed, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadSessionClosed) ?? throw new HaivenJsonException("haiven: session.closed arrived without a payload")));
		}

		/// <summary><c>session.member.joined</c>, carrying V0.SessionMemberJoined.</summary>
		/// <remarks>
		/// <para>Schema: session-member-joined/v0</para>
		/// </remarks>
		public Action OnSessionMemberJoined(Action<Haiven.Sdk.Contracts.V0.SessionMemberJoined> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.SessionMemberJoined, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadSessionMemberJoined) ?? throw new HaivenJsonException("haiven: session.member.joined arrived without a payload")));
		}

		/// <summary><c>session.member.left</c>, carrying V0.SessionMemberLeft.</summary>
		/// <remarks>
		/// <para>Schema: session-member-left/v0</para>
		/// </remarks>
		public Action OnSessionMemberLeft(Action<Haiven.Sdk.Contracts.V0.SessionMemberLeft> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.SessionMemberLeft, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadSessionMemberLeft) ?? throw new HaivenJsonException("haiven: session.member.left arrived without a payload")));
		}

		/// <summary><c>session.updated</c>, carrying V0.SessionUpdated.</summary>
		/// <remarks>
		/// <para>Schema: session-updated/v0</para>
		/// </remarks>
		public Action OnSessionUpdated(Action<Haiven.Sdk.Contracts.V0.SessionUpdated> handler)
		{
			if (handler is null) throw new ArgumentNullException(nameof(handler));
			return On(WsTypes.SessionUpdated, frame => handler(WsApi.Decode(frame, Haiven.Sdk.Json.V0.ContractsJson.ReadSessionUpdated) ?? throw new HaivenJsonException("haiven: session.updated arrived without a payload")));
		}

		/// <summary>Delivers an event frame to its handlers; false when nothing handled it.</summary>
		public bool Dispatch(ServerFrame frame)
		{
			if (frame is null) throw new ArgumentNullException(nameof(frame));
			if (frame.IsReply) return false;
			if (!handlers.TryGetValue(frame.Type, out var list) || list.Count == 0) return false;
			foreach (var handler in list.ToArray()) handler(frame);
			return true;
		}
	}
}
