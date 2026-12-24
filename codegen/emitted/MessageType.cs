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
	public readonly struct MessageType : IEquatable<MessageType>
	{
		public static readonly MessageType Ping = new("ping");
		public static readonly MessageType Pong = new("pong");
		public static readonly MessageType Auth = new("auth");
		public static readonly MessageType AuthSuccess = new("auth.success");
		public static readonly MessageType AuthFailure = new("auth.failure");
		public static readonly MessageType AuthExpired = new("auth.expired");
		public static readonly MessageType AuthExpiredDropped = new("auth.expired.dropped");
		public static readonly MessageType ChatSend = new("chat.send");
		public static readonly MessageType ChatEdit = new("chat.edit");
		public static readonly MessageType ChatChannelActive = new("chat.channel.active");
		public static readonly MessageType ChatTyping = new("chat.typing");
		public static readonly MessageType ChatMessage = new("chat.message");
		public static readonly MessageType ChatMessageUpdated = new("chat.message.updated");
		public static readonly MessageType ChatMessageDeleted = new("chat.message.deleted");
		public static readonly MessageType ChatMessageModerated = new("chat.message.moderated");
		public static readonly MessageType ChatMessageReaction = new("chat.message.reaction");
		public static readonly MessageType ChatDmNew = new("chat.dm.new");
		public static readonly MessageType ChatDmLeft = new("chat.dm.left");
		public static readonly MessageType ChatCommunityUpdated = new("chat.community.updated");
		public static readonly MessageType ChatCommunityDeleted = new("chat.community.deleted");
		public static readonly MessageType ChatCommunityMemberJoined = new("chat.community.member.joined");
		public static readonly MessageType ChatCommunityMemberLeft = new("chat.community.member.left");
		public static readonly MessageType ChatChannel = new("chat.channel");
		public static readonly MessageType ChatChannelUpdated = new("chat.channel.updated");
		public static readonly MessageType ChatChannelDeleted = new("chat.channel.deleted");
		public static readonly MessageType ChatChannelRemoved = new("chat.channel.removed");
		public static readonly MessageType NotificationsUpdate = new("notifications.update");
		public static readonly MessageType NotificationsRead = new("notifications.read");
		public static readonly MessageType NotificationsGet = new("notifications.get");
		public static readonly MessageType NotificationsList = new("notifications.list");
		public static readonly MessageType NotificationsListUnread = new("notifications.list.unread");
		public static readonly MessageType NotificationsNew = new("notifications.new");
		public static readonly MessageType NotificationsDelete = new("notifications.delete");
		public static readonly MessageType PresenceUpdated = new("presence.updated");
		public static readonly MessageType FriendsRequestNew = new("friends.request.new");
		public static readonly MessageType FriendsRequestAccepted = new("friends.request.accepted");
		public static readonly MessageType FriendsRemoved = new("friends.removed");
		public static readonly MessageType AccountIdentityLinked = new("account.identity.linked");
		public static readonly MessageType AccountIdentityLinkFailed = new("account.identity.link.failed");
		public static readonly MessageType AgegateUpdated = new("agegate.updated");
		public static readonly MessageType EntitlementsUpdated = new("entitlements.updated");
		public static readonly MessageType Motd = new("motd");
		public static readonly MessageType SessionResume = new("session.resume");
		public static readonly MessageType SessionPeerConnected = new("session.peer.connected");
		public static readonly MessageType SessionMemberJoined = new("session.member.joined");
		public static readonly MessageType SessionMemberLeft = new("session.member.left");
		public static readonly MessageType SessionUpdated = new("session.updated");
		public static readonly MessageType SessionClosed = new("session.closed");
		public static readonly MessageType SessionChatDeclared = new("session.chat.declared");
		public static readonly MessageType P2pSignal = new("p2p.signal");
		public static readonly MessageType P2pSignalReceived = new("p2p.signal.received");
		public static readonly MessageType P2pSignalAck = new("p2p.signal.ack");
		public static readonly MessageType P2pIceServers = new("p2p.ice.servers");

		private static readonly HashSet<string> Registered = new()
		{
			"ping",
			"pong",
			"auth",
			"auth.success",
			"auth.failure",
			"auth.expired",
			"auth.expired.dropped",
			"chat.send",
			"chat.edit",
			"chat.channel.active",
			"chat.typing",
			"chat.message",
			"chat.message.updated",
			"chat.message.deleted",
			"chat.message.moderated",
			"chat.message.reaction",
			"chat.dm.new",
			"chat.dm.left",
			"chat.community.updated",
			"chat.community.deleted",
			"chat.community.member.joined",
			"chat.community.member.left",
			"chat.channel",
			"chat.channel.updated",
			"chat.channel.deleted",
			"chat.channel.removed",
			"notifications.update",
			"notifications.read",
			"notifications.get",
			"notifications.list",
			"notifications.list.unread",
			"notifications.new",
			"notifications.delete",
			"presence.updated",
			"friends.request.new",
			"friends.request.accepted",
			"friends.removed",
			"account.identity.linked",
			"account.identity.link.failed",
			"agegate.updated",
			"entitlements.updated",
			"motd",
			"session.resume",
			"session.peer.connected",
			"session.member.joined",
			"session.member.left",
			"session.updated",
			"session.closed",
			"session.chat.declared",
			"p2p.signal",
			"p2p.signal.received",
			"p2p.signal.ack",
			"p2p.ice.servers",
		};

		public MessageType(string value) => Value = value;

		/// <summary>The wire string, recognised or not.</summary>
		public string Value { get; }

		/// <summary>Whether this binding was compiled knowing the value. Never a parse gate.</summary>
		public bool IsRecognised => Registered.Contains(Value);

		public bool Equals(MessageType other) => string.Equals(Value, other.Value, StringComparison.Ordinal);
		public override bool Equals(object? obj) => obj is MessageType other && Equals(other);
		public override int GetHashCode() => Value is null ? 0 : StringComparer.Ordinal.GetHashCode(Value);
		public static bool operator ==(MessageType left, MessageType right) => left.Equals(right);
		public static bool operator !=(MessageType left, MessageType right) => !left.Equals(right);

		public static implicit operator MessageType(string value) => new(value);
		public override string ToString() => Value;
	}
}
