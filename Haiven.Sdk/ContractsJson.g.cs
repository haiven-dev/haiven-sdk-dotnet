// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// Read and Write for every generated contract type over the SDK's JSON seam
// (Json.cs). No reflection: a trimmed, NativeAOT, or IL2CPP build keeps
// exactly what these methods name. Each contract major has its own
// ContractsJson in Haiven.Sdk.Json.<major>, matching the contract namespace.

#nullable enable

using System;
using System.Globalization;

namespace Haiven.Sdk.Json
{
	internal static class ContractsJson
	{
		/// <summary>Writes any generated contract record; false for anything else.</summary>
		internal static bool TryWrite(IHaivenJsonWriter writer, object value, IHaivenJsonCodec codec)
		{
			if (V0.ContractsJson.TryWrite(writer, value, codec)) return true;
			return false;
		}

		/// <summary>Reads a generated contract type named at run time; false for anything else.</summary>
		internal static bool TryRead(Type type, IHaivenJsonNode node, out object? value)
		{
			if (V0.ContractsJson.TryRead(type, node, out value)) return true;
			value = null;
			return false;
		}
	}
}

namespace Haiven.Sdk.Json.V0
{
	using Haiven.Sdk.Json;
	using Haiven.Sdk.Contracts.V0;

	internal static class ContractsJson
	{
		internal static AccountIdentityLinkFailed ReadAccountIdentityLinkFailed(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AccountIdentityLinkFailed();
			IHaivenJsonNode member;
			if (node.TryGetProperty("provider", out member))
				value.Provider = HaivenJsonRead.String(member, "AccountIdentityLinkFailed.provider");
			else
				throw HaivenJsonRead.Missing("AccountIdentityLinkFailed.provider");
			if (node.TryGetProperty("code", out member))
				value.Code = HaivenJsonRead.String(member, "AccountIdentityLinkFailed.code");
			else
				throw HaivenJsonRead.Missing("AccountIdentityLinkFailed.code");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AccountIdentityLinkFailed value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Provider != null)
			{
				writer.WritePropertyName("provider");
				writer.WriteString(value.Provider);
			}
			if (value.Code != null)
			{
				writer.WritePropertyName("code");
				writer.WriteString(value.Code);
			}
			writer.WriteEndObject();
		}

		internal static AccountIdentityLinked ReadAccountIdentityLinked(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AccountIdentityLinked();
			IHaivenJsonNode member;
			if (node.TryGetProperty("provider", out member))
				value.Provider = HaivenJsonRead.String(member, "AccountIdentityLinked.provider");
			else
				throw HaivenJsonRead.Missing("AccountIdentityLinked.provider");
			if (node.TryGetProperty("email", out member))
				value.Email = HaivenJsonRead.String(member, "AccountIdentityLinked.email");
			else
				throw HaivenJsonRead.Missing("AccountIdentityLinked.email");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AccountIdentityLinked value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Provider != null)
			{
				writer.WritePropertyName("provider");
				writer.WriteString(value.Provider);
			}
			if (value.Email != null)
			{
				writer.WritePropertyName("email");
				writer.WriteString(value.Email);
			}
			writer.WriteEndObject();
		}

		internal static AgegateUpdated ReadAgegateUpdated(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new AgegateUpdated();
			IHaivenJsonNode member;
			if (node.TryGetProperty("band", out member))
				value.Band = HaivenJsonRead.NullableString(member, "AgegateUpdated.band");
			if (node.TryGetProperty("assuranceState", out member))
				value.AssuranceState = HaivenJsonRead.String(member, "AgegateUpdated.assuranceState");
			else
				throw HaivenJsonRead.Missing("AgegateUpdated.assuranceState");
			if (node.TryGetProperty("verifiedAt", out member))
				value.VerifiedAt = HaivenJsonRead.NullableString(member, "AgegateUpdated.verifiedAt");
			if (node.TryGetProperty("consentRetryAt", out member))
				value.ConsentRetryAt = HaivenJsonRead.NullableString(member, "AgegateUpdated.consentRetryAt");
			if (node.TryGetProperty("reason", out member))
				value.Reason = HaivenJsonRead.String(member, "AgegateUpdated.reason");
			else
				throw HaivenJsonRead.Missing("AgegateUpdated.reason");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, AgegateUpdated value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Band != null)
			{
				writer.WritePropertyName("band");
				writer.WriteString(value.Band);
			}
			if (value.AssuranceState != null)
			{
				writer.WritePropertyName("assuranceState");
				writer.WriteString(value.AssuranceState);
			}
			if (value.VerifiedAt != null)
			{
				writer.WritePropertyName("verifiedAt");
				writer.WriteString(value.VerifiedAt);
			}
			if (value.ConsentRetryAt != null)
			{
				writer.WritePropertyName("consentRetryAt");
				writer.WriteString(value.ConsentRetryAt);
			}
			if (value.Reason != null)
			{
				writer.WritePropertyName("reason");
				writer.WriteString(value.Reason);
			}
			writer.WriteEndObject();
		}

		internal static ChatChannelRemoved ReadChatChannelRemoved(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChatChannelRemoved();
			IHaivenJsonNode member;
			if (node.TryGetProperty("communityId", out member))
				value.CommunityId = HaivenJsonRead.String(member, "ChatChannelRemoved.communityId");
			else
				throw HaivenJsonRead.Missing("ChatChannelRemoved.communityId");
			if (node.TryGetProperty("channelId", out member))
				value.ChannelId = HaivenJsonRead.String(member, "ChatChannelRemoved.channelId");
			else
				throw HaivenJsonRead.Missing("ChatChannelRemoved.channelId");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChatChannelRemoved value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.CommunityId != null)
			{
				writer.WritePropertyName("communityId");
				writer.WriteString(value.CommunityId);
			}
			if (value.ChannelId != null)
			{
				writer.WritePropertyName("channelId");
				writer.WriteString(value.ChannelId);
			}
			writer.WriteEndObject();
		}

		internal static ChatChannel ReadChatChannel(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChatChannel();
			IHaivenJsonNode member;
			if (node.TryGetProperty("communityId", out member))
				value.CommunityId = HaivenJsonRead.String(member, "ChatChannel.communityId");
			else
				throw HaivenJsonRead.Missing("ChatChannel.communityId");
			if (node.TryGetProperty("channelId", out member))
				value.ChannelId = HaivenJsonRead.String(member, "ChatChannel.channelId");
			else
				throw HaivenJsonRead.Missing("ChatChannel.channelId");
			if (node.TryGetProperty("createdByUserId", out member))
				value.CreatedByUserId = HaivenJsonRead.String(member, "ChatChannel.createdByUserId");
			else
				throw HaivenJsonRead.Missing("ChatChannel.createdByUserId");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.String(member, "ChatChannel.name");
			else
				throw HaivenJsonRead.Missing("ChatChannel.name");
			if (node.TryGetProperty("category", out member))
				value.Category = HaivenJsonRead.String(member, "ChatChannel.category");
			else
				throw HaivenJsonRead.Missing("ChatChannel.category");
			if (node.TryGetProperty("position", out member))
				value.Position = HaivenJsonRead.Int32(member, "ChatChannel.position");
			else
				throw HaivenJsonRead.Missing("ChatChannel.position");
			if (node.TryGetProperty("canSend", out member))
				value.CanSend = HaivenJsonRead.NullableBoolean(member, "ChatChannel.canSend");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChatChannel value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.CommunityId != null)
			{
				writer.WritePropertyName("communityId");
				writer.WriteString(value.CommunityId);
			}
			if (value.ChannelId != null)
			{
				writer.WritePropertyName("channelId");
				writer.WriteString(value.ChannelId);
			}
			if (value.CreatedByUserId != null)
			{
				writer.WritePropertyName("createdByUserId");
				writer.WriteString(value.CreatedByUserId);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.Category != null)
			{
				writer.WritePropertyName("category");
				writer.WriteString(value.Category);
			}
			writer.WritePropertyName("position");
			writer.WriteNumber(value.Position);
			if (value.CanSend != null)
			{
				writer.WritePropertyName("canSend");
				writer.WriteBoolean(value.CanSend.Value);
			}
			writer.WriteEndObject();
		}

		internal static ChatCommunityDeleted ReadChatCommunityDeleted(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChatCommunityDeleted();
			IHaivenJsonNode member;
			if (node.TryGetProperty("communityId", out member))
				value.CommunityId = HaivenJsonRead.String(member, "ChatCommunityDeleted.communityId");
			else
				throw HaivenJsonRead.Missing("ChatCommunityDeleted.communityId");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChatCommunityDeleted value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.CommunityId != null)
			{
				writer.WritePropertyName("communityId");
				writer.WriteString(value.CommunityId);
			}
			writer.WriteEndObject();
		}

		internal static ChatCommunityMemberUser ReadChatCommunityMemberUser(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChatCommunityMemberUser();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "ChatCommunityMemberUser.id");
			else
				throw HaivenJsonRead.Missing("ChatCommunityMemberUser.id");
			if (node.TryGetProperty("username", out member))
				value.Username = HaivenJsonRead.String(member, "ChatCommunityMemberUser.username");
			else
				throw HaivenJsonRead.Missing("ChatCommunityMemberUser.username");
			if (node.TryGetProperty("displayName", out member))
				value.DisplayName = HaivenJsonRead.String(member, "ChatCommunityMemberUser.displayName");
			else
				throw HaivenJsonRead.Missing("ChatCommunityMemberUser.displayName");
			if (node.TryGetProperty("profileImageUrl", out member))
				value.ProfileImageUrl = HaivenJsonRead.NullableString(member, "ChatCommunityMemberUser.profileImageUrl");
			else
				throw HaivenJsonRead.Missing("ChatCommunityMemberUser.profileImageUrl");
			if (node.TryGetProperty("avatarFrame", out member))
				value.AvatarFrame = HaivenJsonRead.NullableString(member, "ChatCommunityMemberUser.avatarFrame");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChatCommunityMemberUser value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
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
			else
			{
				writer.WritePropertyName("profileImageUrl");
				writer.WriteNull();
			}
			if (value.AvatarFrame != null)
			{
				writer.WritePropertyName("avatarFrame");
				writer.WriteString(value.AvatarFrame);
			}
			writer.WriteEndObject();
		}

		internal static ChatCommunityMember ReadChatCommunityMember(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChatCommunityMember();
			IHaivenJsonNode member;
			if (node.TryGetProperty("communityId", out member))
				value.CommunityId = HaivenJsonRead.String(member, "ChatCommunityMember.communityId");
			else
				throw HaivenJsonRead.Missing("ChatCommunityMember.communityId");
			if (node.TryGetProperty("userId", out member))
				value.UserId = HaivenJsonRead.String(member, "ChatCommunityMember.userId");
			else
				throw HaivenJsonRead.Missing("ChatCommunityMember.userId");
			if (node.TryGetProperty("user", out member))
				value.User = HaivenJsonRead.OrNull<ChatCommunityMemberUser>(member, "ChatCommunityMember.user", ReadChatCommunityMemberUser);
			if (node.TryGetProperty("memberCount", out member))
				value.MemberCount = HaivenJsonRead.Int32(member, "ChatCommunityMember.memberCount");
			else
				throw HaivenJsonRead.Missing("ChatCommunityMember.memberCount");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChatCommunityMember value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.CommunityId != null)
			{
				writer.WritePropertyName("communityId");
				writer.WriteString(value.CommunityId);
			}
			if (value.UserId != null)
			{
				writer.WritePropertyName("userId");
				writer.WriteString(value.UserId);
			}
			if (value.User != null)
			{
				writer.WritePropertyName("user");
				Write(writer, value.User, codec);
			}
			writer.WritePropertyName("memberCount");
			writer.WriteNumber(value.MemberCount);
			writer.WriteEndObject();
		}

		internal static ChatCommunityUpdate ReadChatCommunityUpdate(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChatCommunityUpdate();
			IHaivenJsonNode member;
			if (node.TryGetProperty("communityId", out member))
				value.CommunityId = HaivenJsonRead.String(member, "ChatCommunityUpdate.communityId");
			else
				throw HaivenJsonRead.Missing("ChatCommunityUpdate.communityId");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.String(member, "ChatCommunityUpdate.name");
			else
				throw HaivenJsonRead.Missing("ChatCommunityUpdate.name");
			if (node.TryGetProperty("iconUrl", out member))
				value.IconUrl = HaivenJsonRead.String(member, "ChatCommunityUpdate.iconUrl");
			else
				throw HaivenJsonRead.Missing("ChatCommunityUpdate.iconUrl");
			if (node.TryGetProperty("coverUrl", out member))
				value.CoverUrl = HaivenJsonRead.String(member, "ChatCommunityUpdate.coverUrl");
			else
				throw HaivenJsonRead.Missing("ChatCommunityUpdate.coverUrl");
			if (node.TryGetProperty("ownerUserId", out member))
				value.OwnerUserId = HaivenJsonRead.NullableString(member, "ChatCommunityUpdate.ownerUserId");
			else
				throw HaivenJsonRead.Missing("ChatCommunityUpdate.ownerUserId");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChatCommunityUpdate value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.CommunityId != null)
			{
				writer.WritePropertyName("communityId");
				writer.WriteString(value.CommunityId);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.IconUrl != null)
			{
				writer.WritePropertyName("iconUrl");
				writer.WriteString(value.IconUrl);
			}
			if (value.CoverUrl != null)
			{
				writer.WritePropertyName("coverUrl");
				writer.WriteString(value.CoverUrl);
			}
			if (value.OwnerUserId != null)
			{
				writer.WritePropertyName("ownerUserId");
				writer.WriteString(value.OwnerUserId);
			}
			else
			{
				writer.WritePropertyName("ownerUserId");
				writer.WriteNull();
			}
			writer.WriteEndObject();
		}

		internal static ChatDmFriendUser ReadChatDmFriendUser(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChatDmFriendUser();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "ChatDmFriendUser.id");
			else
				throw HaivenJsonRead.Missing("ChatDmFriendUser.id");
			if (node.TryGetProperty("username", out member))
				value.Username = HaivenJsonRead.String(member, "ChatDmFriendUser.username");
			else
				throw HaivenJsonRead.Missing("ChatDmFriendUser.username");
			if (node.TryGetProperty("displayName", out member))
				value.DisplayName = HaivenJsonRead.String(member, "ChatDmFriendUser.displayName");
			else
				throw HaivenJsonRead.Missing("ChatDmFriendUser.displayName");
			if (node.TryGetProperty("profileImageUrl", out member))
				value.ProfileImageUrl = HaivenJsonRead.NullableString(member, "ChatDmFriendUser.profileImageUrl");
			else
				throw HaivenJsonRead.Missing("ChatDmFriendUser.profileImageUrl");
			if (node.TryGetProperty("avatarFrame", out member))
				value.AvatarFrame = HaivenJsonRead.NullableString(member, "ChatDmFriendUser.avatarFrame");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChatDmFriendUser value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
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
			else
			{
				writer.WritePropertyName("profileImageUrl");
				writer.WriteNull();
			}
			if (value.AvatarFrame != null)
			{
				writer.WritePropertyName("avatarFrame");
				writer.WriteString(value.AvatarFrame);
			}
			writer.WriteEndObject();
		}

		internal static ChatDmFriend ReadChatDmFriend(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChatDmFriend();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "ChatDmFriend.id");
			else
				throw HaivenJsonRead.Missing("ChatDmFriend.id");
			if (node.TryGetProperty("user", out member))
				value.User = HaivenJsonRead.OrNull<ChatDmFriendUser>(member, "ChatDmFriend.user", ReadChatDmFriendUser);
			if (node.TryGetProperty("leftAt", out member))
				value.LeftAt = HaivenJsonRead.String(member, "ChatDmFriend.leftAt");
			else
				throw HaivenJsonRead.Missing("ChatDmFriend.leftAt");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChatDmFriend value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.User != null)
			{
				writer.WritePropertyName("user");
				Write(writer, value.User, codec);
			}
			if (value.LeftAt != null)
			{
				writer.WritePropertyName("leftAt");
				writer.WriteString(value.LeftAt);
			}
			writer.WriteEndObject();
		}

		internal static ChatDm ReadChatDm(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChatDm();
			IHaivenJsonNode member;
			if (node.TryGetProperty("channelId", out member))
				value.ChannelId = HaivenJsonRead.String(member, "ChatDm.channelId");
			else
				throw HaivenJsonRead.Missing("ChatDm.channelId");
			if (node.TryGetProperty("friend", out member))
				value.Friend = HaivenJsonRead.OrNull<ChatDmFriend>(member, "ChatDm.friend", ReadChatDmFriend);
			else
				throw HaivenJsonRead.Missing("ChatDm.friend");
			if (node.TryGetProperty("readOnly", out member))
				value.ReadOnly = HaivenJsonRead.Boolean(member, "ChatDm.readOnly");
			else
				throw HaivenJsonRead.Missing("ChatDm.readOnly");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChatDm value, IHaivenJsonCodec codec)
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
				Write(writer, value.Friend, codec);
			}
			writer.WritePropertyName("readOnly");
			writer.WriteBoolean(value.ReadOnly);
			writer.WriteEndObject();
		}

		internal static ChatEditRequest ReadChatEditRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChatEditRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("messageId", out member))
				value.MessageId = HaivenJsonRead.String(member, "ChatEditRequest.messageId");
			else
				throw HaivenJsonRead.Missing("ChatEditRequest.messageId");
			if (node.TryGetProperty("content", out member))
				value.Content = HaivenJsonRead.String(member, "ChatEditRequest.content");
			else
				throw HaivenJsonRead.Missing("ChatEditRequest.content");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChatEditRequest value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.MessageId != null)
			{
				writer.WritePropertyName("messageId");
				writer.WriteString(value.MessageId);
			}
			if (value.Content != null)
			{
				writer.WritePropertyName("content");
				writer.WriteString(value.Content);
			}
			writer.WriteEndObject();
		}

		internal static ChatMessageModerated ReadChatMessageModerated(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChatMessageModerated();
			IHaivenJsonNode member;
			if (node.TryGetProperty("messageId", out member))
				value.MessageId = HaivenJsonRead.String(member, "ChatMessageModerated.messageId");
			else
				throw HaivenJsonRead.Missing("ChatMessageModerated.messageId");
			if (node.TryGetProperty("channelId", out member))
				value.ChannelId = HaivenJsonRead.String(member, "ChatMessageModerated.channelId");
			else
				throw HaivenJsonRead.Missing("ChatMessageModerated.channelId");
			if (node.TryGetProperty("parentMessageId", out member))
				value.ParentMessageId = HaivenJsonRead.NullableString(member, "ChatMessageModerated.parentMessageId");
			if (node.TryGetProperty("clientMessageId", out member))
				value.ClientMessageId = HaivenJsonRead.NullableString(member, "ChatMessageModerated.clientMessageId");
			if (node.TryGetProperty("moderationState", out member))
				value.ModerationState = HaivenJsonRead.String(member, "ChatMessageModerated.moderationState");
			else
				throw HaivenJsonRead.Missing("ChatMessageModerated.moderationState");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChatMessageModerated value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.MessageId != null)
			{
				writer.WritePropertyName("messageId");
				writer.WriteString(value.MessageId);
			}
			if (value.ChannelId != null)
			{
				writer.WritePropertyName("channelId");
				writer.WriteString(value.ChannelId);
			}
			if (value.ParentMessageId != null)
			{
				writer.WritePropertyName("parentMessageId");
				writer.WriteString(value.ParentMessageId);
			}
			if (value.ClientMessageId != null)
			{
				writer.WritePropertyName("clientMessageId");
				writer.WriteString(value.ClientMessageId);
			}
			if (value.ModerationState != null)
			{
				writer.WritePropertyName("moderationState");
				writer.WriteString(value.ModerationState);
			}
			writer.WriteEndObject();
		}

		internal static ChatMessageReactionUser ReadChatMessageReactionUser(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChatMessageReactionUser();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "ChatMessageReactionUser.id");
			else
				throw HaivenJsonRead.Missing("ChatMessageReactionUser.id");
			if (node.TryGetProperty("displayName", out member))
				value.DisplayName = HaivenJsonRead.String(member, "ChatMessageReactionUser.displayName");
			else
				throw HaivenJsonRead.Missing("ChatMessageReactionUser.displayName");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChatMessageReactionUser value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.DisplayName != null)
			{
				writer.WritePropertyName("displayName");
				writer.WriteString(value.DisplayName);
			}
			writer.WriteEndObject();
		}

		internal static ChatMessageReactionEmoji ReadChatMessageReactionEmoji(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChatMessageReactionEmoji();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.NullableString(member, "ChatMessageReactionEmoji.id");
			else
				throw HaivenJsonRead.Missing("ChatMessageReactionEmoji.id");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.String(member, "ChatMessageReactionEmoji.name");
			else
				throw HaivenJsonRead.Missing("ChatMessageReactionEmoji.name");
			if (node.TryGetProperty("imageUrl", out member))
				value.ImageUrl = HaivenJsonRead.NullableString(member, "ChatMessageReactionEmoji.imageUrl");
			else
				throw HaivenJsonRead.Missing("ChatMessageReactionEmoji.imageUrl");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChatMessageReactionEmoji value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			else
			{
				writer.WritePropertyName("id");
				writer.WriteNull();
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.ImageUrl != null)
			{
				writer.WritePropertyName("imageUrl");
				writer.WriteString(value.ImageUrl);
			}
			else
			{
				writer.WritePropertyName("imageUrl");
				writer.WriteNull();
			}
			writer.WriteEndObject();
		}

		internal static ChatMessageReaction ReadChatMessageReaction(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChatMessageReaction();
			IHaivenJsonNode member;
			if (node.TryGetProperty("channelId", out member))
				value.ChannelId = HaivenJsonRead.String(member, "ChatMessageReaction.channelId");
			else
				throw HaivenJsonRead.Missing("ChatMessageReaction.channelId");
			if (node.TryGetProperty("messageId", out member))
				value.MessageId = HaivenJsonRead.String(member, "ChatMessageReaction.messageId");
			else
				throw HaivenJsonRead.Missing("ChatMessageReaction.messageId");
			if (node.TryGetProperty("emoji", out member))
				value.Emoji = HaivenJsonRead.OrNull<ChatMessageReactionEmoji>(member, "ChatMessageReaction.emoji", ReadChatMessageReactionEmoji);
			else
				throw HaivenJsonRead.Missing("ChatMessageReaction.emoji");
			if (node.TryGetProperty("user", out member))
				value.User = HaivenJsonRead.OrNull<ChatMessageReactionUser>(member, "ChatMessageReaction.user", ReadChatMessageReactionUser);
			else
				throw HaivenJsonRead.Missing("ChatMessageReaction.user");
			if (node.TryGetProperty("added", out member))
				value.Added = HaivenJsonRead.Boolean(member, "ChatMessageReaction.added");
			else
				throw HaivenJsonRead.Missing("ChatMessageReaction.added");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChatMessageReaction value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.ChannelId != null)
			{
				writer.WritePropertyName("channelId");
				writer.WriteString(value.ChannelId);
			}
			if (value.MessageId != null)
			{
				writer.WritePropertyName("messageId");
				writer.WriteString(value.MessageId);
			}
			if (value.Emoji != null)
			{
				writer.WritePropertyName("emoji");
				Write(writer, value.Emoji, codec);
			}
			if (value.User != null)
			{
				writer.WritePropertyName("user");
				Write(writer, value.User, codec);
			}
			writer.WritePropertyName("added");
			writer.WriteBoolean(value.Added);
			writer.WriteEndObject();
		}

		internal static ChatMessageSubmissionMessageCustomEmojiItem ReadChatMessageSubmissionMessageCustomEmojiItem(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChatMessageSubmissionMessageCustomEmojiItem();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "ChatMessageSubmissionMessageCustomEmojiItem.id");
			else
				throw HaivenJsonRead.Missing("ChatMessageSubmissionMessageCustomEmojiItem.id");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.String(member, "ChatMessageSubmissionMessageCustomEmojiItem.name");
			else
				throw HaivenJsonRead.Missing("ChatMessageSubmissionMessageCustomEmojiItem.name");
			if (node.TryGetProperty("imageUrl", out member))
				value.ImageUrl = HaivenJsonRead.String(member, "ChatMessageSubmissionMessageCustomEmojiItem.imageUrl");
			else
				throw HaivenJsonRead.Missing("ChatMessageSubmissionMessageCustomEmojiItem.imageUrl");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChatMessageSubmissionMessageCustomEmojiItem value, IHaivenJsonCodec codec)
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
			if (value.ImageUrl != null)
			{
				writer.WritePropertyName("imageUrl");
				writer.WriteString(value.ImageUrl);
			}
			writer.WriteEndObject();
		}

		internal static ChatMessageSubmissionMessageAuthor ReadChatMessageSubmissionMessageAuthor(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChatMessageSubmissionMessageAuthor();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "ChatMessageSubmissionMessageAuthor.id");
			else
				throw HaivenJsonRead.Missing("ChatMessageSubmissionMessageAuthor.id");
			if (node.TryGetProperty("username", out member))
				value.Username = HaivenJsonRead.String(member, "ChatMessageSubmissionMessageAuthor.username");
			else
				throw HaivenJsonRead.Missing("ChatMessageSubmissionMessageAuthor.username");
			if (node.TryGetProperty("displayName", out member))
				value.DisplayName = HaivenJsonRead.String(member, "ChatMessageSubmissionMessageAuthor.displayName");
			else
				throw HaivenJsonRead.Missing("ChatMessageSubmissionMessageAuthor.displayName");
			if (node.TryGetProperty("profileImageUrl", out member))
				value.ProfileImageUrl = HaivenJsonRead.NullableString(member, "ChatMessageSubmissionMessageAuthor.profileImageUrl");
			else
				throw HaivenJsonRead.Missing("ChatMessageSubmissionMessageAuthor.profileImageUrl");
			if (node.TryGetProperty("avatarFrame", out member))
				value.AvatarFrame = HaivenJsonRead.NullableString(member, "ChatMessageSubmissionMessageAuthor.avatarFrame");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChatMessageSubmissionMessageAuthor value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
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
			else
			{
				writer.WritePropertyName("profileImageUrl");
				writer.WriteNull();
			}
			if (value.AvatarFrame != null)
			{
				writer.WritePropertyName("avatarFrame");
				writer.WriteString(value.AvatarFrame);
			}
			writer.WriteEndObject();
		}

		internal static ChatMessageSubmissionMessage ReadChatMessageSubmissionMessage(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChatMessageSubmissionMessage();
			IHaivenJsonNode member;
			if (node.TryGetProperty("authorId", out member))
				value.AuthorId = HaivenJsonRead.NullableString(member, "ChatMessageSubmissionMessage.authorId");
			if (node.TryGetProperty("author", out member))
				value.Author = HaivenJsonRead.OrNull<ChatMessageSubmissionMessageAuthor>(member, "ChatMessageSubmissionMessage.author", ReadChatMessageSubmissionMessageAuthor);
			if (node.TryGetProperty("channelId", out member))
				value.ChannelId = HaivenJsonRead.String(member, "ChatMessageSubmissionMessage.channelId");
			else
				throw HaivenJsonRead.Missing("ChatMessageSubmissionMessage.channelId");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "ChatMessageSubmissionMessage.id");
			else
				throw HaivenJsonRead.Missing("ChatMessageSubmissionMessage.id");
			if (node.TryGetProperty("clientMessageId", out member))
				value.ClientMessageId = HaivenJsonRead.NullableString(member, "ChatMessageSubmissionMessage.clientMessageId");
			if (node.TryGetProperty("parentMessageId", out member))
				value.ParentMessageId = HaivenJsonRead.NullableString(member, "ChatMessageSubmissionMessage.parentMessageId");
			if (node.TryGetProperty("content", out member))
				value.Content = HaivenJsonRead.NullableString(member, "ChatMessageSubmissionMessage.content");
			if (node.TryGetProperty("customEmoji", out member))
				value.CustomEmoji = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.Array<ChatMessageSubmissionMessageCustomEmojiItem>(member, "ChatMessageSubmissionMessage.customEmoji", ReadChatMessageSubmissionMessageCustomEmojiItem);
			if (node.TryGetProperty("createdAt", out member))
				value.CreatedAt = HaivenJsonRead.NullableString(member, "ChatMessageSubmissionMessage.createdAt");
			if (node.TryGetProperty("updatedAt", out member))
				value.UpdatedAt = HaivenJsonRead.NullableString(member, "ChatMessageSubmissionMessage.updatedAt");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChatMessageSubmissionMessage value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.AuthorId != null)
			{
				writer.WritePropertyName("authorId");
				writer.WriteString(value.AuthorId);
			}
			if (value.Author != null)
			{
				writer.WritePropertyName("author");
				Write(writer, value.Author, codec);
			}
			if (value.ChannelId != null)
			{
				writer.WritePropertyName("channelId");
				writer.WriteString(value.ChannelId);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.ClientMessageId != null)
			{
				writer.WritePropertyName("clientMessageId");
				writer.WriteString(value.ClientMessageId);
			}
			if (value.ParentMessageId != null)
			{
				writer.WritePropertyName("parentMessageId");
				writer.WriteString(value.ParentMessageId);
			}
			if (value.Content != null)
			{
				writer.WritePropertyName("content");
				writer.WriteString(value.Content);
			}
			if (value.CustomEmoji != null)
			{
				writer.WritePropertyName("customEmoji");
				writer.WriteStartArray();
				foreach (var item in value.CustomEmoji)
				{
					Write(writer, item, codec);
				}
				writer.WriteEndArray();
			}
			if (value.CreatedAt != null)
			{
				writer.WritePropertyName("createdAt");
				writer.WriteString(value.CreatedAt);
			}
			if (value.UpdatedAt != null)
			{
				writer.WritePropertyName("updatedAt");
				writer.WriteString(value.UpdatedAt);
			}
			writer.WriteEndObject();
		}

		internal static ChatMessageSubmission ReadChatMessageSubmission(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChatMessageSubmission();
			IHaivenJsonNode member;
			if (node.TryGetProperty("message", out member))
				value.Message = HaivenJsonRead.OrNull<ChatMessageSubmissionMessage>(member, "ChatMessageSubmission.message", ReadChatMessageSubmissionMessage);
			else
				throw HaivenJsonRead.Missing("ChatMessageSubmission.message");
			if (node.TryGetProperty("moderationState", out member))
				value.ModerationState = HaivenJsonRead.String(member, "ChatMessageSubmission.moderationState");
			else
				throw HaivenJsonRead.Missing("ChatMessageSubmission.moderationState");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChatMessageSubmission value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Message != null)
			{
				writer.WritePropertyName("message");
				Write(writer, value.Message, codec);
			}
			if (value.ModerationState != null)
			{
				writer.WritePropertyName("moderationState");
				writer.WriteString(value.ModerationState);
			}
			writer.WriteEndObject();
		}

		internal static ChatMessageCustomEmojiItem ReadChatMessageCustomEmojiItem(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChatMessageCustomEmojiItem();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "ChatMessageCustomEmojiItem.id");
			else
				throw HaivenJsonRead.Missing("ChatMessageCustomEmojiItem.id");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.String(member, "ChatMessageCustomEmojiItem.name");
			else
				throw HaivenJsonRead.Missing("ChatMessageCustomEmojiItem.name");
			if (node.TryGetProperty("imageUrl", out member))
				value.ImageUrl = HaivenJsonRead.String(member, "ChatMessageCustomEmojiItem.imageUrl");
			else
				throw HaivenJsonRead.Missing("ChatMessageCustomEmojiItem.imageUrl");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChatMessageCustomEmojiItem value, IHaivenJsonCodec codec)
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
			if (value.ImageUrl != null)
			{
				writer.WritePropertyName("imageUrl");
				writer.WriteString(value.ImageUrl);
			}
			writer.WriteEndObject();
		}

		internal static ChatMessageAuthor ReadChatMessageAuthor(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChatMessageAuthor();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "ChatMessageAuthor.id");
			else
				throw HaivenJsonRead.Missing("ChatMessageAuthor.id");
			if (node.TryGetProperty("username", out member))
				value.Username = HaivenJsonRead.String(member, "ChatMessageAuthor.username");
			else
				throw HaivenJsonRead.Missing("ChatMessageAuthor.username");
			if (node.TryGetProperty("displayName", out member))
				value.DisplayName = HaivenJsonRead.String(member, "ChatMessageAuthor.displayName");
			else
				throw HaivenJsonRead.Missing("ChatMessageAuthor.displayName");
			if (node.TryGetProperty("profileImageUrl", out member))
				value.ProfileImageUrl = HaivenJsonRead.NullableString(member, "ChatMessageAuthor.profileImageUrl");
			else
				throw HaivenJsonRead.Missing("ChatMessageAuthor.profileImageUrl");
			if (node.TryGetProperty("avatarFrame", out member))
				value.AvatarFrame = HaivenJsonRead.NullableString(member, "ChatMessageAuthor.avatarFrame");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChatMessageAuthor value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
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
			else
			{
				writer.WritePropertyName("profileImageUrl");
				writer.WriteNull();
			}
			if (value.AvatarFrame != null)
			{
				writer.WritePropertyName("avatarFrame");
				writer.WriteString(value.AvatarFrame);
			}
			writer.WriteEndObject();
		}

		internal static ChatMessage ReadChatMessage(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChatMessage();
			IHaivenJsonNode member;
			if (node.TryGetProperty("authorId", out member))
				value.AuthorId = HaivenJsonRead.NullableString(member, "ChatMessage.authorId");
			if (node.TryGetProperty("author", out member))
				value.Author = HaivenJsonRead.OrNull<ChatMessageAuthor>(member, "ChatMessage.author", ReadChatMessageAuthor);
			if (node.TryGetProperty("channelId", out member))
				value.ChannelId = HaivenJsonRead.String(member, "ChatMessage.channelId");
			else
				throw HaivenJsonRead.Missing("ChatMessage.channelId");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "ChatMessage.id");
			else
				throw HaivenJsonRead.Missing("ChatMessage.id");
			if (node.TryGetProperty("clientMessageId", out member))
				value.ClientMessageId = HaivenJsonRead.NullableString(member, "ChatMessage.clientMessageId");
			if (node.TryGetProperty("parentMessageId", out member))
				value.ParentMessageId = HaivenJsonRead.NullableString(member, "ChatMessage.parentMessageId");
			if (node.TryGetProperty("content", out member))
				value.Content = HaivenJsonRead.NullableString(member, "ChatMessage.content");
			if (node.TryGetProperty("customEmoji", out member))
				value.CustomEmoji = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.Array<ChatMessageCustomEmojiItem>(member, "ChatMessage.customEmoji", ReadChatMessageCustomEmojiItem);
			if (node.TryGetProperty("createdAt", out member))
				value.CreatedAt = HaivenJsonRead.NullableString(member, "ChatMessage.createdAt");
			if (node.TryGetProperty("updatedAt", out member))
				value.UpdatedAt = HaivenJsonRead.NullableString(member, "ChatMessage.updatedAt");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChatMessage value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.AuthorId != null)
			{
				writer.WritePropertyName("authorId");
				writer.WriteString(value.AuthorId);
			}
			if (value.Author != null)
			{
				writer.WritePropertyName("author");
				Write(writer, value.Author, codec);
			}
			if (value.ChannelId != null)
			{
				writer.WritePropertyName("channelId");
				writer.WriteString(value.ChannelId);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.ClientMessageId != null)
			{
				writer.WritePropertyName("clientMessageId");
				writer.WriteString(value.ClientMessageId);
			}
			if (value.ParentMessageId != null)
			{
				writer.WritePropertyName("parentMessageId");
				writer.WriteString(value.ParentMessageId);
			}
			if (value.Content != null)
			{
				writer.WritePropertyName("content");
				writer.WriteString(value.Content);
			}
			if (value.CustomEmoji != null)
			{
				writer.WritePropertyName("customEmoji");
				writer.WriteStartArray();
				foreach (var item in value.CustomEmoji)
				{
					Write(writer, item, codec);
				}
				writer.WriteEndArray();
			}
			if (value.CreatedAt != null)
			{
				writer.WritePropertyName("createdAt");
				writer.WriteString(value.CreatedAt);
			}
			if (value.UpdatedAt != null)
			{
				writer.WritePropertyName("updatedAt");
				writer.WriteString(value.UpdatedAt);
			}
			writer.WriteEndObject();
		}

		internal static ChatSendRequest ReadChatSendRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChatSendRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("channelId", out member))
				value.ChannelId = HaivenJsonRead.String(member, "ChatSendRequest.channelId");
			else
				throw HaivenJsonRead.Missing("ChatSendRequest.channelId");
			if (node.TryGetProperty("parentMessageId", out member))
				value.ParentMessageId = HaivenJsonRead.NullableString(member, "ChatSendRequest.parentMessageId");
			if (node.TryGetProperty("clientMessageId", out member))
				value.ClientMessageId = HaivenJsonRead.NullableString(member, "ChatSendRequest.clientMessageId");
			if (node.TryGetProperty("content", out member))
				value.Content = HaivenJsonRead.String(member, "ChatSendRequest.content");
			else
				throw HaivenJsonRead.Missing("ChatSendRequest.content");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChatSendRequest value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.ChannelId != null)
			{
				writer.WritePropertyName("channelId");
				writer.WriteString(value.ChannelId);
			}
			if (value.ParentMessageId != null)
			{
				writer.WritePropertyName("parentMessageId");
				writer.WriteString(value.ParentMessageId);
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
			writer.WriteEndObject();
		}

		internal static ChatTyping ReadChatTyping(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ChatTyping();
			IHaivenJsonNode member;
			if (node.TryGetProperty("channelId", out member))
				value.ChannelId = HaivenJsonRead.String(member, "ChatTyping.channelId");
			else
				throw HaivenJsonRead.Missing("ChatTyping.channelId");
			if (node.TryGetProperty("userId", out member))
				value.UserId = HaivenJsonRead.NullableString(member, "ChatTyping.userId");
			if (node.TryGetProperty("isTyping", out member))
				value.IsTyping = HaivenJsonRead.Boolean(member, "ChatTyping.isTyping");
			else
				throw HaivenJsonRead.Missing("ChatTyping.isTyping");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ChatTyping value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.ChannelId != null)
			{
				writer.WritePropertyName("channelId");
				writer.WriteString(value.ChannelId);
			}
			if (value.UserId != null)
			{
				writer.WritePropertyName("userId");
				writer.WriteString(value.UserId);
			}
			writer.WritePropertyName("isTyping");
			writer.WriteBoolean(value.IsTyping);
			writer.WriteEndObject();
		}

		internal static ContentSafetyInput ReadContentSafetyInput(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ContentSafetyInput();
			IHaivenJsonNode member;
			if (node.TryGetProperty("signal_type", out member))
				value.SignalType = HaivenJsonRead.String(member, "ContentSafetyInput.signal_type");
			else
				throw HaivenJsonRead.Missing("ContentSafetyInput.signal_type");
			if (node.TryGetProperty("subject_ref", out member))
				value.SubjectRef = HaivenJsonRead.String(member, "ContentSafetyInput.subject_ref");
			else
				throw HaivenJsonRead.Missing("ContentSafetyInput.subject_ref");
			if (node.TryGetProperty("fused_severity", out member))
				value.FusedSeverity = HaivenJsonRead.Any(member);
			else
				throw HaivenJsonRead.Missing("ContentSafetyInput.fused_severity");
			if (node.TryGetProperty("fused_confidence", out member))
				value.FusedConfidence = HaivenJsonRead.Double(member, "ContentSafetyInput.fused_confidence");
			else
				throw HaivenJsonRead.Missing("ContentSafetyInput.fused_confidence");
			if (node.TryGetProperty("policy_runtime_summary", out member))
				value.PolicyRuntimeSummary = member.Kind == HaivenJsonKind.Object ? member : throw HaivenJsonRead.Expected("an object", member, "ContentSafetyInput.policy_runtime_summary");
			else
				throw HaivenJsonRead.Missing("ContentSafetyInput.policy_runtime_summary");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ContentSafetyInput value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.SignalType != null)
			{
				writer.WritePropertyName("signal_type");
				writer.WriteString(value.SignalType);
			}
			if (value.SubjectRef != null)
			{
				writer.WritePropertyName("subject_ref");
				writer.WriteString(value.SubjectRef);
			}
			writer.WritePropertyName("fused_severity");
			HaivenJsonWrite.Value(writer, value.FusedSeverity, codec);
			writer.WritePropertyName("fused_confidence");
			writer.WriteNumber(value.FusedConfidence);
			{
				var objectJson = codec.Write(probe => HaivenJsonWrite.Value(probe, value.PolicyRuntimeSummary, codec));
				var objectNode = codec.Parse(objectJson);
				if (objectNode.Kind != HaivenJsonKind.Object)
					throw new HaivenJsonException("haiven: ContentSafetyInput.policy_runtime_summary: expected an object");
				writer.WritePropertyName("policy_runtime_summary");
				writer.WriteNode(objectNode);
			}
			writer.WriteEndObject();
		}

		internal static DepotBuildLaunch ReadDepotBuildLaunch(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new DepotBuildLaunch();
			IHaivenJsonNode member;
			if (node.TryGetProperty("executable", out member))
				value.Executable = HaivenJsonRead.String(member, "DepotBuildLaunch.executable");
			else
				throw HaivenJsonRead.Missing("DepotBuildLaunch.executable");
			if (node.TryGetProperty("arguments", out member))
				value.Arguments = HaivenJsonRead.Array<string>(member, "DepotBuildLaunch.arguments", HaivenJsonRead.String);
			else
				throw HaivenJsonRead.Missing("DepotBuildLaunch.arguments");
			if (node.TryGetProperty("working_folder", out member))
				value.WorkingFolder = HaivenJsonRead.NullableString(member, "DepotBuildLaunch.working_folder");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, DepotBuildLaunch value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Executable != null)
			{
				writer.WritePropertyName("executable");
				writer.WriteString(value.Executable);
			}
			if (value.Arguments != null)
			{
				writer.WritePropertyName("arguments");
				writer.WriteStartArray();
				foreach (var item in value.Arguments)
				{
					writer.WriteString(item);
				}
				writer.WriteEndArray();
			}
			if (value.WorkingFolder != null)
			{
				writer.WritePropertyName("working_folder");
				writer.WriteString(value.WorkingFolder);
			}
			writer.WriteEndObject();
		}

		internal static DepotBuild ReadDepotBuild(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new DepotBuild();
			IHaivenJsonNode member;
			if (node.TryGetProperty("schema_name", out member))
				value.SchemaName = HaivenJsonRead.Any(member);
			else
				throw HaivenJsonRead.Missing("DepotBuild.schema_name");
			if (node.TryGetProperty("schema_version", out member))
				value.SchemaVersion = HaivenJsonRead.Any(member);
			else
				throw HaivenJsonRead.Missing("DepotBuild.schema_version");
			if (node.TryGetProperty("game_id", out member))
				value.GameId = HaivenJsonRead.String(member, "DepotBuild.game_id");
			else
				throw HaivenJsonRead.Missing("DepotBuild.game_id");
			if (node.TryGetProperty("depot", out member))
				value.Depot = HaivenJsonRead.String(member, "DepotBuild.depot");
			else
				throw HaivenJsonRead.Missing("DepotBuild.depot");
			if (node.TryGetProperty("manifest_id", out member))
				value.ManifestId = HaivenJsonRead.String(member, "DepotBuild.manifest_id");
			else
				throw HaivenJsonRead.Missing("DepotBuild.manifest_id");
			if (node.TryGetProperty("launch", out member))
				value.Launch = HaivenJsonRead.OrNull<DepotBuildLaunch>(member, "DepotBuild.launch", ReadDepotBuildLaunch);
			else
				throw HaivenJsonRead.Missing("DepotBuild.launch");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, DepotBuild value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("schema_name");
			HaivenJsonWrite.Value(writer, value.SchemaName, codec);
			writer.WritePropertyName("schema_version");
			HaivenJsonWrite.Value(writer, value.SchemaVersion, codec);
			if (value.GameId != null)
			{
				writer.WritePropertyName("game_id");
				writer.WriteString(value.GameId);
			}
			if (value.Depot != null)
			{
				writer.WritePropertyName("depot");
				writer.WriteString(value.Depot);
			}
			if (value.ManifestId != null)
			{
				writer.WritePropertyName("manifest_id");
				writer.WriteString(value.ManifestId);
			}
			if (value.Launch != null)
			{
				writer.WritePropertyName("launch");
				Write(writer, value.Launch, codec);
			}
			writer.WriteEndObject();
		}

		internal static EntitlementsUpdated ReadEntitlementsUpdated(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new EntitlementsUpdated();
			IHaivenJsonNode member;
			if (node.TryGetProperty("projectionVersion", out member))
				value.ProjectionVersion = HaivenJsonRead.Int32(member, "EntitlementsUpdated.projectionVersion");
			else
				throw HaivenJsonRead.Missing("EntitlementsUpdated.projectionVersion");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, EntitlementsUpdated value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("projectionVersion");
			writer.WriteNumber(value.ProjectionVersion);
			writer.WriteEndObject();
		}

		internal static ErrorGuidanceMapItem ReadErrorGuidanceMapItem(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ErrorGuidanceMapItem();
			IHaivenJsonNode member;
			if (node.TryGetProperty("surface", out member))
				value.Surface = HaivenJsonRead.String(member, "ErrorGuidanceMapItem.surface");
			else
				throw HaivenJsonRead.Missing("ErrorGuidanceMapItem.surface");
			if (node.TryGetProperty("code", out member))
				value.Code = HaivenJsonRead.String(member, "ErrorGuidanceMapItem.code");
			else
				throw HaivenJsonRead.Missing("ErrorGuidanceMapItem.code");
			if (node.TryGetProperty("reason", out member))
				value.Reason = HaivenJsonRead.NullableString(member, "ErrorGuidanceMapItem.reason");
			if (node.TryGetProperty("guidance", out member))
				value.Guidance = HaivenJsonRead.String(member, "ErrorGuidanceMapItem.guidance");
			else
				throw HaivenJsonRead.Missing("ErrorGuidanceMapItem.guidance");
			if (node.TryGetProperty("via", out member))
				value.Via = HaivenJsonRead.String(member, "ErrorGuidanceMapItem.via");
			else
				throw HaivenJsonRead.Missing("ErrorGuidanceMapItem.via");
			if (node.TryGetProperty("category", out member))
				value.Category = HaivenJsonRead.NullableString(member, "ErrorGuidanceMapItem.category");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ErrorGuidanceMapItem value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Surface != null)
			{
				writer.WritePropertyName("surface");
				writer.WriteString(value.Surface);
			}
			if (value.Code != null)
			{
				writer.WritePropertyName("code");
				writer.WriteString(value.Code);
			}
			if (value.Reason != null)
			{
				writer.WritePropertyName("reason");
				writer.WriteString(value.Reason);
			}
			if (value.Guidance != null)
			{
				writer.WritePropertyName("guidance");
				writer.WriteString(value.Guidance);
			}
			if (value.Via != null)
			{
				writer.WritePropertyName("via");
				writer.WriteString(value.Via);
			}
			if (value.Category != null)
			{
				writer.WritePropertyName("category");
				writer.WriteString(value.Category);
			}
			writer.WriteEndObject();
		}

		internal static ErrorGuidanceRecordsItemTombstone ReadErrorGuidanceRecordsItemTombstone(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ErrorGuidanceRecordsItemTombstone();
			IHaivenJsonNode member;
			if (node.TryGetProperty("reason", out member))
				value.Reason = HaivenJsonRead.String(member, "ErrorGuidanceRecordsItemTombstone.reason");
			else
				throw HaivenJsonRead.Missing("ErrorGuidanceRecordsItemTombstone.reason");
			if (node.TryGetProperty("replaced_by", out member))
				value.ReplacedBy = HaivenJsonRead.NullableString(member, "ErrorGuidanceRecordsItemTombstone.replaced_by");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ErrorGuidanceRecordsItemTombstone value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Reason != null)
			{
				writer.WritePropertyName("reason");
				writer.WriteString(value.Reason);
			}
			if (value.ReplacedBy != null)
			{
				writer.WritePropertyName("replaced_by");
				writer.WriteString(value.ReplacedBy);
			}
			writer.WriteEndObject();
		}

		internal static ErrorGuidanceRecordsItem ReadErrorGuidanceRecordsItem(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ErrorGuidanceRecordsItem();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "ErrorGuidanceRecordsItem.id");
			else
				throw HaivenJsonRead.Missing("ErrorGuidanceRecordsItem.id");
			if (node.TryGetProperty("what", out member))
				value.What = HaivenJsonRead.String(member, "ErrorGuidanceRecordsItem.what");
			else
				throw HaivenJsonRead.Missing("ErrorGuidanceRecordsItem.what");
			if (node.TryGetProperty("cause", out member))
				value.Cause = HaivenJsonRead.String(member, "ErrorGuidanceRecordsItem.cause");
			else
				throw HaivenJsonRead.Missing("ErrorGuidanceRecordsItem.cause");
			if (node.TryGetProperty("next_step", out member))
				value.NextStep = HaivenJsonRead.String(member, "ErrorGuidanceRecordsItem.next_step");
			else
				throw HaivenJsonRead.Missing("ErrorGuidanceRecordsItem.next_step");
			if (node.TryGetProperty("action", out member))
				value.Action = HaivenJsonRead.String(member, "ErrorGuidanceRecordsItem.action");
			else
				throw HaivenJsonRead.Missing("ErrorGuidanceRecordsItem.action");
			if (node.TryGetProperty("docs", out member))
				value.Docs = HaivenJsonRead.String(member, "ErrorGuidanceRecordsItem.docs");
			else
				throw HaivenJsonRead.Missing("ErrorGuidanceRecordsItem.docs");
			if (node.TryGetProperty("cli", out member))
				value.Cli = HaivenJsonRead.NullableString(member, "ErrorGuidanceRecordsItem.cli");
			if (node.TryGetProperty("studio", out member))
				value.Studio = HaivenJsonRead.NullableString(member, "ErrorGuidanceRecordsItem.studio");
			if (node.TryGetProperty("tombstone", out member))
				value.Tombstone = HaivenJsonRead.OrNull<ErrorGuidanceRecordsItemTombstone>(member, "ErrorGuidanceRecordsItem.tombstone", ReadErrorGuidanceRecordsItemTombstone);
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ErrorGuidanceRecordsItem value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.What != null)
			{
				writer.WritePropertyName("what");
				writer.WriteString(value.What);
			}
			if (value.Cause != null)
			{
				writer.WritePropertyName("cause");
				writer.WriteString(value.Cause);
			}
			if (value.NextStep != null)
			{
				writer.WritePropertyName("next_step");
				writer.WriteString(value.NextStep);
			}
			if (value.Action != null)
			{
				writer.WritePropertyName("action");
				writer.WriteString(value.Action);
			}
			if (value.Docs != null)
			{
				writer.WritePropertyName("docs");
				writer.WriteString(value.Docs);
			}
			if (value.Cli != null)
			{
				writer.WritePropertyName("cli");
				writer.WriteString(value.Cli);
			}
			if (value.Studio != null)
			{
				writer.WritePropertyName("studio");
				writer.WriteString(value.Studio);
			}
			if (value.Tombstone != null)
			{
				writer.WritePropertyName("tombstone");
				Write(writer, value.Tombstone, codec);
			}
			writer.WriteEndObject();
		}

		internal static ErrorGuidanceCategoriesItem ReadErrorGuidanceCategoriesItem(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ErrorGuidanceCategoriesItem();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "ErrorGuidanceCategoriesItem.id");
			else
				throw HaivenJsonRead.Missing("ErrorGuidanceCategoriesItem.id");
			if (node.TryGetProperty("guidance", out member))
				value.Guidance = HaivenJsonRead.String(member, "ErrorGuidanceCategoriesItem.guidance");
			else
				throw HaivenJsonRead.Missing("ErrorGuidanceCategoriesItem.guidance");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ErrorGuidanceCategoriesItem value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Guidance != null)
			{
				writer.WritePropertyName("guidance");
				writer.WriteString(value.Guidance);
			}
			writer.WriteEndObject();
		}

		internal static ErrorGuidance ReadErrorGuidance(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new ErrorGuidance();
			IHaivenJsonNode member;
			if (node.TryGetProperty("guidance_version", out member))
				value.GuidanceVersion = HaivenJsonRead.Any(member);
			else
				throw HaivenJsonRead.Missing("ErrorGuidance.guidance_version");
			if (node.TryGetProperty("fallback", out member))
				value.Fallback = HaivenJsonRead.String(member, "ErrorGuidance.fallback");
			else
				throw HaivenJsonRead.Missing("ErrorGuidance.fallback");
			if (node.TryGetProperty("categories", out member))
				value.Categories = HaivenJsonRead.Array<ErrorGuidanceCategoriesItem>(member, "ErrorGuidance.categories", ReadErrorGuidanceCategoriesItem);
			else
				throw HaivenJsonRead.Missing("ErrorGuidance.categories");
			if (node.TryGetProperty("records", out member))
				value.Records = HaivenJsonRead.Array<ErrorGuidanceRecordsItem>(member, "ErrorGuidance.records", ReadErrorGuidanceRecordsItem);
			else
				throw HaivenJsonRead.Missing("ErrorGuidance.records");
			if (node.TryGetProperty("map", out member))
				value.Map = HaivenJsonRead.Array<ErrorGuidanceMapItem>(member, "ErrorGuidance.map", ReadErrorGuidanceMapItem);
			else
				throw HaivenJsonRead.Missing("ErrorGuidance.map");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, ErrorGuidance value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("guidance_version");
			HaivenJsonWrite.Value(writer, value.GuidanceVersion, codec);
			if (value.Fallback != null)
			{
				writer.WritePropertyName("fallback");
				writer.WriteString(value.Fallback);
			}
			if (value.Categories != null)
			{
				writer.WritePropertyName("categories");
				writer.WriteStartArray();
				foreach (var item in value.Categories)
				{
					Write(writer, item, codec);
				}
				writer.WriteEndArray();
			}
			if (value.Records != null)
			{
				writer.WritePropertyName("records");
				writer.WriteStartArray();
				foreach (var item in value.Records)
				{
					Write(writer, item, codec);
				}
				writer.WriteEndArray();
			}
			if (value.Map != null)
			{
				writer.WritePropertyName("map");
				writer.WriteStartArray();
				foreach (var item in value.Map)
				{
					Write(writer, item, codec);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static FriendRelationshipPresenceStatusEmoji ReadFriendRelationshipPresenceStatusEmoji(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new FriendRelationshipPresenceStatusEmoji();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.NullableString(member, "FriendRelationshipPresenceStatusEmoji.id");
			else
				throw HaivenJsonRead.Missing("FriendRelationshipPresenceStatusEmoji.id");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.String(member, "FriendRelationshipPresenceStatusEmoji.name");
			else
				throw HaivenJsonRead.Missing("FriendRelationshipPresenceStatusEmoji.name");
			if (node.TryGetProperty("imageUrl", out member))
				value.ImageUrl = HaivenJsonRead.NullableString(member, "FriendRelationshipPresenceStatusEmoji.imageUrl");
			else
				throw HaivenJsonRead.Missing("FriendRelationshipPresenceStatusEmoji.imageUrl");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, FriendRelationshipPresenceStatusEmoji value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			else
			{
				writer.WritePropertyName("id");
				writer.WriteNull();
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.ImageUrl != null)
			{
				writer.WritePropertyName("imageUrl");
				writer.WriteString(value.ImageUrl);
			}
			else
			{
				writer.WritePropertyName("imageUrl");
				writer.WriteNull();
			}
			writer.WriteEndObject();
		}

		internal static FriendRelationshipPresenceStatus ReadFriendRelationshipPresenceStatus(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new FriendRelationshipPresenceStatus();
			IHaivenJsonNode member;
			if (node.TryGetProperty("emoji", out member))
				value.Emoji = HaivenJsonRead.OrNull<FriendRelationshipPresenceStatusEmoji>(member, "FriendRelationshipPresenceStatus.emoji", ReadFriendRelationshipPresenceStatusEmoji);
			else
				throw HaivenJsonRead.Missing("FriendRelationshipPresenceStatus.emoji");
			if (node.TryGetProperty("text", out member))
				value.Text = HaivenJsonRead.String(member, "FriendRelationshipPresenceStatus.text");
			else
				throw HaivenJsonRead.Missing("FriendRelationshipPresenceStatus.text");
			if (node.TryGetProperty("expiresAt", out member))
				value.ExpiresAt = HaivenJsonRead.String(member, "FriendRelationshipPresenceStatus.expiresAt");
			else
				throw HaivenJsonRead.Missing("FriendRelationshipPresenceStatus.expiresAt");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, FriendRelationshipPresenceStatus value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Emoji != null)
			{
				writer.WritePropertyName("emoji");
				Write(writer, value.Emoji, codec);
			}
			if (value.Text != null)
			{
				writer.WritePropertyName("text");
				writer.WriteString(value.Text);
			}
			if (value.ExpiresAt != null)
			{
				writer.WritePropertyName("expiresAt");
				writer.WriteString(value.ExpiresAt);
			}
			writer.WriteEndObject();
		}

		internal static FriendRelationshipPresenceAvailability ReadFriendRelationshipPresenceAvailability(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new FriendRelationshipPresenceAvailability();
			IHaivenJsonNode member;
			if (node.TryGetProperty("state", out member))
				value.State = HaivenJsonRead.String(member, "FriendRelationshipPresenceAvailability.state");
			else
				throw HaivenJsonRead.Missing("FriendRelationshipPresenceAvailability.state");
			if (node.TryGetProperty("expiresAt", out member))
				value.ExpiresAt = HaivenJsonRead.String(member, "FriendRelationshipPresenceAvailability.expiresAt");
			else
				throw HaivenJsonRead.Missing("FriendRelationshipPresenceAvailability.expiresAt");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, FriendRelationshipPresenceAvailability value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.State != null)
			{
				writer.WritePropertyName("state");
				writer.WriteString(value.State);
			}
			if (value.ExpiresAt != null)
			{
				writer.WritePropertyName("expiresAt");
				writer.WriteString(value.ExpiresAt);
			}
			writer.WriteEndObject();
		}

		internal static FriendRelationshipPresence ReadFriendRelationshipPresence(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new FriendRelationshipPresence();
			IHaivenJsonNode member;
			if (node.TryGetProperty("userId", out member))
				value.UserId = HaivenJsonRead.String(member, "FriendRelationshipPresence.userId");
			else
				throw HaivenJsonRead.Missing("FriendRelationshipPresence.userId");
			if (node.TryGetProperty("availability", out member))
				value.Availability = HaivenJsonRead.OrNull<FriendRelationshipPresenceAvailability>(member, "FriendRelationshipPresence.availability", ReadFriendRelationshipPresenceAvailability);
			else
				throw HaivenJsonRead.Missing("FriendRelationshipPresence.availability");
			if (node.TryGetProperty("status", out member))
				value.Status = HaivenJsonRead.OrNull<FriendRelationshipPresenceStatus>(member, "FriendRelationshipPresence.status", ReadFriendRelationshipPresenceStatus);
			else
				throw HaivenJsonRead.Missing("FriendRelationshipPresence.status");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, FriendRelationshipPresence value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.UserId != null)
			{
				writer.WritePropertyName("userId");
				writer.WriteString(value.UserId);
			}
			if (value.Availability != null)
			{
				writer.WritePropertyName("availability");
				Write(writer, value.Availability, codec);
			}
			if (value.Status != null)
			{
				writer.WritePropertyName("status");
				Write(writer, value.Status, codec);
			}
			writer.WriteEndObject();
		}

		internal static FriendRelationship ReadFriendRelationship(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new FriendRelationship();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "FriendRelationship.id");
			else
				throw HaivenJsonRead.Missing("FriendRelationship.id");
			if (node.TryGetProperty("friendId", out member))
				value.FriendId = HaivenJsonRead.String(member, "FriendRelationship.friendId");
			else
				throw HaivenJsonRead.Missing("FriendRelationship.friendId");
			if (node.TryGetProperty("username", out member))
				value.Username = HaivenJsonRead.String(member, "FriendRelationship.username");
			else
				throw HaivenJsonRead.Missing("FriendRelationship.username");
			if (node.TryGetProperty("displayName", out member))
				value.DisplayName = HaivenJsonRead.String(member, "FriendRelationship.displayName");
			else
				throw HaivenJsonRead.Missing("FriendRelationship.displayName");
			if (node.TryGetProperty("profileImageUrl", out member))
				value.ProfileImageUrl = HaivenJsonRead.String(member, "FriendRelationship.profileImageUrl");
			else
				throw HaivenJsonRead.Missing("FriendRelationship.profileImageUrl");
			if (node.TryGetProperty("avatarFrame", out member))
				value.AvatarFrame = HaivenJsonRead.String(member, "FriendRelationship.avatarFrame");
			else
				throw HaivenJsonRead.Missing("FriendRelationship.avatarFrame");
			if (node.TryGetProperty("createdAt", out member))
				value.CreatedAt = HaivenJsonRead.String(member, "FriendRelationship.createdAt");
			else
				throw HaivenJsonRead.Missing("FriendRelationship.createdAt");
			if (node.TryGetProperty("sortOrder", out member))
				value.SortOrder = HaivenJsonRead.Int32(member, "FriendRelationship.sortOrder");
			else
				throw HaivenJsonRead.Missing("FriendRelationship.sortOrder");
			if (node.TryGetProperty("favorite", out member))
				value.Favorite = HaivenJsonRead.Boolean(member, "FriendRelationship.favorite");
			else
				throw HaivenJsonRead.Missing("FriendRelationship.favorite");
			if (node.TryGetProperty("presence", out member))
				value.Presence = HaivenJsonRead.OrNull<FriendRelationshipPresence>(member, "FriendRelationship.presence", ReadFriendRelationshipPresence);
			else
				throw HaivenJsonRead.Missing("FriendRelationship.presence");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, FriendRelationship value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.FriendId != null)
			{
				writer.WritePropertyName("friendId");
				writer.WriteString(value.FriendId);
			}
			if (value.Username != null)
			{
				writer.WritePropertyName("username");
				writer.WriteString(value.Username);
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
			writer.WritePropertyName("sortOrder");
			writer.WriteNumber(value.SortOrder);
			writer.WritePropertyName("favorite");
			writer.WriteBoolean(value.Favorite);
			if (value.Presence != null)
			{
				writer.WritePropertyName("presence");
				Write(writer, value.Presence, codec);
			}
			writer.WriteEndObject();
		}

		internal static FriendRemoved ReadFriendRemoved(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new FriendRemoved();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "FriendRemoved.id");
			else
				throw HaivenJsonRead.Missing("FriendRemoved.id");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, FriendRemoved value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			writer.WriteEndObject();
		}

		internal static FriendRequest ReadFriendRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new FriendRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "FriendRequest.id");
			else
				throw HaivenJsonRead.Missing("FriendRequest.id");
			if (node.TryGetProperty("friendId", out member))
				value.FriendId = HaivenJsonRead.String(member, "FriendRequest.friendId");
			else
				throw HaivenJsonRead.Missing("FriendRequest.friendId");
			if (node.TryGetProperty("username", out member))
				value.Username = HaivenJsonRead.String(member, "FriendRequest.username");
			else
				throw HaivenJsonRead.Missing("FriendRequest.username");
			if (node.TryGetProperty("displayName", out member))
				value.DisplayName = HaivenJsonRead.String(member, "FriendRequest.displayName");
			else
				throw HaivenJsonRead.Missing("FriendRequest.displayName");
			if (node.TryGetProperty("profileImageUrl", out member))
				value.ProfileImageUrl = HaivenJsonRead.String(member, "FriendRequest.profileImageUrl");
			else
				throw HaivenJsonRead.Missing("FriendRequest.profileImageUrl");
			if (node.TryGetProperty("avatarFrame", out member))
				value.AvatarFrame = HaivenJsonRead.String(member, "FriendRequest.avatarFrame");
			else
				throw HaivenJsonRead.Missing("FriendRequest.avatarFrame");
			if (node.TryGetProperty("createdAt", out member))
				value.CreatedAt = HaivenJsonRead.String(member, "FriendRequest.createdAt");
			else
				throw HaivenJsonRead.Missing("FriendRequest.createdAt");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, FriendRequest value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.FriendId != null)
			{
				writer.WritePropertyName("friendId");
				writer.WriteString(value.FriendId);
			}
			if (value.Username != null)
			{
				writer.WritePropertyName("username");
				writer.WriteString(value.Username);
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
			writer.WriteEndObject();
		}

		internal static LocalSafetyAssessment ReadLocalSafetyAssessment(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new LocalSafetyAssessment();
			IHaivenJsonNode member;
			if (node.TryGetProperty("outcome", out member))
				value.Outcome = HaivenJsonRead.Any(member);
			else
				throw HaivenJsonRead.Missing("LocalSafetyAssessment.outcome");
			if (node.TryGetProperty("effective_severity", out member))
				value.EffectiveSeverity = HaivenJsonRead.Any(member);
			else
				throw HaivenJsonRead.Missing("LocalSafetyAssessment.effective_severity");
			if (node.TryGetProperty("matched_rule_id", out member))
				value.MatchedRuleId = HaivenJsonRead.String(member, "LocalSafetyAssessment.matched_rule_id");
			else
				throw HaivenJsonRead.Missing("LocalSafetyAssessment.matched_rule_id");
			if (node.TryGetProperty("default_rule_used", out member))
				value.DefaultRuleUsed = HaivenJsonRead.Boolean(member, "LocalSafetyAssessment.default_rule_used");
			else
				throw HaivenJsonRead.Missing("LocalSafetyAssessment.default_rule_used");
			if (node.TryGetProperty("bundle_sha256", out member))
				value.BundleSha256 = HaivenJsonRead.String(member, "LocalSafetyAssessment.bundle_sha256");
			else
				throw HaivenJsonRead.Missing("LocalSafetyAssessment.bundle_sha256");
			if (node.TryGetProperty("policy_version", out member))
				value.PolicyVersion = HaivenJsonRead.String(member, "LocalSafetyAssessment.policy_version");
			else
				throw HaivenJsonRead.Missing("LocalSafetyAssessment.policy_version");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, LocalSafetyAssessment value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("outcome");
			HaivenJsonWrite.Value(writer, value.Outcome, codec);
			writer.WritePropertyName("effective_severity");
			HaivenJsonWrite.Value(writer, value.EffectiveSeverity, codec);
			if (value.MatchedRuleId != null)
			{
				writer.WritePropertyName("matched_rule_id");
				writer.WriteString(value.MatchedRuleId);
			}
			writer.WritePropertyName("default_rule_used");
			writer.WriteBoolean(value.DefaultRuleUsed);
			if (value.BundleSha256 != null)
			{
				writer.WritePropertyName("bundle_sha256");
				writer.WriteString(value.BundleSha256);
			}
			if (value.PolicyVersion != null)
			{
				writer.WritePropertyName("policy_version");
				writer.WriteString(value.PolicyVersion);
			}
			writer.WriteEndObject();
		}

		internal static Motd ReadMotd(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new Motd();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "Motd.id");
			else
				throw HaivenJsonRead.Missing("Motd.id");
			if (node.TryGetProperty("title", out member))
				value.Title = HaivenJsonRead.NullableString(member, "Motd.title");
			if (node.TryGetProperty("body", out member))
				value.Body = HaivenJsonRead.String(member, "Motd.body");
			else
				throw HaivenJsonRead.Missing("Motd.body");
			if (node.TryGetProperty("url", out member))
				value.Url = HaivenJsonRead.NullableString(member, "Motd.url");
			if (node.TryGetProperty("startsAt", out member))
				value.StartsAt = HaivenJsonRead.String(member, "Motd.startsAt");
			else
				throw HaivenJsonRead.Missing("Motd.startsAt");
			if (node.TryGetProperty("endsAt", out member))
				value.EndsAt = HaivenJsonRead.NullableString(member, "Motd.endsAt");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, Motd value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Title != null)
			{
				writer.WritePropertyName("title");
				writer.WriteString(value.Title);
			}
			if (value.Body != null)
			{
				writer.WritePropertyName("body");
				writer.WriteString(value.Body);
			}
			if (value.Url != null)
			{
				writer.WritePropertyName("url");
				writer.WriteString(value.Url);
			}
			if (value.StartsAt != null)
			{
				writer.WritePropertyName("startsAt");
				writer.WriteString(value.StartsAt);
			}
			if (value.EndsAt != null)
			{
				writer.WritePropertyName("endsAt");
				writer.WriteString(value.EndsAt);
			}
			writer.WriteEndObject();
		}

		internal static NotificationDelete ReadNotificationDelete(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new NotificationDelete();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "NotificationDelete.id");
			else
				throw HaivenJsonRead.Missing("NotificationDelete.id");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, NotificationDelete value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			writer.WriteEndObject();
		}

		internal static NotificationGetRequest ReadNotificationGetRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new NotificationGetRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "NotificationGetRequest.id");
			else
				throw HaivenJsonRead.Missing("NotificationGetRequest.id");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, NotificationGetRequest value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			writer.WriteEndObject();
		}

		internal static NotificationListItem ReadNotificationListItem(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new NotificationListItem();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "NotificationListItem.id");
			else
				throw HaivenJsonRead.Missing("NotificationListItem.id");
			if (node.TryGetProperty("userId", out member))
				value.UserId = HaivenJsonRead.String(member, "NotificationListItem.userId");
			else
				throw HaivenJsonRead.Missing("NotificationListItem.userId");
			if (node.TryGetProperty("kind", out member))
				value.Kind = HaivenJsonRead.String(member, "NotificationListItem.kind");
			else
				throw HaivenJsonRead.Missing("NotificationListItem.kind");
			if (node.TryGetProperty("variety", out member))
				value.Variety = HaivenJsonRead.String(member, "NotificationListItem.variety");
			else
				throw HaivenJsonRead.Missing("NotificationListItem.variety");
			if (node.TryGetProperty("title", out member))
				value.Title = HaivenJsonRead.String(member, "NotificationListItem.title");
			else
				throw HaivenJsonRead.Missing("NotificationListItem.title");
			if (node.TryGetProperty("body", out member))
				value.Body = HaivenJsonRead.String(member, "NotificationListItem.body");
			else
				throw HaivenJsonRead.Missing("NotificationListItem.body");
			if (node.TryGetProperty("data", out member))
				value.Data = HaivenJsonRead.String(member, "NotificationListItem.data");
			else
				throw HaivenJsonRead.Missing("NotificationListItem.data");
			if (node.TryGetProperty("isRead", out member))
				value.IsRead = HaivenJsonRead.Boolean(member, "NotificationListItem.isRead");
			else
				throw HaivenJsonRead.Missing("NotificationListItem.isRead");
			if (node.TryGetProperty("createdAt", out member))
				value.CreatedAt = HaivenJsonRead.String(member, "NotificationListItem.createdAt");
			else
				throw HaivenJsonRead.Missing("NotificationListItem.createdAt");
			if (node.TryGetProperty("updatedAt", out member))
				value.UpdatedAt = HaivenJsonRead.String(member, "NotificationListItem.updatedAt");
			else
				throw HaivenJsonRead.Missing("NotificationListItem.updatedAt");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, NotificationListItem value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.UserId != null)
			{
				writer.WritePropertyName("userId");
				writer.WriteString(value.UserId);
			}
			if (value.Kind != null)
			{
				writer.WritePropertyName("kind");
				writer.WriteString(value.Kind);
			}
			if (value.Variety != null)
			{
				writer.WritePropertyName("variety");
				writer.WriteString(value.Variety);
			}
			if (value.Title != null)
			{
				writer.WritePropertyName("title");
				writer.WriteString(value.Title);
			}
			if (value.Body != null)
			{
				writer.WritePropertyName("body");
				writer.WriteString(value.Body);
			}
			if (value.Data != null)
			{
				writer.WritePropertyName("data");
				writer.WriteString(value.Data);
			}
			writer.WritePropertyName("isRead");
			writer.WriteBoolean(value.IsRead);
			if (value.CreatedAt != null)
			{
				writer.WritePropertyName("createdAt");
				writer.WriteString(value.CreatedAt);
			}
			if (value.UpdatedAt != null)
			{
				writer.WritePropertyName("updatedAt");
				writer.WriteString(value.UpdatedAt);
			}
			writer.WriteEndObject();
		}

		internal static NotificationReadRequest ReadNotificationReadRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new NotificationReadRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("kind", out member))
				value.Kind = HaivenJsonRead.String(member, "NotificationReadRequest.kind");
			else
				throw HaivenJsonRead.Missing("NotificationReadRequest.kind");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, NotificationReadRequest value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Kind != null)
			{
				writer.WritePropertyName("kind");
				writer.WriteString(value.Kind);
			}
			writer.WriteEndObject();
		}

		internal static NotificationUpdateRequest ReadNotificationUpdateRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new NotificationUpdateRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "NotificationUpdateRequest.id");
			else
				throw HaivenJsonRead.Missing("NotificationUpdateRequest.id");
			if (node.TryGetProperty("title", out member))
				value.Title = HaivenJsonRead.String(member, "NotificationUpdateRequest.title");
			else
				throw HaivenJsonRead.Missing("NotificationUpdateRequest.title");
			if (node.TryGetProperty("body", out member))
				value.Body = HaivenJsonRead.String(member, "NotificationUpdateRequest.body");
			else
				throw HaivenJsonRead.Missing("NotificationUpdateRequest.body");
			if (node.TryGetProperty("data", out member))
				value.Data = HaivenJsonRead.Any(member);
			else
				throw HaivenJsonRead.Missing("NotificationUpdateRequest.data");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, NotificationUpdateRequest value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Title != null)
			{
				writer.WritePropertyName("title");
				writer.WriteString(value.Title);
			}
			if (value.Body != null)
			{
				writer.WritePropertyName("body");
				writer.WriteString(value.Body);
			}
			writer.WritePropertyName("data");
			HaivenJsonWrite.Value(writer, value.Data, codec);
			writer.WriteEndObject();
		}

		internal static Notification ReadNotification(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new Notification();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "Notification.id");
			else
				throw HaivenJsonRead.Missing("Notification.id");
			if (node.TryGetProperty("userId", out member))
				value.UserId = HaivenJsonRead.String(member, "Notification.userId");
			else
				throw HaivenJsonRead.Missing("Notification.userId");
			if (node.TryGetProperty("kind", out member))
				value.Kind = HaivenJsonRead.String(member, "Notification.kind");
			else
				throw HaivenJsonRead.Missing("Notification.kind");
			if (node.TryGetProperty("variety", out member))
				value.Variety = HaivenJsonRead.String(member, "Notification.variety");
			else
				throw HaivenJsonRead.Missing("Notification.variety");
			if (node.TryGetProperty("title", out member))
				value.Title = HaivenJsonRead.String(member, "Notification.title");
			else
				throw HaivenJsonRead.Missing("Notification.title");
			if (node.TryGetProperty("body", out member))
				value.Body = HaivenJsonRead.String(member, "Notification.body");
			else
				throw HaivenJsonRead.Missing("Notification.body");
			if (node.TryGetProperty("data", out member))
				value.Data = HaivenJsonRead.String(member, "Notification.data");
			else
				throw HaivenJsonRead.Missing("Notification.data");
			if (node.TryGetProperty("isRead", out member))
				value.IsRead = HaivenJsonRead.Boolean(member, "Notification.isRead");
			else
				throw HaivenJsonRead.Missing("Notification.isRead");
			if (node.TryGetProperty("createdAt", out member))
				value.CreatedAt = HaivenJsonRead.String(member, "Notification.createdAt");
			else
				throw HaivenJsonRead.Missing("Notification.createdAt");
			if (node.TryGetProperty("updatedAt", out member))
				value.UpdatedAt = HaivenJsonRead.String(member, "Notification.updatedAt");
			else
				throw HaivenJsonRead.Missing("Notification.updatedAt");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, Notification value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.UserId != null)
			{
				writer.WritePropertyName("userId");
				writer.WriteString(value.UserId);
			}
			if (value.Kind != null)
			{
				writer.WritePropertyName("kind");
				writer.WriteString(value.Kind);
			}
			if (value.Variety != null)
			{
				writer.WritePropertyName("variety");
				writer.WriteString(value.Variety);
			}
			if (value.Title != null)
			{
				writer.WritePropertyName("title");
				writer.WriteString(value.Title);
			}
			if (value.Body != null)
			{
				writer.WritePropertyName("body");
				writer.WriteString(value.Body);
			}
			if (value.Data != null)
			{
				writer.WritePropertyName("data");
				writer.WriteString(value.Data);
			}
			writer.WritePropertyName("isRead");
			writer.WriteBoolean(value.IsRead);
			if (value.CreatedAt != null)
			{
				writer.WritePropertyName("createdAt");
				writer.WriteString(value.CreatedAt);
			}
			if (value.UpdatedAt != null)
			{
				writer.WritePropertyName("updatedAt");
				writer.WriteString(value.UpdatedAt);
			}
			writer.WriteEndObject();
		}

		internal static OfflineEntitlementsSnapshotEntitlementsItem ReadOfflineEntitlementsSnapshotEntitlementsItem(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new OfflineEntitlementsSnapshotEntitlementsItem();
			IHaivenJsonNode member;
			if (node.TryGetProperty("code", out member))
				value.Code = HaivenJsonRead.String(member, "OfflineEntitlementsSnapshotEntitlementsItem.code");
			else
				throw HaivenJsonRead.Missing("OfflineEntitlementsSnapshotEntitlementsItem.code");
			if (node.TryGetProperty("kind", out member))
				value.Kind = HaivenJsonRead.String(member, "OfflineEntitlementsSnapshotEntitlementsItem.kind");
			else
				throw HaivenJsonRead.Missing("OfflineEntitlementsSnapshotEntitlementsItem.kind");
			if (node.TryGetProperty("source", out member))
				value.Source = HaivenJsonRead.String(member, "OfflineEntitlementsSnapshotEntitlementsItem.source");
			else
				throw HaivenJsonRead.Missing("OfflineEntitlementsSnapshotEntitlementsItem.source");
			if (node.TryGetProperty("state", out member))
				value.State = HaivenJsonRead.String(member, "OfflineEntitlementsSnapshotEntitlementsItem.state");
			else
				throw HaivenJsonRead.Missing("OfflineEntitlementsSnapshotEntitlementsItem.state");
			if (node.TryGetProperty("validFrom", out member))
				value.ValidFrom = HaivenJsonRead.String(member, "OfflineEntitlementsSnapshotEntitlementsItem.validFrom");
			else
				throw HaivenJsonRead.Missing("OfflineEntitlementsSnapshotEntitlementsItem.validFrom");
			if (node.TryGetProperty("validTo", out member))
				value.ValidTo = HaivenJsonRead.NullableString(member, "OfflineEntitlementsSnapshotEntitlementsItem.validTo");
			else
				throw HaivenJsonRead.Missing("OfflineEntitlementsSnapshotEntitlementsItem.validTo");
			if (node.TryGetProperty("founderNumber", out member))
				value.FounderNumber = HaivenJsonRead.NullableInt32(member, "OfflineEntitlementsSnapshotEntitlementsItem.founderNumber");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, OfflineEntitlementsSnapshotEntitlementsItem value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Code != null)
			{
				writer.WritePropertyName("code");
				writer.WriteString(value.Code);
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
			else
			{
				writer.WritePropertyName("validTo");
				writer.WriteNull();
			}
			if (value.FounderNumber != null)
			{
				writer.WritePropertyName("founderNumber");
				writer.WriteNumber(value.FounderNumber.Value);
			}
			writer.WriteEndObject();
		}

		internal static OfflineEntitlementsSnapshot ReadOfflineEntitlementsSnapshot(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new OfflineEntitlementsSnapshot();
			IHaivenJsonNode member;
			if (node.TryGetProperty("iss", out member))
				value.Iss = HaivenJsonRead.String(member, "OfflineEntitlementsSnapshot.iss");
			else
				throw HaivenJsonRead.Missing("OfflineEntitlementsSnapshot.iss");
			if (node.TryGetProperty("aud", out member))
				value.Aud = HaivenJsonRead.String(member, "OfflineEntitlementsSnapshot.aud");
			else
				throw HaivenJsonRead.Missing("OfflineEntitlementsSnapshot.aud");
			if (node.TryGetProperty("sub", out member))
				value.Sub = HaivenJsonRead.String(member, "OfflineEntitlementsSnapshot.sub");
			else
				throw HaivenJsonRead.Missing("OfflineEntitlementsSnapshot.sub");
			if (node.TryGetProperty("appId", out member))
				value.AppId = HaivenJsonRead.Int64(member, "OfflineEntitlementsSnapshot.appId");
			if (node.TryGetProperty("integrationId", out member))
				value.IntegrationId = HaivenJsonRead.String(member, "OfflineEntitlementsSnapshot.integrationId");
			else
				throw HaivenJsonRead.Missing("OfflineEntitlementsSnapshot.integrationId");
			if (node.TryGetProperty("credentialId", out member))
				value.CredentialId = HaivenJsonRead.String(member, "OfflineEntitlementsSnapshot.credentialId");
			else
				throw HaivenJsonRead.Missing("OfflineEntitlementsSnapshot.credentialId");
			if (node.TryGetProperty("iat", out member))
				value.Iat = HaivenJsonRead.Int32(member, "OfflineEntitlementsSnapshot.iat");
			else
				throw HaivenJsonRead.Missing("OfflineEntitlementsSnapshot.iat");
			if (node.TryGetProperty("refreshAfterSeconds", out member))
				value.RefreshAfterSeconds = HaivenJsonRead.Int32(member, "OfflineEntitlementsSnapshot.refreshAfterSeconds");
			else
				throw HaivenJsonRead.Missing("OfflineEntitlementsSnapshot.refreshAfterSeconds");
			if (node.TryGetProperty("domain", out member))
				value.Domain = HaivenJsonRead.String(member, "OfflineEntitlementsSnapshot.domain");
			else
				throw HaivenJsonRead.Missing("OfflineEntitlementsSnapshot.domain");
			if (node.TryGetProperty("schemaVersion", out member))
				value.SchemaVersion = HaivenJsonRead.Int32(member, "OfflineEntitlementsSnapshot.schemaVersion");
			else
				throw HaivenJsonRead.Missing("OfflineEntitlementsSnapshot.schemaVersion");
			if (node.TryGetProperty("revision", out member))
				value.Revision = HaivenJsonRead.String(member, "OfflineEntitlementsSnapshot.revision");
			else
				throw HaivenJsonRead.Missing("OfflineEntitlementsSnapshot.revision");
			if (node.TryGetProperty("offlineUse", out member))
				value.OfflineUse = HaivenJsonRead.String(member, "OfflineEntitlementsSnapshot.offlineUse");
			else
				throw HaivenJsonRead.Missing("OfflineEntitlementsSnapshot.offlineUse");
			if (node.TryGetProperty("asOf", out member))
				value.AsOf = HaivenJsonRead.String(member, "OfflineEntitlementsSnapshot.asOf");
			else
				throw HaivenJsonRead.Missing("OfflineEntitlementsSnapshot.asOf");
			if (node.TryGetProperty("entitlements", out member))
				value.Entitlements = HaivenJsonRead.Array<OfflineEntitlementsSnapshotEntitlementsItem>(member, "OfflineEntitlementsSnapshot.entitlements", ReadOfflineEntitlementsSnapshotEntitlementsItem);
			else
				throw HaivenJsonRead.Missing("OfflineEntitlementsSnapshot.entitlements");
			if (node.TryGetProperty("gameId", out member))
				value.GameId = HaivenJsonRead.Int64(member, "OfflineEntitlementsSnapshot.gameId");
			else if (value.AppId.HasValue)
				value.GameId = value.AppId;
			else
				throw HaivenJsonRead.Missing("OfflineEntitlementsSnapshot.gameId");
			if (value.AppId.HasValue && value.AppId != value.GameId)
				throw new HaivenJsonException("haiven: OfflineEntitlementsSnapshot.appId: must match gameId");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, OfflineEntitlementsSnapshot value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Iss != null)
			{
				writer.WritePropertyName("iss");
				writer.WriteString(value.Iss);
			}
			if (value.Aud != null)
			{
				writer.WritePropertyName("aud");
				writer.WriteString(value.Aud);
			}
			if (value.Sub != null)
			{
				writer.WritePropertyName("sub");
				writer.WriteString(value.Sub);
			}
			if (value.AppId != null)
			{
				writer.WritePropertyName("appId");
				writer.WriteNumber(value.AppId.Value);
			}
			if (value.IntegrationId != null)
			{
				writer.WritePropertyName("integrationId");
				writer.WriteString(value.IntegrationId);
			}
			if (value.CredentialId != null)
			{
				writer.WritePropertyName("credentialId");
				writer.WriteString(value.CredentialId);
			}
			writer.WritePropertyName("iat");
			writer.WriteNumber(value.Iat);
			writer.WritePropertyName("refreshAfterSeconds");
			writer.WriteNumber(value.RefreshAfterSeconds);
			if (value.Domain != null)
			{
				writer.WritePropertyName("domain");
				writer.WriteString(value.Domain);
			}
			writer.WritePropertyName("schemaVersion");
			writer.WriteNumber(value.SchemaVersion);
			if (value.Revision != null)
			{
				writer.WritePropertyName("revision");
				writer.WriteString(value.Revision);
			}
			if (value.OfflineUse != null)
			{
				writer.WritePropertyName("offlineUse");
				writer.WriteString(value.OfflineUse);
			}
			if (value.AsOf != null)
			{
				writer.WritePropertyName("asOf");
				writer.WriteString(value.AsOf);
			}
			if (value.Entitlements != null)
			{
				writer.WritePropertyName("entitlements");
				writer.WriteStartArray();
				foreach (var item in value.Entitlements)
				{
					Write(writer, item, codec);
				}
				writer.WriteEndArray();
			}
			var gameId = value.GameId;
			if (!gameId.HasValue)
			{
				var prefix = EnvironmentIds.AppIdPrefix(value.IntegrationId);
				if (prefix == null) throw new HaivenJsonException("haiven: OfflineEntitlementsSnapshot.gameId: expected a valid integrationId for a new snapshot");
				gameId = long.Parse(prefix, CultureInfo.InvariantCulture);
			}
			if (value.AppId.HasValue && value.AppId.Value != gameId.Value)
				throw new HaivenJsonException("haiven: OfflineEntitlementsSnapshot.appId: must match gameId");
			writer.WritePropertyName("gameId");
			writer.WriteNumber(gameId.Value);
			writer.WriteEndObject();
		}

		internal static OfflineInventorySnapshotItemsItem ReadOfflineInventorySnapshotItemsItem(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new OfflineInventorySnapshotItemsItem();
			IHaivenJsonNode member;
			if (node.TryGetProperty("ref", out member))
				value.Ref = HaivenJsonRead.String(member, "OfflineInventorySnapshotItemsItem.ref");
			else
				throw HaivenJsonRead.Missing("OfflineInventorySnapshotItemsItem.ref");
			if (node.TryGetProperty("kind", out member))
				value.Kind = HaivenJsonRead.NullableString(member, "OfflineInventorySnapshotItemsItem.kind");
			if (node.TryGetProperty("source", out member))
				value.Source = HaivenJsonRead.String(member, "OfflineInventorySnapshotItemsItem.source");
			else
				throw HaivenJsonRead.Missing("OfflineInventorySnapshotItemsItem.source");
			if (node.TryGetProperty("consumable", out member))
				value.Consumable = HaivenJsonRead.Boolean(member, "OfflineInventorySnapshotItemsItem.consumable");
			else
				throw HaivenJsonRead.Missing("OfflineInventorySnapshotItemsItem.consumable");
			if (node.TryGetProperty("quantity", out member))
				value.Quantity = HaivenJsonRead.Int32(member, "OfflineInventorySnapshotItemsItem.quantity");
			else
				throw HaivenJsonRead.Missing("OfflineInventorySnapshotItemsItem.quantity");
			if (node.TryGetProperty("consumeAccess", out member))
				value.ConsumeAccess = HaivenJsonRead.NullableString(member, "OfflineInventorySnapshotItemsItem.consumeAccess");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, OfflineInventorySnapshotItemsItem value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Ref != null)
			{
				writer.WritePropertyName("ref");
				writer.WriteString(value.Ref);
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
			writer.WritePropertyName("consumable");
			writer.WriteBoolean(value.Consumable);
			writer.WritePropertyName("quantity");
			writer.WriteNumber(value.Quantity);
			if (value.ConsumeAccess != null)
			{
				writer.WritePropertyName("consumeAccess");
				writer.WriteString(value.ConsumeAccess);
			}
			writer.WriteEndObject();
		}

		internal static OfflineInventorySnapshot ReadOfflineInventorySnapshot(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new OfflineInventorySnapshot();
			IHaivenJsonNode member;
			if (node.TryGetProperty("iss", out member))
				value.Iss = HaivenJsonRead.String(member, "OfflineInventorySnapshot.iss");
			else
				throw HaivenJsonRead.Missing("OfflineInventorySnapshot.iss");
			if (node.TryGetProperty("aud", out member))
				value.Aud = HaivenJsonRead.String(member, "OfflineInventorySnapshot.aud");
			else
				throw HaivenJsonRead.Missing("OfflineInventorySnapshot.aud");
			if (node.TryGetProperty("sub", out member))
				value.Sub = HaivenJsonRead.String(member, "OfflineInventorySnapshot.sub");
			else
				throw HaivenJsonRead.Missing("OfflineInventorySnapshot.sub");
			if (node.TryGetProperty("appId", out member))
				value.AppId = HaivenJsonRead.Int64(member, "OfflineInventorySnapshot.appId");
			if (node.TryGetProperty("integrationId", out member))
				value.IntegrationId = HaivenJsonRead.String(member, "OfflineInventorySnapshot.integrationId");
			else
				throw HaivenJsonRead.Missing("OfflineInventorySnapshot.integrationId");
			if (node.TryGetProperty("credentialId", out member))
				value.CredentialId = HaivenJsonRead.String(member, "OfflineInventorySnapshot.credentialId");
			else
				throw HaivenJsonRead.Missing("OfflineInventorySnapshot.credentialId");
			if (node.TryGetProperty("iat", out member))
				value.Iat = HaivenJsonRead.Int32(member, "OfflineInventorySnapshot.iat");
			else
				throw HaivenJsonRead.Missing("OfflineInventorySnapshot.iat");
			if (node.TryGetProperty("refreshAfterSeconds", out member))
				value.RefreshAfterSeconds = HaivenJsonRead.Int32(member, "OfflineInventorySnapshot.refreshAfterSeconds");
			else
				throw HaivenJsonRead.Missing("OfflineInventorySnapshot.refreshAfterSeconds");
			if (node.TryGetProperty("domain", out member))
				value.Domain = HaivenJsonRead.String(member, "OfflineInventorySnapshot.domain");
			else
				throw HaivenJsonRead.Missing("OfflineInventorySnapshot.domain");
			if (node.TryGetProperty("schemaVersion", out member))
				value.SchemaVersion = HaivenJsonRead.Int32(member, "OfflineInventorySnapshot.schemaVersion");
			else
				throw HaivenJsonRead.Missing("OfflineInventorySnapshot.schemaVersion");
			if (node.TryGetProperty("revision", out member))
				value.Revision = HaivenJsonRead.String(member, "OfflineInventorySnapshot.revision");
			else
				throw HaivenJsonRead.Missing("OfflineInventorySnapshot.revision");
			if (node.TryGetProperty("offlineUse", out member))
				value.OfflineUse = HaivenJsonRead.String(member, "OfflineInventorySnapshot.offlineUse");
			else
				throw HaivenJsonRead.Missing("OfflineInventorySnapshot.offlineUse");
			if (node.TryGetProperty("consumableUseUntil", out member))
				value.ConsumableUseUntil = HaivenJsonRead.Int32(member, "OfflineInventorySnapshot.consumableUseUntil");
			else
				throw HaivenJsonRead.Missing("OfflineInventorySnapshot.consumableUseUntil");
			if (node.TryGetProperty("items", out member))
				value.Items = HaivenJsonRead.Array<OfflineInventorySnapshotItemsItem>(member, "OfflineInventorySnapshot.items", ReadOfflineInventorySnapshotItemsItem);
			else
				throw HaivenJsonRead.Missing("OfflineInventorySnapshot.items");
			if (node.TryGetProperty("gameId", out member))
				value.GameId = HaivenJsonRead.Int64(member, "OfflineInventorySnapshot.gameId");
			else if (value.AppId.HasValue)
				value.GameId = value.AppId;
			else
				throw HaivenJsonRead.Missing("OfflineInventorySnapshot.gameId");
			if (value.AppId.HasValue && value.AppId != value.GameId)
				throw new HaivenJsonException("haiven: OfflineInventorySnapshot.appId: must match gameId");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, OfflineInventorySnapshot value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Iss != null)
			{
				writer.WritePropertyName("iss");
				writer.WriteString(value.Iss);
			}
			if (value.Aud != null)
			{
				writer.WritePropertyName("aud");
				writer.WriteString(value.Aud);
			}
			if (value.Sub != null)
			{
				writer.WritePropertyName("sub");
				writer.WriteString(value.Sub);
			}
			if (value.AppId != null)
			{
				writer.WritePropertyName("appId");
				writer.WriteNumber(value.AppId.Value);
			}
			if (value.IntegrationId != null)
			{
				writer.WritePropertyName("integrationId");
				writer.WriteString(value.IntegrationId);
			}
			if (value.CredentialId != null)
			{
				writer.WritePropertyName("credentialId");
				writer.WriteString(value.CredentialId);
			}
			writer.WritePropertyName("iat");
			writer.WriteNumber(value.Iat);
			writer.WritePropertyName("refreshAfterSeconds");
			writer.WriteNumber(value.RefreshAfterSeconds);
			if (value.Domain != null)
			{
				writer.WritePropertyName("domain");
				writer.WriteString(value.Domain);
			}
			writer.WritePropertyName("schemaVersion");
			writer.WriteNumber(value.SchemaVersion);
			if (value.Revision != null)
			{
				writer.WritePropertyName("revision");
				writer.WriteString(value.Revision);
			}
			if (value.OfflineUse != null)
			{
				writer.WritePropertyName("offlineUse");
				writer.WriteString(value.OfflineUse);
			}
			writer.WritePropertyName("consumableUseUntil");
			writer.WriteNumber(value.ConsumableUseUntil);
			if (value.Items != null)
			{
				writer.WritePropertyName("items");
				writer.WriteStartArray();
				foreach (var item in value.Items)
				{
					Write(writer, item, codec);
				}
				writer.WriteEndArray();
			}
			var gameId = value.GameId;
			if (!gameId.HasValue)
			{
				var prefix = EnvironmentIds.AppIdPrefix(value.IntegrationId);
				if (prefix == null) throw new HaivenJsonException("haiven: OfflineInventorySnapshot.gameId: expected a valid integrationId for a new snapshot");
				gameId = long.Parse(prefix, CultureInfo.InvariantCulture);
			}
			if (value.AppId.HasValue && value.AppId.Value != gameId.Value)
				throw new HaivenJsonException("haiven: OfflineInventorySnapshot.appId: must match gameId");
			writer.WritePropertyName("gameId");
			writer.WriteNumber(gameId.Value);
			writer.WriteEndObject();
		}

		internal static OfflineKeySetKeysItem ReadOfflineKeySetKeysItem(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new OfflineKeySetKeysItem();
			IHaivenJsonNode member;
			if (node.TryGetProperty("kty", out member))
				value.Kty = HaivenJsonRead.String(member, "OfflineKeySetKeysItem.kty");
			else
				throw HaivenJsonRead.Missing("OfflineKeySetKeysItem.kty");
			if (node.TryGetProperty("crv", out member))
				value.Crv = HaivenJsonRead.String(member, "OfflineKeySetKeysItem.crv");
			else
				throw HaivenJsonRead.Missing("OfflineKeySetKeysItem.crv");
			if (node.TryGetProperty("alg", out member))
				value.Alg = HaivenJsonRead.String(member, "OfflineKeySetKeysItem.alg");
			else
				throw HaivenJsonRead.Missing("OfflineKeySetKeysItem.alg");
			if (node.TryGetProperty("use", out member))
				value.Use = HaivenJsonRead.String(member, "OfflineKeySetKeysItem.use");
			else
				throw HaivenJsonRead.Missing("OfflineKeySetKeysItem.use");
			if (node.TryGetProperty("kid", out member))
				value.Kid = HaivenJsonRead.String(member, "OfflineKeySetKeysItem.kid");
			else
				throw HaivenJsonRead.Missing("OfflineKeySetKeysItem.kid");
			if (node.TryGetProperty("x", out member))
				value.X = HaivenJsonRead.String(member, "OfflineKeySetKeysItem.x");
			else
				throw HaivenJsonRead.Missing("OfflineKeySetKeysItem.x");
			if (node.TryGetProperty("y", out member))
				value.Y = HaivenJsonRead.String(member, "OfflineKeySetKeysItem.y");
			else
				throw HaivenJsonRead.Missing("OfflineKeySetKeysItem.y");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, OfflineKeySetKeysItem value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Kty != null)
			{
				writer.WritePropertyName("kty");
				writer.WriteString(value.Kty);
			}
			if (value.Crv != null)
			{
				writer.WritePropertyName("crv");
				writer.WriteString(value.Crv);
			}
			if (value.Alg != null)
			{
				writer.WritePropertyName("alg");
				writer.WriteString(value.Alg);
			}
			if (value.Use != null)
			{
				writer.WritePropertyName("use");
				writer.WriteString(value.Use);
			}
			if (value.Kid != null)
			{
				writer.WritePropertyName("kid");
				writer.WriteString(value.Kid);
			}
			if (value.X != null)
			{
				writer.WritePropertyName("x");
				writer.WriteString(value.X);
			}
			if (value.Y != null)
			{
				writer.WritePropertyName("y");
				writer.WriteString(value.Y);
			}
			writer.WriteEndObject();
		}

		internal static OfflineKeySet ReadOfflineKeySet(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new OfflineKeySet();
			IHaivenJsonNode member;
			if (node.TryGetProperty("iss", out member))
				value.Iss = HaivenJsonRead.String(member, "OfflineKeySet.iss");
			else
				throw HaivenJsonRead.Missing("OfflineKeySet.iss");
			if (node.TryGetProperty("version", out member))
				value.Version = HaivenJsonRead.Int32(member, "OfflineKeySet.version");
			else
				throw HaivenJsonRead.Missing("OfflineKeySet.version");
			if (node.TryGetProperty("keys", out member))
				value.Keys = HaivenJsonRead.Array<OfflineKeySetKeysItem>(member, "OfflineKeySet.keys", ReadOfflineKeySetKeysItem);
			else
				throw HaivenJsonRead.Missing("OfflineKeySet.keys");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, OfflineKeySet value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Iss != null)
			{
				writer.WritePropertyName("iss");
				writer.WriteString(value.Iss);
			}
			writer.WritePropertyName("version");
			writer.WriteNumber(value.Version);
			if (value.Keys != null)
			{
				writer.WritePropertyName("keys");
				writer.WriteStartArray();
				foreach (var item in value.Keys)
				{
					Write(writer, item, codec);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static P2pIceServersReplyIceServersItem ReadP2pIceServersReplyIceServersItem(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new P2pIceServersReplyIceServersItem();
			IHaivenJsonNode member;
			if (node.TryGetProperty("urls", out member))
				value.Urls = HaivenJsonRead.Array<string>(member, "P2pIceServersReplyIceServersItem.urls", HaivenJsonRead.String);
			else
				throw HaivenJsonRead.Missing("P2pIceServersReplyIceServersItem.urls");
			if (node.TryGetProperty("username", out member))
				value.Username = HaivenJsonRead.NullableString(member, "P2pIceServersReplyIceServersItem.username");
			if (node.TryGetProperty("credential", out member))
				value.Credential = HaivenJsonRead.NullableString(member, "P2pIceServersReplyIceServersItem.credential");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, P2pIceServersReplyIceServersItem value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Urls != null)
			{
				writer.WritePropertyName("urls");
				writer.WriteStartArray();
				foreach (var item in value.Urls)
				{
					writer.WriteString(item);
				}
				writer.WriteEndArray();
			}
			if (value.Username != null)
			{
				writer.WritePropertyName("username");
				writer.WriteString(value.Username);
			}
			if (value.Credential != null)
			{
				writer.WritePropertyName("credential");
				writer.WriteString(value.Credential);
			}
			writer.WriteEndObject();
		}

		internal static P2pIceServersReply ReadP2pIceServersReply(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new P2pIceServersReply();
			IHaivenJsonNode member;
			if (node.TryGetProperty("relayPolicy", out member))
				value.RelayPolicy = HaivenJsonRead.String(member, "P2pIceServersReply.relayPolicy");
			else
				throw HaivenJsonRead.Missing("P2pIceServersReply.relayPolicy");
			if (node.TryGetProperty("expiresAt", out member))
				value.ExpiresAt = HaivenJsonRead.NullableString(member, "P2pIceServersReply.expiresAt");
			else
				throw HaivenJsonRead.Missing("P2pIceServersReply.expiresAt");
			if (node.TryGetProperty("refreshAfter", out member))
			{
				value.RefreshAfterString = HaivenJsonRead.NullableString(member, "P2pIceServersReply.refreshAfter");
				value.RefreshAfter = HaivenJsonRead.Any(member);
			}
			else
				throw HaivenJsonRead.Missing("P2pIceServersReply.refreshAfter");
			if (node.TryGetProperty("iceServers", out member))
				value.IceServers = HaivenJsonRead.Array<P2pIceServersReplyIceServersItem>(member, "P2pIceServersReply.iceServers", ReadP2pIceServersReplyIceServersItem);
			else
				throw HaivenJsonRead.Missing("P2pIceServersReply.iceServers");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, P2pIceServersReply value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.RelayPolicy != null)
			{
				writer.WritePropertyName("relayPolicy");
				writer.WriteString(value.RelayPolicy);
			}
			if (value.ExpiresAt != null)
			{
				writer.WritePropertyName("expiresAt");
				writer.WriteString(value.ExpiresAt);
			}
			else
			{
				writer.WritePropertyName("expiresAt");
				writer.WriteNull();
			}
			if (value.RefreshAfterString != null)
			{
				writer.WritePropertyName("refreshAfter");
				writer.WriteString(value.RefreshAfterString);
			}
			else
			{
				writer.WritePropertyName("refreshAfter");
				writer.WriteNull();
			}
			if (value.IceServers != null)
			{
				writer.WritePropertyName("iceServers");
				writer.WriteStartArray();
				foreach (var item in value.IceServers)
				{
					Write(writer, item, codec);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static P2pSignalAckEvent ReadP2pSignalAckEvent(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new P2pSignalAckEvent();
			IHaivenJsonNode member;
			if (node.TryGetProperty("sessionId", out member))
				value.SessionId = HaivenJsonRead.String(member, "P2pSignalAckEvent.sessionId");
			else
				throw HaivenJsonRead.Missing("P2pSignalAckEvent.sessionId");
			if (node.TryGetProperty("fromUserId", out member))
				value.FromUserId = HaivenJsonRead.String(member, "P2pSignalAckEvent.fromUserId");
			else
				throw HaivenJsonRead.Missing("P2pSignalAckEvent.fromUserId");
			if (node.TryGetProperty("attemptId", out member))
				value.AttemptId = HaivenJsonRead.String(member, "P2pSignalAckEvent.attemptId");
			else
				throw HaivenJsonRead.Missing("P2pSignalAckEvent.attemptId");
			if (node.TryGetProperty("seq", out member))
				value.Seq = HaivenJsonRead.Int32(member, "P2pSignalAckEvent.seq");
			else
				throw HaivenJsonRead.Missing("P2pSignalAckEvent.seq");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, P2pSignalAckEvent value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.SessionId != null)
			{
				writer.WritePropertyName("sessionId");
				writer.WriteString(value.SessionId);
			}
			if (value.FromUserId != null)
			{
				writer.WritePropertyName("fromUserId");
				writer.WriteString(value.FromUserId);
			}
			if (value.AttemptId != null)
			{
				writer.WritePropertyName("attemptId");
				writer.WriteString(value.AttemptId);
			}
			writer.WritePropertyName("seq");
			writer.WriteNumber(value.Seq);
			writer.WriteEndObject();
		}

		internal static P2pSignalAck ReadP2pSignalAck(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new P2pSignalAck();
			IHaivenJsonNode member;
			if (node.TryGetProperty("sessionId", out member))
				value.SessionId = HaivenJsonRead.String(member, "P2pSignalAck.sessionId");
			else
				throw HaivenJsonRead.Missing("P2pSignalAck.sessionId");
			if (node.TryGetProperty("toUserId", out member))
				value.ToUserId = HaivenJsonRead.String(member, "P2pSignalAck.toUserId");
			else
				throw HaivenJsonRead.Missing("P2pSignalAck.toUserId");
			if (node.TryGetProperty("attemptId", out member))
				value.AttemptId = HaivenJsonRead.String(member, "P2pSignalAck.attemptId");
			else
				throw HaivenJsonRead.Missing("P2pSignalAck.attemptId");
			if (node.TryGetProperty("seq", out member))
				value.Seq = HaivenJsonRead.Int32(member, "P2pSignalAck.seq");
			else
				throw HaivenJsonRead.Missing("P2pSignalAck.seq");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, P2pSignalAck value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.SessionId != null)
			{
				writer.WritePropertyName("sessionId");
				writer.WriteString(value.SessionId);
			}
			if (value.ToUserId != null)
			{
				writer.WritePropertyName("toUserId");
				writer.WriteString(value.ToUserId);
			}
			if (value.AttemptId != null)
			{
				writer.WritePropertyName("attemptId");
				writer.WriteString(value.AttemptId);
			}
			writer.WritePropertyName("seq");
			writer.WriteNumber(value.Seq);
			writer.WriteEndObject();
		}

		internal static P2pSignalReceived ReadP2pSignalReceived(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new P2pSignalReceived();
			IHaivenJsonNode member;
			if (node.TryGetProperty("sessionId", out member))
				value.SessionId = HaivenJsonRead.String(member, "P2pSignalReceived.sessionId");
			else
				throw HaivenJsonRead.Missing("P2pSignalReceived.sessionId");
			if (node.TryGetProperty("fromUserId", out member))
				value.FromUserId = HaivenJsonRead.String(member, "P2pSignalReceived.fromUserId");
			else
				throw HaivenJsonRead.Missing("P2pSignalReceived.fromUserId");
			if (node.TryGetProperty("attemptId", out member))
				value.AttemptId = HaivenJsonRead.String(member, "P2pSignalReceived.attemptId");
			else
				throw HaivenJsonRead.Missing("P2pSignalReceived.attemptId");
			if (node.TryGetProperty("seq", out member))
				value.Seq = HaivenJsonRead.Int32(member, "P2pSignalReceived.seq");
			else
				throw HaivenJsonRead.Missing("P2pSignalReceived.seq");
			if (node.TryGetProperty("data", out member))
				value.Data = HaivenJsonRead.String(member, "P2pSignalReceived.data");
			else
				throw HaivenJsonRead.Missing("P2pSignalReceived.data");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, P2pSignalReceived value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.SessionId != null)
			{
				writer.WritePropertyName("sessionId");
				writer.WriteString(value.SessionId);
			}
			if (value.FromUserId != null)
			{
				writer.WritePropertyName("fromUserId");
				writer.WriteString(value.FromUserId);
			}
			if (value.AttemptId != null)
			{
				writer.WritePropertyName("attemptId");
				writer.WriteString(value.AttemptId);
			}
			writer.WritePropertyName("seq");
			writer.WriteNumber(value.Seq);
			if (value.Data != null)
			{
				writer.WritePropertyName("data");
				writer.WriteString(value.Data);
			}
			writer.WriteEndObject();
		}

		internal static P2pSignal ReadP2pSignal(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new P2pSignal();
			IHaivenJsonNode member;
			if (node.TryGetProperty("sessionId", out member))
				value.SessionId = HaivenJsonRead.String(member, "P2pSignal.sessionId");
			else
				throw HaivenJsonRead.Missing("P2pSignal.sessionId");
			if (node.TryGetProperty("toUserId", out member))
				value.ToUserId = HaivenJsonRead.String(member, "P2pSignal.toUserId");
			else
				throw HaivenJsonRead.Missing("P2pSignal.toUserId");
			if (node.TryGetProperty("attemptId", out member))
				value.AttemptId = HaivenJsonRead.String(member, "P2pSignal.attemptId");
			else
				throw HaivenJsonRead.Missing("P2pSignal.attemptId");
			if (node.TryGetProperty("seq", out member))
				value.Seq = HaivenJsonRead.Int32(member, "P2pSignal.seq");
			else
				throw HaivenJsonRead.Missing("P2pSignal.seq");
			if (node.TryGetProperty("data", out member))
				value.Data = HaivenJsonRead.String(member, "P2pSignal.data");
			else
				throw HaivenJsonRead.Missing("P2pSignal.data");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, P2pSignal value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.SessionId != null)
			{
				writer.WritePropertyName("sessionId");
				writer.WriteString(value.SessionId);
			}
			if (value.ToUserId != null)
			{
				writer.WritePropertyName("toUserId");
				writer.WriteString(value.ToUserId);
			}
			if (value.AttemptId != null)
			{
				writer.WritePropertyName("attemptId");
				writer.WriteString(value.AttemptId);
			}
			writer.WritePropertyName("seq");
			writer.WriteNumber(value.Seq);
			if (value.Data != null)
			{
				writer.WritePropertyName("data");
				writer.WriteString(value.Data);
			}
			writer.WriteEndObject();
		}

		internal static PresenceStatusEmoji ReadPresenceStatusEmoji(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new PresenceStatusEmoji();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.NullableString(member, "PresenceStatusEmoji.id");
			else
				throw HaivenJsonRead.Missing("PresenceStatusEmoji.id");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.String(member, "PresenceStatusEmoji.name");
			else
				throw HaivenJsonRead.Missing("PresenceStatusEmoji.name");
			if (node.TryGetProperty("imageUrl", out member))
				value.ImageUrl = HaivenJsonRead.NullableString(member, "PresenceStatusEmoji.imageUrl");
			else
				throw HaivenJsonRead.Missing("PresenceStatusEmoji.imageUrl");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, PresenceStatusEmoji value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			else
			{
				writer.WritePropertyName("id");
				writer.WriteNull();
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.ImageUrl != null)
			{
				writer.WritePropertyName("imageUrl");
				writer.WriteString(value.ImageUrl);
			}
			else
			{
				writer.WritePropertyName("imageUrl");
				writer.WriteNull();
			}
			writer.WriteEndObject();
		}

		internal static PresenceStatus ReadPresenceStatus(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new PresenceStatus();
			IHaivenJsonNode member;
			if (node.TryGetProperty("emoji", out member))
				value.Emoji = HaivenJsonRead.OrNull<PresenceStatusEmoji>(member, "PresenceStatus.emoji", ReadPresenceStatusEmoji);
			else
				throw HaivenJsonRead.Missing("PresenceStatus.emoji");
			if (node.TryGetProperty("text", out member))
				value.Text = HaivenJsonRead.String(member, "PresenceStatus.text");
			else
				throw HaivenJsonRead.Missing("PresenceStatus.text");
			if (node.TryGetProperty("expiresAt", out member))
				value.ExpiresAt = HaivenJsonRead.String(member, "PresenceStatus.expiresAt");
			else
				throw HaivenJsonRead.Missing("PresenceStatus.expiresAt");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, PresenceStatus value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Emoji != null)
			{
				writer.WritePropertyName("emoji");
				Write(writer, value.Emoji, codec);
			}
			if (value.Text != null)
			{
				writer.WritePropertyName("text");
				writer.WriteString(value.Text);
			}
			if (value.ExpiresAt != null)
			{
				writer.WritePropertyName("expiresAt");
				writer.WriteString(value.ExpiresAt);
			}
			writer.WriteEndObject();
		}

		internal static PresenceAvailability ReadPresenceAvailability(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new PresenceAvailability();
			IHaivenJsonNode member;
			if (node.TryGetProperty("state", out member))
				value.State = HaivenJsonRead.String(member, "PresenceAvailability.state");
			else
				throw HaivenJsonRead.Missing("PresenceAvailability.state");
			if (node.TryGetProperty("expiresAt", out member))
				value.ExpiresAt = HaivenJsonRead.String(member, "PresenceAvailability.expiresAt");
			else
				throw HaivenJsonRead.Missing("PresenceAvailability.expiresAt");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, PresenceAvailability value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.State != null)
			{
				writer.WritePropertyName("state");
				writer.WriteString(value.State);
			}
			if (value.ExpiresAt != null)
			{
				writer.WritePropertyName("expiresAt");
				writer.WriteString(value.ExpiresAt);
			}
			writer.WriteEndObject();
		}

		internal static Presence ReadPresence(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new Presence();
			IHaivenJsonNode member;
			if (node.TryGetProperty("userId", out member))
				value.UserId = HaivenJsonRead.String(member, "Presence.userId");
			else
				throw HaivenJsonRead.Missing("Presence.userId");
			if (node.TryGetProperty("availability", out member))
				value.Availability = HaivenJsonRead.OrNull<PresenceAvailability>(member, "Presence.availability", ReadPresenceAvailability);
			else
				throw HaivenJsonRead.Missing("Presence.availability");
			if (node.TryGetProperty("status", out member))
				value.Status = HaivenJsonRead.OrNull<PresenceStatus>(member, "Presence.status", ReadPresenceStatus);
			else
				throw HaivenJsonRead.Missing("Presence.status");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, Presence value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.UserId != null)
			{
				writer.WritePropertyName("userId");
				writer.WriteString(value.UserId);
			}
			if (value.Availability != null)
			{
				writer.WritePropertyName("availability");
				Write(writer, value.Availability, codec);
			}
			if (value.Status != null)
			{
				writer.WritePropertyName("status");
				Write(writer, value.Status, codec);
			}
			writer.WriteEndObject();
		}

		internal static SafetyBundleManifest ReadSafetyBundleManifest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SafetyBundleManifest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("schema_name", out member))
				value.SchemaName = HaivenJsonRead.Any(member);
			else
				throw HaivenJsonRead.Missing("SafetyBundleManifest.schema_name");
			if (node.TryGetProperty("schema_version", out member))
				value.SchemaVersion = HaivenJsonRead.Any(member);
			else
				throw HaivenJsonRead.Missing("SafetyBundleManifest.schema_version");
			if (node.TryGetProperty("bundle_sha256", out member))
				value.BundleSha256 = HaivenJsonRead.String(member, "SafetyBundleManifest.bundle_sha256");
			else
				throw HaivenJsonRead.Missing("SafetyBundleManifest.bundle_sha256");
			if (node.TryGetProperty("bundle_bytes", out member))
				value.BundleBytes = HaivenJsonRead.Int32(member, "SafetyBundleManifest.bundle_bytes");
			else
				throw HaivenJsonRead.Missing("SafetyBundleManifest.bundle_bytes");
			if (node.TryGetProperty("bundle_kind", out member))
				value.BundleKind = HaivenJsonRead.Any(member);
			else
				throw HaivenJsonRead.Missing("SafetyBundleManifest.bundle_kind");
			if (node.TryGetProperty("abi_version", out member))
				value.AbiVersion = HaivenJsonRead.Int32(member, "SafetyBundleManifest.abi_version");
			else
				throw HaivenJsonRead.Missing("SafetyBundleManifest.abi_version");
			if (node.TryGetProperty("engine_version", out member))
				value.EngineVersion = HaivenJsonRead.String(member, "SafetyBundleManifest.engine_version");
			else
				throw HaivenJsonRead.Missing("SafetyBundleManifest.engine_version");
			if (node.TryGetProperty("compatible_engine_versions", out member))
				value.CompatibleEngineVersions = HaivenJsonRead.String(member, "SafetyBundleManifest.compatible_engine_versions");
			else
				throw HaivenJsonRead.Missing("SafetyBundleManifest.compatible_engine_versions");
			if (node.TryGetProperty("issued_at", out member))
				value.IssuedAt = HaivenJsonRead.String(member, "SafetyBundleManifest.issued_at");
			else
				throw HaivenJsonRead.Missing("SafetyBundleManifest.issued_at");
			if (node.TryGetProperty("expires_at", out member))
				value.ExpiresAt = HaivenJsonRead.String(member, "SafetyBundleManifest.expires_at");
			else
				throw HaivenJsonRead.Missing("SafetyBundleManifest.expires_at");
			if (node.TryGetProperty("key_id", out member))
				value.KeyId = HaivenJsonRead.String(member, "SafetyBundleManifest.key_id");
			else
				throw HaivenJsonRead.Missing("SafetyBundleManifest.key_id");
			if (node.TryGetProperty("signature", out member))
				value.Signature = HaivenJsonRead.String(member, "SafetyBundleManifest.signature");
			else
				throw HaivenJsonRead.Missing("SafetyBundleManifest.signature");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SafetyBundleManifest value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("schema_name");
			HaivenJsonWrite.Value(writer, value.SchemaName, codec);
			writer.WritePropertyName("schema_version");
			HaivenJsonWrite.Value(writer, value.SchemaVersion, codec);
			if (value.BundleSha256 != null)
			{
				writer.WritePropertyName("bundle_sha256");
				writer.WriteString(value.BundleSha256);
			}
			writer.WritePropertyName("bundle_bytes");
			writer.WriteNumber(value.BundleBytes);
			writer.WritePropertyName("bundle_kind");
			HaivenJsonWrite.Value(writer, value.BundleKind, codec);
			writer.WritePropertyName("abi_version");
			writer.WriteNumber(value.AbiVersion);
			if (value.EngineVersion != null)
			{
				writer.WritePropertyName("engine_version");
				writer.WriteString(value.EngineVersion);
			}
			if (value.CompatibleEngineVersions != null)
			{
				writer.WritePropertyName("compatible_engine_versions");
				writer.WriteString(value.CompatibleEngineVersions);
			}
			if (value.IssuedAt != null)
			{
				writer.WritePropertyName("issued_at");
				writer.WriteString(value.IssuedAt);
			}
			if (value.ExpiresAt != null)
			{
				writer.WritePropertyName("expires_at");
				writer.WriteString(value.ExpiresAt);
			}
			if (value.KeyId != null)
			{
				writer.WritePropertyName("key_id");
				writer.WriteString(value.KeyId);
			}
			if (value.Signature != null)
			{
				writer.WritePropertyName("signature");
				writer.WriteString(value.Signature);
			}
			writer.WriteEndObject();
		}

		internal static SessionChatDeclared ReadSessionChatDeclared(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SessionChatDeclared();
			IHaivenJsonNode member;
			if (node.TryGetProperty("sessionId", out member))
				value.SessionId = HaivenJsonRead.String(member, "SessionChatDeclared.sessionId");
			else
				throw HaivenJsonRead.Missing("SessionChatDeclared.sessionId");
			if (node.TryGetProperty("chatChannelId", out member))
				value.ChatChannelId = HaivenJsonRead.String(member, "SessionChatDeclared.chatChannelId");
			else
				throw HaivenJsonRead.Missing("SessionChatDeclared.chatChannelId");
			if (node.TryGetProperty("kind", out member))
				value.Kind = HaivenJsonRead.String(member, "SessionChatDeclared.kind");
			else
				throw HaivenJsonRead.Missing("SessionChatDeclared.kind");
			if (node.TryGetProperty("key", out member))
				value.Key = HaivenJsonRead.NullableString(member, "SessionChatDeclared.key");
			if (node.TryGetProperty("memberUserIds", out member))
				value.MemberUserIds = HaivenJsonRead.Array<string>(member, "SessionChatDeclared.memberUserIds", HaivenJsonRead.String);
			else
				throw HaivenJsonRead.Missing("SessionChatDeclared.memberUserIds");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SessionChatDeclared value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.SessionId != null)
			{
				writer.WritePropertyName("sessionId");
				writer.WriteString(value.SessionId);
			}
			if (value.ChatChannelId != null)
			{
				writer.WritePropertyName("chatChannelId");
				writer.WriteString(value.ChatChannelId);
			}
			if (value.Kind != null)
			{
				writer.WritePropertyName("kind");
				writer.WriteString(value.Kind);
			}
			if (value.Key != null)
			{
				writer.WritePropertyName("key");
				writer.WriteString(value.Key);
			}
			if (value.MemberUserIds != null)
			{
				writer.WritePropertyName("memberUserIds");
				writer.WriteStartArray();
				foreach (var item in value.MemberUserIds)
				{
					writer.WriteString(item);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static SessionClosed ReadSessionClosed(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SessionClosed();
			IHaivenJsonNode member;
			if (node.TryGetProperty("sessionId", out member))
				value.SessionId = HaivenJsonRead.String(member, "SessionClosed.sessionId");
			else
				throw HaivenJsonRead.Missing("SessionClosed.sessionId");
			if (node.TryGetProperty("reason", out member))
				value.Reason = HaivenJsonRead.String(member, "SessionClosed.reason");
			else
				throw HaivenJsonRead.Missing("SessionClosed.reason");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SessionClosed value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.SessionId != null)
			{
				writer.WritePropertyName("sessionId");
				writer.WriteString(value.SessionId);
			}
			if (value.Reason != null)
			{
				writer.WritePropertyName("reason");
				writer.WriteString(value.Reason);
			}
			writer.WriteEndObject();
		}

		internal static SessionMemberJoined ReadSessionMemberJoined(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SessionMemberJoined();
			IHaivenJsonNode member;
			if (node.TryGetProperty("sessionId", out member))
				value.SessionId = HaivenJsonRead.String(member, "SessionMemberJoined.sessionId");
			else
				throw HaivenJsonRead.Missing("SessionMemberJoined.sessionId");
			if (node.TryGetProperty("userId", out member))
				value.UserId = HaivenJsonRead.String(member, "SessionMemberJoined.userId");
			else
				throw HaivenJsonRead.Missing("SessionMemberJoined.userId");
			if (node.TryGetProperty("participationId", out member))
				value.ParticipationId = HaivenJsonRead.String(member, "SessionMemberJoined.participationId");
			else
				throw HaivenJsonRead.Missing("SessionMemberJoined.participationId");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SessionMemberJoined value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.SessionId != null)
			{
				writer.WritePropertyName("sessionId");
				writer.WriteString(value.SessionId);
			}
			if (value.UserId != null)
			{
				writer.WritePropertyName("userId");
				writer.WriteString(value.UserId);
			}
			if (value.ParticipationId != null)
			{
				writer.WritePropertyName("participationId");
				writer.WriteString(value.ParticipationId);
			}
			writer.WriteEndObject();
		}

		internal static SessionMemberLeft ReadSessionMemberLeft(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SessionMemberLeft();
			IHaivenJsonNode member;
			if (node.TryGetProperty("sessionId", out member))
				value.SessionId = HaivenJsonRead.String(member, "SessionMemberLeft.sessionId");
			else
				throw HaivenJsonRead.Missing("SessionMemberLeft.sessionId");
			if (node.TryGetProperty("userId", out member))
				value.UserId = HaivenJsonRead.String(member, "SessionMemberLeft.userId");
			else
				throw HaivenJsonRead.Missing("SessionMemberLeft.userId");
			if (node.TryGetProperty("participationId", out member))
				value.ParticipationId = HaivenJsonRead.String(member, "SessionMemberLeft.participationId");
			else
				throw HaivenJsonRead.Missing("SessionMemberLeft.participationId");
			if (node.TryGetProperty("reason", out member))
				value.Reason = HaivenJsonRead.String(member, "SessionMemberLeft.reason");
			else
				throw HaivenJsonRead.Missing("SessionMemberLeft.reason");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SessionMemberLeft value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.SessionId != null)
			{
				writer.WritePropertyName("sessionId");
				writer.WriteString(value.SessionId);
			}
			if (value.UserId != null)
			{
				writer.WritePropertyName("userId");
				writer.WriteString(value.UserId);
			}
			if (value.ParticipationId != null)
			{
				writer.WritePropertyName("participationId");
				writer.WriteString(value.ParticipationId);
			}
			if (value.Reason != null)
			{
				writer.WritePropertyName("reason");
				writer.WriteString(value.Reason);
			}
			writer.WriteEndObject();
		}

		internal static SessionPeerConnected ReadSessionPeerConnected(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SessionPeerConnected();
			IHaivenJsonNode member;
			if (node.TryGetProperty("sessionId", out member))
				value.SessionId = HaivenJsonRead.String(member, "SessionPeerConnected.sessionId");
			else
				throw HaivenJsonRead.Missing("SessionPeerConnected.sessionId");
			if (node.TryGetProperty("userId", out member))
				value.UserId = HaivenJsonRead.String(member, "SessionPeerConnected.userId");
			else
				throw HaivenJsonRead.Missing("SessionPeerConnected.userId");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SessionPeerConnected value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.SessionId != null)
			{
				writer.WritePropertyName("sessionId");
				writer.WriteString(value.SessionId);
			}
			if (value.UserId != null)
			{
				writer.WritePropertyName("userId");
				writer.WriteString(value.UserId);
			}
			writer.WriteEndObject();
		}

		internal static SessionResumeReply ReadSessionResumeReply(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SessionResumeReply();
			IHaivenJsonNode member;
			if (node.TryGetProperty("participationId", out member))
				value.ParticipationId = HaivenJsonRead.String(member, "SessionResumeReply.participationId");
			else
				throw HaivenJsonRead.Missing("SessionResumeReply.participationId");
			if (node.TryGetProperty("connectionId", out member))
				value.ConnectionId = HaivenJsonRead.String(member, "SessionResumeReply.connectionId");
			else
				throw HaivenJsonRead.Missing("SessionResumeReply.connectionId");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SessionResumeReply value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.ParticipationId != null)
			{
				writer.WritePropertyName("participationId");
				writer.WriteString(value.ParticipationId);
			}
			if (value.ConnectionId != null)
			{
				writer.WritePropertyName("connectionId");
				writer.WriteString(value.ConnectionId);
			}
			writer.WriteEndObject();
		}

		internal static SessionResumeRequest ReadSessionResumeRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SessionResumeRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("participationId", out member))
				value.ParticipationId = HaivenJsonRead.String(member, "SessionResumeRequest.participationId");
			else
				throw HaivenJsonRead.Missing("SessionResumeRequest.participationId");
			if (node.TryGetProperty("previousConnectionId", out member))
				value.PreviousConnectionId = HaivenJsonRead.String(member, "SessionResumeRequest.previousConnectionId");
			else
				throw HaivenJsonRead.Missing("SessionResumeRequest.previousConnectionId");
			if (node.TryGetProperty("resumeToken", out member))
				value.ResumeToken = HaivenJsonRead.String(member, "SessionResumeRequest.resumeToken");
			else
				throw HaivenJsonRead.Missing("SessionResumeRequest.resumeToken");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SessionResumeRequest value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.ParticipationId != null)
			{
				writer.WritePropertyName("participationId");
				writer.WriteString(value.ParticipationId);
			}
			if (value.PreviousConnectionId != null)
			{
				writer.WritePropertyName("previousConnectionId");
				writer.WriteString(value.PreviousConnectionId);
			}
			if (value.ResumeToken != null)
			{
				writer.WritePropertyName("resumeToken");
				writer.WriteString(value.ResumeToken);
			}
			writer.WriteEndObject();
		}

		internal static SessionUpdated ReadSessionUpdated(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SessionUpdated();
			IHaivenJsonNode member;
			if (node.TryGetProperty("sessionId", out member))
				value.SessionId = HaivenJsonRead.String(member, "SessionUpdated.sessionId");
			else
				throw HaivenJsonRead.Missing("SessionUpdated.sessionId");
			if (node.TryGetProperty("state", out member))
				value.State = HaivenJsonRead.String(member, "SessionUpdated.state");
			else
				throw HaivenJsonRead.Missing("SessionUpdated.state");
			if (node.TryGetProperty("visibility", out member))
				value.Visibility = HaivenJsonRead.String(member, "SessionUpdated.visibility");
			else
				throw HaivenJsonRead.Missing("SessionUpdated.visibility");
			if (node.TryGetProperty("maxMembers", out member))
				value.MaxMembers = HaivenJsonRead.Int32(member, "SessionUpdated.maxMembers");
			else
				throw HaivenJsonRead.Missing("SessionUpdated.maxMembers");
			if (node.TryGetProperty("joinCode", out member))
			{
				value.JoinCodeString = HaivenJsonRead.NullableString(member, "SessionUpdated.joinCode");
				value.JoinCode = HaivenJsonRead.Any(member);
			}
			else
				throw HaivenJsonRead.Missing("SessionUpdated.joinCode");
			if (node.TryGetProperty("metadata", out member))
				value.Metadata = member.Kind == HaivenJsonKind.Object ? member : throw HaivenJsonRead.Expected("an object", member, "SessionUpdated.metadata");
			else
				throw HaivenJsonRead.Missing("SessionUpdated.metadata");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SessionUpdated value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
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
			writer.WritePropertyName("maxMembers");
			writer.WriteNumber(value.MaxMembers);
			if (value.JoinCodeString != null)
			{
				writer.WritePropertyName("joinCode");
				writer.WriteString(value.JoinCodeString);
			}
			else
			{
				writer.WritePropertyName("joinCode");
				writer.WriteNull();
			}
			{
				var objectJson = codec.Write(probe => HaivenJsonWrite.Value(probe, value.Metadata, codec));
				var objectNode = codec.Parse(objectJson);
				if (objectNode.Kind != HaivenJsonKind.Object)
					throw new HaivenJsonException("haiven: SessionUpdated.metadata: expected an object");
				writer.WritePropertyName("metadata");
				writer.WriteNode(objectNode);
			}
			writer.WriteEndObject();
		}

		internal static SetupManifestEnginesItemStepsItem ReadSetupManifestEnginesItemStepsItem(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SetupManifestEnginesItemStepsItem();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "SetupManifestEnginesItemStepsItem.id");
			else
				throw HaivenJsonRead.Missing("SetupManifestEnginesItemStepsItem.id");
			if (node.TryGetProperty("title", out member))
				value.Title = HaivenJsonRead.String(member, "SetupManifestEnginesItemStepsItem.title");
			else
				throw HaivenJsonRead.Missing("SetupManifestEnginesItemStepsItem.title");
			if (node.TryGetProperty("commands", out member))
				value.Commands = HaivenJsonRead.Array<string>(member, "SetupManifestEnginesItemStepsItem.commands", HaivenJsonRead.String);
			else
				throw HaivenJsonRead.Missing("SetupManifestEnginesItemStepsItem.commands");
			if (node.TryGetProperty("config_keys", out member))
				value.ConfigKeys = HaivenJsonRead.Array<string>(member, "SetupManifestEnginesItemStepsItem.config_keys", HaivenJsonRead.String);
			else
				throw HaivenJsonRead.Missing("SetupManifestEnginesItemStepsItem.config_keys");
			if (node.TryGetProperty("check", out member))
				value.Check = HaivenJsonRead.NullableString(member, "SetupManifestEnginesItemStepsItem.check");
			if (node.TryGetProperty("guidance", out member))
				value.Guidance = HaivenJsonRead.IsNull(member) ? null : HaivenJsonRead.Array<string>(member, "SetupManifestEnginesItemStepsItem.guidance", HaivenJsonRead.String);
			if (node.TryGetProperty("studio", out member))
				value.Studio = HaivenJsonRead.NullableString(member, "SetupManifestEnginesItemStepsItem.studio");
			if (node.TryGetProperty("docs", out member))
				value.Docs = HaivenJsonRead.String(member, "SetupManifestEnginesItemStepsItem.docs");
			else
				throw HaivenJsonRead.Missing("SetupManifestEnginesItemStepsItem.docs");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SetupManifestEnginesItemStepsItem value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Title != null)
			{
				writer.WritePropertyName("title");
				writer.WriteString(value.Title);
			}
			if (value.Commands != null)
			{
				writer.WritePropertyName("commands");
				writer.WriteStartArray();
				foreach (var item in value.Commands)
				{
					writer.WriteString(item);
				}
				writer.WriteEndArray();
			}
			if (value.ConfigKeys != null)
			{
				writer.WritePropertyName("config_keys");
				writer.WriteStartArray();
				foreach (var item in value.ConfigKeys)
				{
					writer.WriteString(item);
				}
				writer.WriteEndArray();
			}
			if (value.Check != null)
			{
				writer.WritePropertyName("check");
				writer.WriteString(value.Check);
			}
			if (value.Guidance != null)
			{
				writer.WritePropertyName("guidance");
				writer.WriteStartArray();
				foreach (var item in value.Guidance)
				{
					writer.WriteString(item);
				}
				writer.WriteEndArray();
			}
			if (value.Studio != null)
			{
				writer.WritePropertyName("studio");
				writer.WriteString(value.Studio);
			}
			if (value.Docs != null)
			{
				writer.WritePropertyName("docs");
				writer.WriteString(value.Docs);
			}
			writer.WriteEndObject();
		}

		internal static SetupManifestEnginesItemInstall ReadSetupManifestEnginesItemInstall(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SetupManifestEnginesItemInstall();
			IHaivenJsonNode member;
			if (node.TryGetProperty("recommended", out member))
				value.Recommended = HaivenJsonRead.String(member, "SetupManifestEnginesItemInstall.recommended");
			else
				throw HaivenJsonRead.Missing("SetupManifestEnginesItemInstall.recommended");
			if (node.TryGetProperty("advanced", out member))
				value.Advanced = HaivenJsonRead.NullableString(member, "SetupManifestEnginesItemInstall.advanced");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SetupManifestEnginesItemInstall value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Recommended != null)
			{
				writer.WritePropertyName("recommended");
				writer.WriteString(value.Recommended);
			}
			if (value.Advanced != null)
			{
				writer.WritePropertyName("advanced");
				writer.WriteString(value.Advanced);
			}
			writer.WriteEndObject();
		}

		internal static SetupManifestEnginesItemConfigFile ReadSetupManifestEnginesItemConfigFile(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SetupManifestEnginesItemConfigFile();
			IHaivenJsonNode member;
			if (node.TryGetProperty("path", out member))
				value.Path = HaivenJsonRead.String(member, "SetupManifestEnginesItemConfigFile.path");
			else
				throw HaivenJsonRead.Missing("SetupManifestEnginesItemConfigFile.path");
			if (node.TryGetProperty("format", out member))
				value.Format = HaivenJsonRead.String(member, "SetupManifestEnginesItemConfigFile.format");
			else
				throw HaivenJsonRead.Missing("SetupManifestEnginesItemConfigFile.format");
			if (node.TryGetProperty("section", out member))
				value.Section = HaivenJsonRead.NullableString(member, "SetupManifestEnginesItemConfigFile.section");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SetupManifestEnginesItemConfigFile value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Path != null)
			{
				writer.WritePropertyName("path");
				writer.WriteString(value.Path);
			}
			if (value.Format != null)
			{
				writer.WritePropertyName("format");
				writer.WriteString(value.Format);
			}
			if (value.Section != null)
			{
				writer.WritePropertyName("section");
				writer.WriteString(value.Section);
			}
			writer.WriteEndObject();
		}

		internal static SetupManifestEnginesItem ReadSetupManifestEnginesItem(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SetupManifestEnginesItem();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "SetupManifestEnginesItem.id");
			else
				throw HaivenJsonRead.Missing("SetupManifestEnginesItem.id");
			if (node.TryGetProperty("title", out member))
				value.Title = HaivenJsonRead.String(member, "SetupManifestEnginesItem.title");
			else
				throw HaivenJsonRead.Missing("SetupManifestEnginesItem.title");
			if (node.TryGetProperty("sdk_target", out member))
				value.SdkTarget = HaivenJsonRead.String(member, "SetupManifestEnginesItem.sdk_target");
			else
				throw HaivenJsonRead.Missing("SetupManifestEnginesItem.sdk_target");
			if (node.TryGetProperty("default_redirect", out member))
				value.DefaultRedirect = HaivenJsonRead.Any(member);
			else
				throw HaivenJsonRead.Missing("SetupManifestEnginesItem.default_redirect");
			if (node.TryGetProperty("config_file", out member))
				value.ConfigFile = HaivenJsonRead.OrNull<SetupManifestEnginesItemConfigFile>(member, "SetupManifestEnginesItem.config_file", ReadSetupManifestEnginesItemConfigFile);
			else
				throw HaivenJsonRead.Missing("SetupManifestEnginesItem.config_file");
			if (node.TryGetProperty("install", out member))
				value.Install = HaivenJsonRead.OrNull<SetupManifestEnginesItemInstall>(member, "SetupManifestEnginesItem.install", ReadSetupManifestEnginesItemInstall);
			else
				throw HaivenJsonRead.Missing("SetupManifestEnginesItem.install");
			if (node.TryGetProperty("steps", out member))
				value.Steps = HaivenJsonRead.Array<SetupManifestEnginesItemStepsItem>(member, "SetupManifestEnginesItem.steps", ReadSetupManifestEnginesItemStepsItem);
			else
				throw HaivenJsonRead.Missing("SetupManifestEnginesItem.steps");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SetupManifestEnginesItem value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Title != null)
			{
				writer.WritePropertyName("title");
				writer.WriteString(value.Title);
			}
			if (value.SdkTarget != null)
			{
				writer.WritePropertyName("sdk_target");
				writer.WriteString(value.SdkTarget);
			}
			writer.WritePropertyName("default_redirect");
			HaivenJsonWrite.Value(writer, value.DefaultRedirect, codec);
			if (value.ConfigFile != null)
			{
				writer.WritePropertyName("config_file");
				Write(writer, value.ConfigFile, codec);
			}
			if (value.Install != null)
			{
				writer.WritePropertyName("install");
				Write(writer, value.Install, codec);
			}
			if (value.Steps != null)
			{
				writer.WritePropertyName("steps");
				writer.WriteStartArray();
				foreach (var item in value.Steps)
				{
					Write(writer, item, codec);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static SetupManifestConfigKeysItem ReadSetupManifestConfigKeysItem(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SetupManifestConfigKeysItem();
			IHaivenJsonNode member;
			if (node.TryGetProperty("key", out member))
				value.Key = HaivenJsonRead.String(member, "SetupManifestConfigKeysItem.key");
			else
				throw HaivenJsonRead.Missing("SetupManifestConfigKeysItem.key");
			if (node.TryGetProperty("required", out member))
				value.Required = HaivenJsonRead.Boolean(member, "SetupManifestConfigKeysItem.required");
			else
				throw HaivenJsonRead.Missing("SetupManifestConfigKeysItem.required");
			if (node.TryGetProperty("description", out member))
				value.Description = HaivenJsonRead.String(member, "SetupManifestConfigKeysItem.description");
			else
				throw HaivenJsonRead.Missing("SetupManifestConfigKeysItem.description");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SetupManifestConfigKeysItem value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Key != null)
			{
				writer.WritePropertyName("key");
				writer.WriteString(value.Key);
			}
			writer.WritePropertyName("required");
			writer.WriteBoolean(value.Required);
			if (value.Description != null)
			{
				writer.WritePropertyName("description");
				writer.WriteString(value.Description);
			}
			writer.WriteEndObject();
		}

		internal static SetupManifestEnvironmentsItem ReadSetupManifestEnvironmentsItem(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SetupManifestEnvironmentsItem();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "SetupManifestEnvironmentsItem.id");
			else
				throw HaivenJsonRead.Missing("SetupManifestEnvironmentsItem.id");
			if (node.TryGetProperty("title", out member))
				value.Title = HaivenJsonRead.String(member, "SetupManifestEnvironmentsItem.title");
			else
				throw HaivenJsonRead.Missing("SetupManifestEnvironmentsItem.title");
			if (node.TryGetProperty("integration_environment", out member))
				value.IntegrationEnvironment = HaivenJsonRead.String(member, "SetupManifestEnvironmentsItem.integration_environment");
			else
				throw HaivenJsonRead.Missing("SetupManifestEnvironmentsItem.integration_environment");
			if (node.TryGetProperty("available", out member))
				value.Available = HaivenJsonRead.Boolean(member, "SetupManifestEnvironmentsItem.available");
			else
				throw HaivenJsonRead.Missing("SetupManifestEnvironmentsItem.available");
			if (node.TryGetProperty("origin", out member))
				value.Origin = HaivenJsonRead.NullableString(member, "SetupManifestEnvironmentsItem.origin");
			if (node.TryGetProperty("host", out member))
				value.Host = HaivenJsonRead.NullableString(member, "SetupManifestEnvironmentsItem.host");
			if (node.TryGetProperty("docs_origin", out member))
				value.DocsOrigin = HaivenJsonRead.NullableString(member, "SetupManifestEnvironmentsItem.docs_origin");
			if (node.TryGetProperty("note", out member))
				value.Note = HaivenJsonRead.NullableString(member, "SetupManifestEnvironmentsItem.note");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SetupManifestEnvironmentsItem value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Title != null)
			{
				writer.WritePropertyName("title");
				writer.WriteString(value.Title);
			}
			if (value.IntegrationEnvironment != null)
			{
				writer.WritePropertyName("integration_environment");
				writer.WriteString(value.IntegrationEnvironment);
			}
			writer.WritePropertyName("available");
			writer.WriteBoolean(value.Available);
			if (value.Origin != null)
			{
				writer.WritePropertyName("origin");
				writer.WriteString(value.Origin);
			}
			if (value.Host != null)
			{
				writer.WritePropertyName("host");
				writer.WriteString(value.Host);
			}
			if (value.DocsOrigin != null)
			{
				writer.WritePropertyName("docs_origin");
				writer.WriteString(value.DocsOrigin);
			}
			if (value.Note != null)
			{
				writer.WritePropertyName("note");
				writer.WriteString(value.Note);
			}
			writer.WriteEndObject();
		}

		internal static SetupManifestUrlTemplates ReadSetupManifestUrlTemplates(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SetupManifestUrlTemplates();
			IHaivenJsonNode member;
			if (node.TryGetProperty("rest", out member))
				value.Rest = HaivenJsonRead.String(member, "SetupManifestUrlTemplates.rest");
			else
				throw HaivenJsonRead.Missing("SetupManifestUrlTemplates.rest");
			if (node.TryGetProperty("realtime", out member))
				value.Realtime = HaivenJsonRead.String(member, "SetupManifestUrlTemplates.realtime");
			else
				throw HaivenJsonRead.Missing("SetupManifestUrlTemplates.realtime");
			if (node.TryGetProperty("sign_in", out member))
				value.SignIn = HaivenJsonRead.String(member, "SetupManifestUrlTemplates.sign_in");
			else
				throw HaivenJsonRead.Missing("SetupManifestUrlTemplates.sign_in");
			if (node.TryGetProperty("exchange", out member))
				value.Exchange = HaivenJsonRead.String(member, "SetupManifestUrlTemplates.exchange");
			else
				throw HaivenJsonRead.Missing("SetupManifestUrlTemplates.exchange");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SetupManifestUrlTemplates value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Rest != null)
			{
				writer.WritePropertyName("rest");
				writer.WriteString(value.Rest);
			}
			if (value.Realtime != null)
			{
				writer.WritePropertyName("realtime");
				writer.WriteString(value.Realtime);
			}
			if (value.SignIn != null)
			{
				writer.WritePropertyName("sign_in");
				writer.WriteString(value.SignIn);
			}
			if (value.Exchange != null)
			{
				writer.WritePropertyName("exchange");
				writer.WriteString(value.Exchange);
			}
			writer.WriteEndObject();
		}

		internal static SetupManifest ReadSetupManifest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SetupManifest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("guidance_version", out member))
				value.GuidanceVersion = HaivenJsonRead.Any(member);
			else
				throw HaivenJsonRead.Missing("SetupManifest.guidance_version");
			if (node.TryGetProperty("default_environment", out member))
				value.DefaultEnvironment = HaivenJsonRead.String(member, "SetupManifest.default_environment");
			else
				throw HaivenJsonRead.Missing("SetupManifest.default_environment");
			if (node.TryGetProperty("url_templates", out member))
				value.UrlTemplates = HaivenJsonRead.OrNull<SetupManifestUrlTemplates>(member, "SetupManifest.url_templates", ReadSetupManifestUrlTemplates);
			else
				throw HaivenJsonRead.Missing("SetupManifest.url_templates");
			if (node.TryGetProperty("environments", out member))
				value.Environments = HaivenJsonRead.Array<SetupManifestEnvironmentsItem>(member, "SetupManifest.environments", ReadSetupManifestEnvironmentsItem);
			else
				throw HaivenJsonRead.Missing("SetupManifest.environments");
			if (node.TryGetProperty("config_keys", out member))
				value.ConfigKeys = HaivenJsonRead.Array<SetupManifestConfigKeysItem>(member, "SetupManifest.config_keys", ReadSetupManifestConfigKeysItem);
			else
				throw HaivenJsonRead.Missing("SetupManifest.config_keys");
			if (node.TryGetProperty("engines", out member))
				value.Engines = HaivenJsonRead.Array<SetupManifestEnginesItem>(member, "SetupManifest.engines", ReadSetupManifestEnginesItem);
			else
				throw HaivenJsonRead.Missing("SetupManifest.engines");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SetupManifest value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("guidance_version");
			HaivenJsonWrite.Value(writer, value.GuidanceVersion, codec);
			if (value.DefaultEnvironment != null)
			{
				writer.WritePropertyName("default_environment");
				writer.WriteString(value.DefaultEnvironment);
			}
			if (value.UrlTemplates != null)
			{
				writer.WritePropertyName("url_templates");
				Write(writer, value.UrlTemplates, codec);
			}
			if (value.Environments != null)
			{
				writer.WritePropertyName("environments");
				writer.WriteStartArray();
				foreach (var item in value.Environments)
				{
					Write(writer, item, codec);
				}
				writer.WriteEndArray();
			}
			if (value.ConfigKeys != null)
			{
				writer.WritePropertyName("config_keys");
				writer.WriteStartArray();
				foreach (var item in value.ConfigKeys)
				{
					Write(writer, item, codec);
				}
				writer.WriteEndArray();
			}
			if (value.Engines != null)
			{
				writer.WritePropertyName("engines");
				writer.WriteStartArray();
				foreach (var item in value.Engines)
				{
					Write(writer, item, codec);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static SignedDepotBuildSignaturesItem ReadSignedDepotBuildSignaturesItem(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SignedDepotBuildSignaturesItem();
			IHaivenJsonNode member;
			if (node.TryGetProperty("keyid", out member))
				value.Keyid = HaivenJsonRead.String(member, "SignedDepotBuildSignaturesItem.keyid");
			else
				throw HaivenJsonRead.Missing("SignedDepotBuildSignaturesItem.keyid");
			if (node.TryGetProperty("sig", out member))
				value.Sig = HaivenJsonRead.String(member, "SignedDepotBuildSignaturesItem.sig");
			else
				throw HaivenJsonRead.Missing("SignedDepotBuildSignaturesItem.sig");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SignedDepotBuildSignaturesItem value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Keyid != null)
			{
				writer.WritePropertyName("keyid");
				writer.WriteString(value.Keyid);
			}
			if (value.Sig != null)
			{
				writer.WritePropertyName("sig");
				writer.WriteString(value.Sig);
			}
			writer.WriteEndObject();
		}

		internal static SignedDepotBuild ReadSignedDepotBuild(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new SignedDepotBuild();
			IHaivenJsonNode member;
			if (node.TryGetProperty("payloadType", out member))
				value.PayloadType = HaivenJsonRead.Any(member);
			else
				throw HaivenJsonRead.Missing("SignedDepotBuild.payloadType");
			if (node.TryGetProperty("payload", out member))
				value.Payload = HaivenJsonRead.String(member, "SignedDepotBuild.payload");
			else
				throw HaivenJsonRead.Missing("SignedDepotBuild.payload");
			if (node.TryGetProperty("signatures", out member))
				value.Signatures = HaivenJsonRead.Array<SignedDepotBuildSignaturesItem>(member, "SignedDepotBuild.signatures", ReadSignedDepotBuildSignaturesItem);
			else
				throw HaivenJsonRead.Missing("SignedDepotBuild.signatures");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, SignedDepotBuild value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("payloadType");
			HaivenJsonWrite.Value(writer, value.PayloadType, codec);
			if (value.Payload != null)
			{
				writer.WritePropertyName("payload");
				writer.WriteString(value.Payload);
			}
			if (value.Signatures != null)
			{
				writer.WritePropertyName("signatures");
				writer.WriteStartArray();
				foreach (var item in value.Signatures)
				{
					Write(writer, item, codec);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}

		internal static WsAuthExpiredDroppedTypesItem ReadWsAuthExpiredDroppedTypesItem(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsAuthExpiredDroppedTypesItem();
			IHaivenJsonNode member;
			if (node.TryGetProperty("type", out member))
				value.Type = HaivenJsonRead.String(member, "WsAuthExpiredDroppedTypesItem.type");
			else
				throw HaivenJsonRead.Missing("WsAuthExpiredDroppedTypesItem.type");
			if (node.TryGetProperty("count", out member))
				value.Count = HaivenJsonRead.Int32(member, "WsAuthExpiredDroppedTypesItem.count");
			else
				throw HaivenJsonRead.Missing("WsAuthExpiredDroppedTypesItem.count");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsAuthExpiredDroppedTypesItem value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Type != null)
			{
				writer.WritePropertyName("type");
				writer.WriteString(value.Type);
			}
			writer.WritePropertyName("count");
			writer.WriteNumber(value.Count);
			writer.WriteEndObject();
		}

		internal static WsAuthExpiredDropped ReadWsAuthExpiredDropped(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsAuthExpiredDropped();
			IHaivenJsonNode member;
			if (node.TryGetProperty("count", out member))
				value.Count = HaivenJsonRead.Int32(member, "WsAuthExpiredDropped.count");
			else
				throw HaivenJsonRead.Missing("WsAuthExpiredDropped.count");
			if (node.TryGetProperty("types", out member))
				value.Types = HaivenJsonRead.Array<WsAuthExpiredDroppedTypesItem>(member, "WsAuthExpiredDropped.types", ReadWsAuthExpiredDroppedTypesItem);
			else
				throw HaivenJsonRead.Missing("WsAuthExpiredDropped.types");
			if (node.TryGetProperty("requestIds", out member))
				value.RequestIds = HaivenJsonRead.Array<string>(member, "WsAuthExpiredDropped.requestIds", HaivenJsonRead.String);
			else
				throw HaivenJsonRead.Missing("WsAuthExpiredDropped.requestIds");
			if (node.TryGetProperty("truncated", out member))
				value.Truncated = HaivenJsonRead.Boolean(member, "WsAuthExpiredDropped.truncated");
			else
				throw HaivenJsonRead.Missing("WsAuthExpiredDropped.truncated");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsAuthExpiredDropped value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("count");
			writer.WriteNumber(value.Count);
			if (value.Types != null)
			{
				writer.WritePropertyName("types");
				writer.WriteStartArray();
				foreach (var item in value.Types)
				{
					Write(writer, item, codec);
				}
				writer.WriteEndArray();
			}
			if (value.RequestIds != null)
			{
				writer.WritePropertyName("requestIds");
				writer.WriteStartArray();
				foreach (var item in value.RequestIds)
				{
					writer.WriteString(item);
				}
				writer.WriteEndArray();
			}
			writer.WritePropertyName("truncated");
			writer.WriteBoolean(value.Truncated);
			writer.WriteEndObject();
		}

		internal static WsAuthRequestSdk ReadWsAuthRequestSdk(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsAuthRequestSdk();
			IHaivenJsonNode member;
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.String(member, "WsAuthRequestSdk.name");
			else
				throw HaivenJsonRead.Missing("WsAuthRequestSdk.name");
			if (node.TryGetProperty("version", out member))
				value.Version = HaivenJsonRead.String(member, "WsAuthRequestSdk.version");
			else
				throw HaivenJsonRead.Missing("WsAuthRequestSdk.version");
			if (node.TryGetProperty("platform", out member))
				value.Platform = HaivenJsonRead.NullableString(member, "WsAuthRequestSdk.platform");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsAuthRequestSdk value, IHaivenJsonCodec codec)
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
			if (value.Platform != null)
			{
				writer.WritePropertyName("platform");
				writer.WriteString(value.Platform);
			}
			writer.WriteEndObject();
		}

		internal static WsAuthRequest ReadWsAuthRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsAuthRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("token", out member))
				value.Token = HaivenJsonRead.String(member, "WsAuthRequest.token");
			else
				throw HaivenJsonRead.Missing("WsAuthRequest.token");
			if (node.TryGetProperty("sdk", out member))
				value.Sdk = HaivenJsonRead.OrNull<WsAuthRequestSdk>(member, "WsAuthRequest.sdk", ReadWsAuthRequestSdk);
			else
				throw HaivenJsonRead.Missing("WsAuthRequest.sdk");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsAuthRequest value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Token != null)
			{
				writer.WritePropertyName("token");
				writer.WriteString(value.Token);
			}
			if (value.Sdk != null)
			{
				writer.WritePropertyName("sdk");
				Write(writer, value.Sdk, codec);
			}
			writer.WriteEndObject();
		}

		internal static WsChatChannelEvent ReadWsChatChannelEvent(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsChatChannelEvent();
			IHaivenJsonNode member;
			if (node.TryGetProperty("communityId", out member))
				value.CommunityId = HaivenJsonRead.String(member, "WsChatChannelEvent.communityId");
			else
				throw HaivenJsonRead.Missing("WsChatChannelEvent.communityId");
			if (node.TryGetProperty("channelId", out member))
				value.ChannelId = HaivenJsonRead.String(member, "WsChatChannelEvent.channelId");
			else
				throw HaivenJsonRead.Missing("WsChatChannelEvent.channelId");
			if (node.TryGetProperty("createdByUserId", out member))
				value.CreatedByUserId = HaivenJsonRead.String(member, "WsChatChannelEvent.createdByUserId");
			else
				throw HaivenJsonRead.Missing("WsChatChannelEvent.createdByUserId");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.NullableString(member, "WsChatChannelEvent.name");
			else
				throw HaivenJsonRead.Missing("WsChatChannelEvent.name");
			if (node.TryGetProperty("category", out member))
				value.Category = HaivenJsonRead.NullableString(member, "WsChatChannelEvent.category");
			else
				throw HaivenJsonRead.Missing("WsChatChannelEvent.category");
			if (node.TryGetProperty("position", out member))
				value.Position = HaivenJsonRead.NullableInt32(member, "WsChatChannelEvent.position");
			else
				throw HaivenJsonRead.Missing("WsChatChannelEvent.position");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsChatChannelEvent value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.CommunityId != null)
			{
				writer.WritePropertyName("communityId");
				writer.WriteString(value.CommunityId);
			}
			if (value.ChannelId != null)
			{
				writer.WritePropertyName("channelId");
				writer.WriteString(value.ChannelId);
			}
			if (value.CreatedByUserId != null)
			{
				writer.WritePropertyName("createdByUserId");
				writer.WriteString(value.CreatedByUserId);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			else
			{
				writer.WritePropertyName("name");
				writer.WriteNull();
			}
			if (value.Category != null)
			{
				writer.WritePropertyName("category");
				writer.WriteString(value.Category);
			}
			else
			{
				writer.WritePropertyName("category");
				writer.WriteNull();
			}
			if (value.Position != null)
			{
				writer.WritePropertyName("position");
				writer.WriteNumber(value.Position.Value);
			}
			else
			{
				writer.WritePropertyName("position");
				writer.WriteNull();
			}
			writer.WriteEndObject();
		}

		internal static WsChatDmEventFriend ReadWsChatDmEventFriend(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsChatDmEventFriend();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "WsChatDmEventFriend.id");
			else
				throw HaivenJsonRead.Missing("WsChatDmEventFriend.id");
			if (node.TryGetProperty("leftAt", out member))
				value.LeftAt = HaivenJsonRead.NullableString(member, "WsChatDmEventFriend.leftAt");
			else
				throw HaivenJsonRead.Missing("WsChatDmEventFriend.leftAt");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsChatDmEventFriend value, IHaivenJsonCodec codec)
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
			else
			{
				writer.WritePropertyName("leftAt");
				writer.WriteNull();
			}
			writer.WriteEndObject();
		}

		internal static WsChatDmEvent ReadWsChatDmEvent(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsChatDmEvent();
			IHaivenJsonNode member;
			if (node.TryGetProperty("channelId", out member))
				value.ChannelId = HaivenJsonRead.String(member, "WsChatDmEvent.channelId");
			else
				throw HaivenJsonRead.Missing("WsChatDmEvent.channelId");
			if (node.TryGetProperty("friend", out member))
				value.Friend = HaivenJsonRead.OrNull<WsChatDmEventFriend>(member, "WsChatDmEvent.friend", ReadWsChatDmEventFriend);
			else
				throw HaivenJsonRead.Missing("WsChatDmEvent.friend");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsChatDmEvent value, IHaivenJsonCodec codec)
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
				Write(writer, value.Friend, codec);
			}
			writer.WriteEndObject();
		}

		internal static WsChatEditRequest ReadWsChatEditRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsChatEditRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("messageId", out member))
				value.MessageId = HaivenJsonRead.String(member, "WsChatEditRequest.messageId");
			else
				throw HaivenJsonRead.Missing("WsChatEditRequest.messageId");
			if (node.TryGetProperty("content", out member))
				value.Content = HaivenJsonRead.String(member, "WsChatEditRequest.content");
			else
				throw HaivenJsonRead.Missing("WsChatEditRequest.content");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsChatEditRequest value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.MessageId != null)
			{
				writer.WritePropertyName("messageId");
				writer.WriteString(value.MessageId);
			}
			if (value.Content != null)
			{
				writer.WritePropertyName("content");
				writer.WriteString(value.Content);
			}
			writer.WriteEndObject();
		}

		internal static WsChatMemberEvent ReadWsChatMemberEvent(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsChatMemberEvent();
			IHaivenJsonNode member;
			if (node.TryGetProperty("communityId", out member))
				value.CommunityId = HaivenJsonRead.String(member, "WsChatMemberEvent.communityId");
			else
				throw HaivenJsonRead.Missing("WsChatMemberEvent.communityId");
			if (node.TryGetProperty("userId", out member))
				value.UserId = HaivenJsonRead.String(member, "WsChatMemberEvent.userId");
			else
				throw HaivenJsonRead.Missing("WsChatMemberEvent.userId");
			if (node.TryGetProperty("displayName", out member))
				value.DisplayName = HaivenJsonRead.String(member, "WsChatMemberEvent.displayName");
			else
				throw HaivenJsonRead.Missing("WsChatMemberEvent.displayName");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsChatMemberEvent value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.CommunityId != null)
			{
				writer.WritePropertyName("communityId");
				writer.WriteString(value.CommunityId);
			}
			if (value.UserId != null)
			{
				writer.WritePropertyName("userId");
				writer.WriteString(value.UserId);
			}
			if (value.DisplayName != null)
			{
				writer.WritePropertyName("displayName");
				writer.WriteString(value.DisplayName);
			}
			writer.WriteEndObject();
		}

		internal static WsChatMessageEvent ReadWsChatMessageEvent(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsChatMessageEvent();
			IHaivenJsonNode member;
			if (node.TryGetProperty("channelId", out member))
				value.ChannelId = HaivenJsonRead.String(member, "WsChatMessageEvent.channelId");
			else
				throw HaivenJsonRead.Missing("WsChatMessageEvent.channelId");
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "WsChatMessageEvent.id");
			else
				throw HaivenJsonRead.Missing("WsChatMessageEvent.id");
			if (node.TryGetProperty("authorId", out member))
				value.AuthorId = HaivenJsonRead.NullableString(member, "WsChatMessageEvent.authorId");
			if (node.TryGetProperty("clientMessageId", out member))
				value.ClientMessageId = HaivenJsonRead.NullableString(member, "WsChatMessageEvent.clientMessageId");
			if (node.TryGetProperty("parentMessageId", out member))
				value.ParentMessageId = HaivenJsonRead.NullableString(member, "WsChatMessageEvent.parentMessageId");
			if (node.TryGetProperty("content", out member))
				value.Content = HaivenJsonRead.NullableString(member, "WsChatMessageEvent.content");
			if (node.TryGetProperty("createdAt", out member))
				value.CreatedAt = HaivenJsonRead.NullableString(member, "WsChatMessageEvent.createdAt");
			if (node.TryGetProperty("updatedAt", out member))
				value.UpdatedAt = HaivenJsonRead.NullableString(member, "WsChatMessageEvent.updatedAt");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsChatMessageEvent value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.ChannelId != null)
			{
				writer.WritePropertyName("channelId");
				writer.WriteString(value.ChannelId);
			}
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.AuthorId != null)
			{
				writer.WritePropertyName("authorId");
				writer.WriteString(value.AuthorId);
			}
			if (value.ClientMessageId != null)
			{
				writer.WritePropertyName("clientMessageId");
				writer.WriteString(value.ClientMessageId);
			}
			if (value.ParentMessageId != null)
			{
				writer.WritePropertyName("parentMessageId");
				writer.WriteString(value.ParentMessageId);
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
			if (value.UpdatedAt != null)
			{
				writer.WritePropertyName("updatedAt");
				writer.WriteString(value.UpdatedAt);
			}
			writer.WriteEndObject();
		}

		internal static WsChatSendRequest ReadWsChatSendRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsChatSendRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("channelId", out member))
				value.ChannelId = HaivenJsonRead.String(member, "WsChatSendRequest.channelId");
			else
				throw HaivenJsonRead.Missing("WsChatSendRequest.channelId");
			if (node.TryGetProperty("content", out member))
				value.Content = HaivenJsonRead.String(member, "WsChatSendRequest.content");
			else
				throw HaivenJsonRead.Missing("WsChatSendRequest.content");
			if (node.TryGetProperty("parentMessageId", out member))
				value.ParentMessageId = HaivenJsonRead.NullableString(member, "WsChatSendRequest.parentMessageId");
			if (node.TryGetProperty("clientMessageId", out member))
				value.ClientMessageId = HaivenJsonRead.NullableString(member, "WsChatSendRequest.clientMessageId");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsChatSendRequest value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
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
			if (value.ParentMessageId != null)
			{
				writer.WritePropertyName("parentMessageId");
				writer.WriteString(value.ParentMessageId);
			}
			if (value.ClientMessageId != null)
			{
				writer.WritePropertyName("clientMessageId");
				writer.WriteString(value.ClientMessageId);
			}
			writer.WriteEndObject();
		}

		internal static WsChatServerEvent ReadWsChatServerEvent(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsChatServerEvent();
			IHaivenJsonNode member;
			if (node.TryGetProperty("communityId", out member))
				value.CommunityId = HaivenJsonRead.String(member, "WsChatServerEvent.communityId");
			else
				throw HaivenJsonRead.Missing("WsChatServerEvent.communityId");
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.String(member, "WsChatServerEvent.name");
			else
				throw HaivenJsonRead.Missing("WsChatServerEvent.name");
			if (node.TryGetProperty("iconUrl", out member))
				value.IconUrl = HaivenJsonRead.NullableString(member, "WsChatServerEvent.iconUrl");
			else
				throw HaivenJsonRead.Missing("WsChatServerEvent.iconUrl");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsChatServerEvent value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.CommunityId != null)
			{
				writer.WritePropertyName("communityId");
				writer.WriteString(value.CommunityId);
			}
			if (value.Name != null)
			{
				writer.WritePropertyName("name");
				writer.WriteString(value.Name);
			}
			if (value.IconUrl != null)
			{
				writer.WritePropertyName("iconUrl");
				writer.WriteString(value.IconUrl);
			}
			else
			{
				writer.WritePropertyName("iconUrl");
				writer.WriteNull();
			}
			writer.WriteEndObject();
		}

		internal static WsChatTypingEvent ReadWsChatTypingEvent(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsChatTypingEvent();
			IHaivenJsonNode member;
			if (node.TryGetProperty("channelId", out member))
				value.ChannelId = HaivenJsonRead.String(member, "WsChatTypingEvent.channelId");
			else
				throw HaivenJsonRead.Missing("WsChatTypingEvent.channelId");
			if (node.TryGetProperty("userId", out member))
				value.UserId = HaivenJsonRead.String(member, "WsChatTypingEvent.userId");
			else
				throw HaivenJsonRead.Missing("WsChatTypingEvent.userId");
			if (node.TryGetProperty("isTyping", out member))
				value.IsTyping = HaivenJsonRead.Boolean(member, "WsChatTypingEvent.isTyping");
			else
				throw HaivenJsonRead.Missing("WsChatTypingEvent.isTyping");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsChatTypingEvent value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.ChannelId != null)
			{
				writer.WritePropertyName("channelId");
				writer.WriteString(value.ChannelId);
			}
			if (value.UserId != null)
			{
				writer.WritePropertyName("userId");
				writer.WriteString(value.UserId);
			}
			writer.WritePropertyName("isTyping");
			writer.WriteBoolean(value.IsTyping);
			writer.WriteEndObject();
		}

		internal static WsChatTypingRequest ReadWsChatTypingRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsChatTypingRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("channelId", out member))
				value.ChannelId = HaivenJsonRead.String(member, "WsChatTypingRequest.channelId");
			else
				throw HaivenJsonRead.Missing("WsChatTypingRequest.channelId");
			if (node.TryGetProperty("isTyping", out member))
				value.IsTyping = HaivenJsonRead.Boolean(member, "WsChatTypingRequest.isTyping");
			else
				throw HaivenJsonRead.Missing("WsChatTypingRequest.isTyping");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsChatTypingRequest value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.ChannelId != null)
			{
				writer.WritePropertyName("channelId");
				writer.WriteString(value.ChannelId);
			}
			writer.WritePropertyName("isTyping");
			writer.WriteBoolean(value.IsTyping);
			writer.WriteEndObject();
		}

		internal static WsClientFrame ReadWsClientFrame(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsClientFrame();
			IHaivenJsonNode member;
			if (node.TryGetProperty("type", out member))
				value.Type = HaivenJsonRead.String(member, "WsClientFrame.type");
			else
				throw HaivenJsonRead.Missing("WsClientFrame.type");
			if (node.TryGetProperty("requestId", out member))
				value.RequestId = HaivenJsonRead.NullableString(member, "WsClientFrame.requestId");
			if (node.TryGetProperty("payload", out member))
				value.Payload = HaivenJsonRead.Any(member);
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsClientFrame value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Type != null)
			{
				writer.WritePropertyName("type");
				writer.WriteString(value.Type);
			}
			if (value.RequestId != null)
			{
				writer.WritePropertyName("requestId");
				writer.WriteString(value.RequestId);
			}
			if (value.Payload != null)
			{
				writer.WritePropertyName("payload");
				HaivenJsonWrite.Value(writer, value.Payload, codec);
			}
			writer.WriteEndObject();
		}

		internal static WsDroppedFramesTypesItem ReadWsDroppedFramesTypesItem(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsDroppedFramesTypesItem();
			IHaivenJsonNode member;
			if (node.TryGetProperty("type", out member))
				value.Type = HaivenJsonRead.String(member, "WsDroppedFramesTypesItem.type");
			else
				throw HaivenJsonRead.Missing("WsDroppedFramesTypesItem.type");
			if (node.TryGetProperty("count", out member))
				value.Count = HaivenJsonRead.Int32(member, "WsDroppedFramesTypesItem.count");
			else
				throw HaivenJsonRead.Missing("WsDroppedFramesTypesItem.count");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsDroppedFramesTypesItem value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Type != null)
			{
				writer.WritePropertyName("type");
				writer.WriteString(value.Type);
			}
			writer.WritePropertyName("count");
			writer.WriteNumber(value.Count);
			writer.WriteEndObject();
		}

		internal static WsDroppedFrames ReadWsDroppedFrames(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsDroppedFrames();
			IHaivenJsonNode member;
			if (node.TryGetProperty("count", out member))
				value.Count = HaivenJsonRead.Int32(member, "WsDroppedFrames.count");
			else
				throw HaivenJsonRead.Missing("WsDroppedFrames.count");
			if (node.TryGetProperty("types", out member))
				value.Types = HaivenJsonRead.Array<WsDroppedFramesTypesItem>(member, "WsDroppedFrames.types", ReadWsDroppedFramesTypesItem);
			else
				throw HaivenJsonRead.Missing("WsDroppedFrames.types");
			if (node.TryGetProperty("requestIds", out member))
				value.RequestIds = HaivenJsonRead.Array<string>(member, "WsDroppedFrames.requestIds", HaivenJsonRead.String);
			else
				throw HaivenJsonRead.Missing("WsDroppedFrames.requestIds");
			if (node.TryGetProperty("truncated", out member))
				value.Truncated = HaivenJsonRead.Boolean(member, "WsDroppedFrames.truncated");
			else
				throw HaivenJsonRead.Missing("WsDroppedFrames.truncated");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsDroppedFrames value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("count");
			writer.WriteNumber(value.Count);
			if (value.Types != null)
			{
				writer.WritePropertyName("types");
				writer.WriteStartArray();
				foreach (var item in value.Types)
				{
					Write(writer, item, codec);
				}
				writer.WriteEndArray();
			}
			if (value.RequestIds != null)
			{
				writer.WritePropertyName("requestIds");
				writer.WriteStartArray();
				foreach (var item in value.RequestIds)
				{
					writer.WriteString(item);
				}
				writer.WriteEndArray();
			}
			writer.WritePropertyName("truncated");
			writer.WriteBoolean(value.Truncated);
			writer.WriteEndObject();
		}

		internal static WsHandshakeSdk ReadWsHandshakeSdk(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsHandshakeSdk();
			IHaivenJsonNode member;
			if (node.TryGetProperty("name", out member))
				value.Name = HaivenJsonRead.String(member, "WsHandshakeSdk.name");
			else
				throw HaivenJsonRead.Missing("WsHandshakeSdk.name");
			if (node.TryGetProperty("version", out member))
				value.Version = HaivenJsonRead.String(member, "WsHandshakeSdk.version");
			else
				throw HaivenJsonRead.Missing("WsHandshakeSdk.version");
			if (node.TryGetProperty("platform", out member))
				value.Platform = HaivenJsonRead.NullableString(member, "WsHandshakeSdk.platform");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsHandshakeSdk value, IHaivenJsonCodec codec)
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
			if (value.Platform != null)
			{
				writer.WritePropertyName("platform");
				writer.WriteString(value.Platform);
			}
			writer.WriteEndObject();
		}

		internal static WsHandshakeContract ReadWsHandshakeContract(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsHandshakeContract();
			IHaivenJsonNode member;
			if (node.TryGetProperty("surface", out member))
				value.Surface = HaivenJsonRead.String(member, "WsHandshakeContract.surface");
			else
				throw HaivenJsonRead.Missing("WsHandshakeContract.surface");
			if (node.TryGetProperty("surfaceMajor", out member))
				value.SurfaceMajor = HaivenJsonRead.Int32(member, "WsHandshakeContract.surfaceMajor");
			else
				throw HaivenJsonRead.Missing("WsHandshakeContract.surfaceMajor");
			if (node.TryGetProperty("surfaceRevision", out member))
				value.SurfaceRevision = HaivenJsonRead.String(member, "WsHandshakeContract.surfaceRevision");
			else
				throw HaivenJsonRead.Missing("WsHandshakeContract.surfaceRevision");
			if (node.TryGetProperty("descriptionDigest", out member))
				value.DescriptionDigest = HaivenJsonRead.String(member, "WsHandshakeContract.descriptionDigest");
			else
				throw HaivenJsonRead.Missing("WsHandshakeContract.descriptionDigest");
			if (node.TryGetProperty("capabilities", out member))
				value.Capabilities = HaivenJsonRead.Array<string>(member, "WsHandshakeContract.capabilities", HaivenJsonRead.String);
			else
				throw HaivenJsonRead.Missing("WsHandshakeContract.capabilities");
			if (node.TryGetProperty("subprotocol", out member))
				value.Subprotocol = HaivenJsonRead.String(member, "WsHandshakeContract.subprotocol");
			else
				throw HaivenJsonRead.Missing("WsHandshakeContract.subprotocol");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsHandshakeContract value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Surface != null)
			{
				writer.WritePropertyName("surface");
				writer.WriteString(value.Surface);
			}
			writer.WritePropertyName("surfaceMajor");
			writer.WriteNumber(value.SurfaceMajor);
			if (value.SurfaceRevision != null)
			{
				writer.WritePropertyName("surfaceRevision");
				writer.WriteString(value.SurfaceRevision);
			}
			if (value.DescriptionDigest != null)
			{
				writer.WritePropertyName("descriptionDigest");
				writer.WriteString(value.DescriptionDigest);
			}
			if (value.Capabilities != null)
			{
				writer.WritePropertyName("capabilities");
				writer.WriteStartArray();
				foreach (var item in value.Capabilities)
				{
					writer.WriteString(item);
				}
				writer.WriteEndArray();
			}
			if (value.Subprotocol != null)
			{
				writer.WritePropertyName("subprotocol");
				writer.WriteString(value.Subprotocol);
			}
			writer.WriteEndObject();
		}

		internal static WsHandshake ReadWsHandshake(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsHandshake();
			IHaivenJsonNode member;
			if (node.TryGetProperty("connectionId", out member))
				value.ConnectionId = HaivenJsonRead.String(member, "WsHandshake.connectionId");
			else
				throw HaivenJsonRead.Missing("WsHandshake.connectionId");
			if (node.TryGetProperty("contract", out member))
				value.Contract = HaivenJsonRead.OrNull<WsHandshakeContract>(member, "WsHandshake.contract", ReadWsHandshakeContract);
			else
				throw HaivenJsonRead.Missing("WsHandshake.contract");
			if (node.TryGetProperty("sdk", out member))
				value.Sdk = HaivenJsonRead.OrNull<WsHandshakeSdk>(member, "WsHandshake.sdk", ReadWsHandshakeSdk);
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsHandshake value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.ConnectionId != null)
			{
				writer.WritePropertyName("connectionId");
				writer.WriteString(value.ConnectionId);
			}
			if (value.Contract != null)
			{
				writer.WritePropertyName("contract");
				Write(writer, value.Contract, codec);
			}
			if (value.Sdk != null)
			{
				writer.WritePropertyName("sdk");
				Write(writer, value.Sdk, codec);
			}
			writer.WriteEndObject();
		}

		internal static WsNotificationGetRequest ReadWsNotificationGetRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsNotificationGetRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "WsNotificationGetRequest.id");
			else
				throw HaivenJsonRead.Missing("WsNotificationGetRequest.id");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsNotificationGetRequest value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			writer.WriteEndObject();
		}

		internal static WsNotificationReadRequest ReadWsNotificationReadRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsNotificationReadRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("kind", out member))
				value.Kind = HaivenJsonRead.String(member, "WsNotificationReadRequest.kind");
			else
				throw HaivenJsonRead.Missing("WsNotificationReadRequest.kind");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsNotificationReadRequest value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Kind != null)
			{
				writer.WritePropertyName("kind");
				writer.WriteString(value.Kind);
			}
			writer.WriteEndObject();
		}

		internal static WsNotificationUpdateRequest ReadWsNotificationUpdateRequest(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsNotificationUpdateRequest();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "WsNotificationUpdateRequest.id");
			else
				throw HaivenJsonRead.Missing("WsNotificationUpdateRequest.id");
			if (node.TryGetProperty("title", out member))
				value.Title = HaivenJsonRead.NullableString(member, "WsNotificationUpdateRequest.title");
			if (node.TryGetProperty("body", out member))
				value.Body = HaivenJsonRead.NullableString(member, "WsNotificationUpdateRequest.body");
			if (node.TryGetProperty("data", out member))
				value.Data = HaivenJsonRead.Any(member);
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsNotificationUpdateRequest value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.Title != null)
			{
				writer.WritePropertyName("title");
				writer.WriteString(value.Title);
			}
			if (value.Body != null)
			{
				writer.WritePropertyName("body");
				writer.WriteString(value.Body);
			}
			if (value.Data != null)
			{
				writer.WritePropertyName("data");
				HaivenJsonWrite.Value(writer, value.Data, codec);
			}
			writer.WriteEndObject();
		}

		internal static WsNotification ReadWsNotification(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsNotification();
			IHaivenJsonNode member;
			if (node.TryGetProperty("id", out member))
				value.Id = HaivenJsonRead.String(member, "WsNotification.id");
			else
				throw HaivenJsonRead.Missing("WsNotification.id");
			if (node.TryGetProperty("userId", out member))
				value.UserId = HaivenJsonRead.String(member, "WsNotification.userId");
			else
				throw HaivenJsonRead.Missing("WsNotification.userId");
			if (node.TryGetProperty("kind", out member))
				value.Kind = HaivenJsonRead.String(member, "WsNotification.kind");
			else
				throw HaivenJsonRead.Missing("WsNotification.kind");
			if (node.TryGetProperty("variety", out member))
				value.Variety = HaivenJsonRead.String(member, "WsNotification.variety");
			else
				throw HaivenJsonRead.Missing("WsNotification.variety");
			if (node.TryGetProperty("title", out member))
				value.Title = HaivenJsonRead.NullableString(member, "WsNotification.title");
			else
				throw HaivenJsonRead.Missing("WsNotification.title");
			if (node.TryGetProperty("body", out member))
				value.Body = HaivenJsonRead.NullableString(member, "WsNotification.body");
			else
				throw HaivenJsonRead.Missing("WsNotification.body");
			if (node.TryGetProperty("data", out member))
				value.Data = HaivenJsonRead.NullableString(member, "WsNotification.data");
			else
				throw HaivenJsonRead.Missing("WsNotification.data");
			if (node.TryGetProperty("isRead", out member))
				value.IsRead = HaivenJsonRead.NullableBoolean(member, "WsNotification.isRead");
			else
				throw HaivenJsonRead.Missing("WsNotification.isRead");
			if (node.TryGetProperty("createdAt", out member))
				value.CreatedAt = HaivenJsonRead.NullableString(member, "WsNotification.createdAt");
			else
				throw HaivenJsonRead.Missing("WsNotification.createdAt");
			if (node.TryGetProperty("updatedAt", out member))
				value.UpdatedAt = HaivenJsonRead.NullableString(member, "WsNotification.updatedAt");
			else
				throw HaivenJsonRead.Missing("WsNotification.updatedAt");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsNotification value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Id != null)
			{
				writer.WritePropertyName("id");
				writer.WriteString(value.Id);
			}
			if (value.UserId != null)
			{
				writer.WritePropertyName("userId");
				writer.WriteString(value.UserId);
			}
			if (value.Kind != null)
			{
				writer.WritePropertyName("kind");
				writer.WriteString(value.Kind);
			}
			if (value.Variety != null)
			{
				writer.WritePropertyName("variety");
				writer.WriteString(value.Variety);
			}
			if (value.Title != null)
			{
				writer.WritePropertyName("title");
				writer.WriteString(value.Title);
			}
			else
			{
				writer.WritePropertyName("title");
				writer.WriteNull();
			}
			if (value.Body != null)
			{
				writer.WritePropertyName("body");
				writer.WriteString(value.Body);
			}
			else
			{
				writer.WritePropertyName("body");
				writer.WriteNull();
			}
			if (value.Data != null)
			{
				writer.WritePropertyName("data");
				writer.WriteString(value.Data);
			}
			else
			{
				writer.WritePropertyName("data");
				writer.WriteNull();
			}
			if (value.IsRead != null)
			{
				writer.WritePropertyName("isRead");
				writer.WriteBoolean(value.IsRead.Value);
			}
			else
			{
				writer.WritePropertyName("isRead");
				writer.WriteNull();
			}
			if (value.CreatedAt != null)
			{
				writer.WritePropertyName("createdAt");
				writer.WriteString(value.CreatedAt);
			}
			else
			{
				writer.WritePropertyName("createdAt");
				writer.WriteNull();
			}
			if (value.UpdatedAt != null)
			{
				writer.WritePropertyName("updatedAt");
				writer.WriteString(value.UpdatedAt);
			}
			else
			{
				writer.WritePropertyName("updatedAt");
				writer.WriteNull();
			}
			writer.WriteEndObject();
		}

		internal static WsPresenceEventStatus ReadWsPresenceEventStatus(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsPresenceEventStatus();
			IHaivenJsonNode member;
			if (node.TryGetProperty("emoji", out member))
				value.Emoji = HaivenJsonRead.String(member, "WsPresenceEventStatus.emoji");
			else
				throw HaivenJsonRead.Missing("WsPresenceEventStatus.emoji");
			if (node.TryGetProperty("text", out member))
				value.Text = HaivenJsonRead.String(member, "WsPresenceEventStatus.text");
			else
				throw HaivenJsonRead.Missing("WsPresenceEventStatus.text");
			if (node.TryGetProperty("expiresAt", out member))
				value.ExpiresAt = HaivenJsonRead.NullableString(member, "WsPresenceEventStatus.expiresAt");
			else
				throw HaivenJsonRead.Missing("WsPresenceEventStatus.expiresAt");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsPresenceEventStatus value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Emoji != null)
			{
				writer.WritePropertyName("emoji");
				writer.WriteString(value.Emoji);
			}
			if (value.Text != null)
			{
				writer.WritePropertyName("text");
				writer.WriteString(value.Text);
			}
			if (value.ExpiresAt != null)
			{
				writer.WritePropertyName("expiresAt");
				writer.WriteString(value.ExpiresAt);
			}
			else
			{
				writer.WritePropertyName("expiresAt");
				writer.WriteNull();
			}
			writer.WriteEndObject();
		}

		internal static WsPresenceEventAvailability ReadWsPresenceEventAvailability(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsPresenceEventAvailability();
			IHaivenJsonNode member;
			if (node.TryGetProperty("state", out member))
				value.State = HaivenJsonRead.String(member, "WsPresenceEventAvailability.state");
			else
				throw HaivenJsonRead.Missing("WsPresenceEventAvailability.state");
			if (node.TryGetProperty("expiresAt", out member))
				value.ExpiresAt = HaivenJsonRead.NullableString(member, "WsPresenceEventAvailability.expiresAt");
			else
				throw HaivenJsonRead.Missing("WsPresenceEventAvailability.expiresAt");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsPresenceEventAvailability value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.State != null)
			{
				writer.WritePropertyName("state");
				writer.WriteString(value.State);
			}
			if (value.ExpiresAt != null)
			{
				writer.WritePropertyName("expiresAt");
				writer.WriteString(value.ExpiresAt);
			}
			else
			{
				writer.WritePropertyName("expiresAt");
				writer.WriteNull();
			}
			writer.WriteEndObject();
		}

		internal static WsPresenceEvent ReadWsPresenceEvent(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsPresenceEvent();
			IHaivenJsonNode member;
			if (node.TryGetProperty("userId", out member))
				value.UserId = HaivenJsonRead.String(member, "WsPresenceEvent.userId");
			else
				throw HaivenJsonRead.Missing("WsPresenceEvent.userId");
			if (node.TryGetProperty("availability", out member))
				value.Availability = HaivenJsonRead.OrNull<WsPresenceEventAvailability>(member, "WsPresenceEvent.availability", ReadWsPresenceEventAvailability);
			else
				throw HaivenJsonRead.Missing("WsPresenceEvent.availability");
			if (node.TryGetProperty("status", out member))
				value.Status = HaivenJsonRead.OrNull<WsPresenceEventStatus>(member, "WsPresenceEvent.status", ReadWsPresenceEventStatus);
			else
				throw HaivenJsonRead.Missing("WsPresenceEvent.status");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsPresenceEvent value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.UserId != null)
			{
				writer.WritePropertyName("userId");
				writer.WriteString(value.UserId);
			}
			if (value.Availability != null)
			{
				writer.WritePropertyName("availability");
				Write(writer, value.Availability, codec);
			}
			if (value.Status != null)
			{
				writer.WritePropertyName("status");
				Write(writer, value.Status, codec);
			}
			writer.WriteEndObject();
		}

		internal static WsServerEvent ReadWsServerEvent(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsServerEvent();
			IHaivenJsonNode member;
			if (node.TryGetProperty("type", out member))
				value.Type = HaivenJsonRead.String(member, "WsServerEvent.type");
			else
				throw HaivenJsonRead.Missing("WsServerEvent.type");
			if (node.TryGetProperty("payload", out member))
				value.Payload = HaivenJsonRead.Any(member);
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsServerEvent value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Type != null)
			{
				writer.WritePropertyName("type");
				writer.WriteString(value.Type);
			}
			if (value.Payload != null)
			{
				writer.WritePropertyName("payload");
				HaivenJsonWrite.Value(writer, value.Payload, codec);
			}
			writer.WriteEndObject();
		}

		internal static WsServerReply ReadWsServerReply(IHaivenJsonNode node, string path)
		{
			HaivenJsonRead.ExpectObject(node, path);
			var value = new WsServerReply();
			IHaivenJsonNode member;
			if (node.TryGetProperty("type", out member))
				value.Type = HaivenJsonRead.String(member, "WsServerReply.type");
			else
				throw HaivenJsonRead.Missing("WsServerReply.type");
			if (node.TryGetProperty("requestId", out member))
				value.RequestId = HaivenJsonRead.String(member, "WsServerReply.requestId");
			else
				throw HaivenJsonRead.Missing("WsServerReply.requestId");
			if (node.TryGetProperty("success", out member))
				value.Success = HaivenJsonRead.NullableBoolean(member, "WsServerReply.success");
			if (node.TryGetProperty("payload", out member))
				value.Payload = HaivenJsonRead.Any(member);
			if (node.TryGetProperty("error", out member))
				value.Error = HaivenJsonRead.NullableString(member, "WsServerReply.error");
			return value;
		}

		internal static void Write(IHaivenJsonWriter writer, WsServerReply value, IHaivenJsonCodec codec)
		{
			writer.WriteStartObject();
			if (value.Type != null)
			{
				writer.WritePropertyName("type");
				writer.WriteString(value.Type);
			}
			if (value.RequestId != null)
			{
				writer.WritePropertyName("requestId");
				writer.WriteString(value.RequestId);
			}
			if (value.Success != null)
			{
				writer.WritePropertyName("success");
				writer.WriteBoolean(value.Success.Value);
			}
			if (value.Payload != null)
			{
				writer.WritePropertyName("payload");
				HaivenJsonWrite.Value(writer, value.Payload, codec);
			}
			if (value.Error != null)
			{
				writer.WritePropertyName("error");
				writer.WriteString(value.Error);
			}
			writer.WriteEndObject();
		}

		/// <summary>The <c>ChatActiveChannel</c> contract: <c>string</c>.</summary>
		internal static string ReadChatActiveChannel(IHaivenJsonNode node, string path) =>
			HaivenJsonRead.String(node, path);

		/// <summary>The <c>NotificationList</c> contract: <c>System.Collections.Generic.List&lt;NotificationListItem&gt;</c>.</summary>
		internal static System.Collections.Generic.List<NotificationListItem> ReadNotificationList(IHaivenJsonNode node, string path) =>
			HaivenJsonRead.List<NotificationListItem>(node, path, ReadNotificationListItem);

		/// <summary>The <c>WsAuthToken</c> contract: <c>string</c>.</summary>
		internal static string ReadWsAuthToken(IHaivenJsonNode node, string path) =>
			HaivenJsonRead.String(node, path);

		/// <summary>The <c>WsChatActiveChannelRequest</c> contract: <c>string</c>.</summary>
		internal static string ReadWsChatActiveChannelRequest(IHaivenJsonNode node, string path) =>
			HaivenJsonRead.String(node, path);

		internal static bool TryWrite(IHaivenJsonWriter writer, object value, IHaivenJsonCodec codec)
		{
			switch (value)
			{
				case AccountIdentityLinkFailed v0: Write(writer, v0, codec); return true;
				case AccountIdentityLinked v1: Write(writer, v1, codec); return true;
				case AgegateUpdated v2: Write(writer, v2, codec); return true;
				case ChatChannelRemoved v3: Write(writer, v3, codec); return true;
				case ChatChannel v4: Write(writer, v4, codec); return true;
				case ChatCommunityDeleted v5: Write(writer, v5, codec); return true;
				case ChatCommunityMemberUser v6: Write(writer, v6, codec); return true;
				case ChatCommunityMember v7: Write(writer, v7, codec); return true;
				case ChatCommunityUpdate v8: Write(writer, v8, codec); return true;
				case ChatDmFriendUser v9: Write(writer, v9, codec); return true;
				case ChatDmFriend v10: Write(writer, v10, codec); return true;
				case ChatDm v11: Write(writer, v11, codec); return true;
				case ChatEditRequest v12: Write(writer, v12, codec); return true;
				case ChatMessageModerated v13: Write(writer, v13, codec); return true;
				case ChatMessageReactionUser v14: Write(writer, v14, codec); return true;
				case ChatMessageReactionEmoji v15: Write(writer, v15, codec); return true;
				case ChatMessageReaction v16: Write(writer, v16, codec); return true;
				case ChatMessageSubmissionMessageCustomEmojiItem v17: Write(writer, v17, codec); return true;
				case ChatMessageSubmissionMessageAuthor v18: Write(writer, v18, codec); return true;
				case ChatMessageSubmissionMessage v19: Write(writer, v19, codec); return true;
				case ChatMessageSubmission v20: Write(writer, v20, codec); return true;
				case ChatMessageCustomEmojiItem v21: Write(writer, v21, codec); return true;
				case ChatMessageAuthor v22: Write(writer, v22, codec); return true;
				case ChatMessage v23: Write(writer, v23, codec); return true;
				case ChatSendRequest v24: Write(writer, v24, codec); return true;
				case ChatTyping v25: Write(writer, v25, codec); return true;
				case ContentSafetyInput v26: Write(writer, v26, codec); return true;
				case DepotBuildLaunch v27: Write(writer, v27, codec); return true;
				case DepotBuild v28: Write(writer, v28, codec); return true;
				case EntitlementsUpdated v29: Write(writer, v29, codec); return true;
				case ErrorGuidanceMapItem v30: Write(writer, v30, codec); return true;
				case ErrorGuidanceRecordsItemTombstone v31: Write(writer, v31, codec); return true;
				case ErrorGuidanceRecordsItem v32: Write(writer, v32, codec); return true;
				case ErrorGuidanceCategoriesItem v33: Write(writer, v33, codec); return true;
				case ErrorGuidance v34: Write(writer, v34, codec); return true;
				case FriendRelationshipPresenceStatusEmoji v35: Write(writer, v35, codec); return true;
				case FriendRelationshipPresenceStatus v36: Write(writer, v36, codec); return true;
				case FriendRelationshipPresenceAvailability v37: Write(writer, v37, codec); return true;
				case FriendRelationshipPresence v38: Write(writer, v38, codec); return true;
				case FriendRelationship v39: Write(writer, v39, codec); return true;
				case FriendRemoved v40: Write(writer, v40, codec); return true;
				case FriendRequest v41: Write(writer, v41, codec); return true;
				case LocalSafetyAssessment v42: Write(writer, v42, codec); return true;
				case Motd v43: Write(writer, v43, codec); return true;
				case NotificationDelete v44: Write(writer, v44, codec); return true;
				case NotificationGetRequest v45: Write(writer, v45, codec); return true;
				case NotificationListItem v46: Write(writer, v46, codec); return true;
				case NotificationReadRequest v47: Write(writer, v47, codec); return true;
				case NotificationUpdateRequest v48: Write(writer, v48, codec); return true;
				case Notification v49: Write(writer, v49, codec); return true;
				case OfflineEntitlementsSnapshotEntitlementsItem v50: Write(writer, v50, codec); return true;
				case OfflineEntitlementsSnapshot v51: Write(writer, v51, codec); return true;
				case OfflineInventorySnapshotItemsItem v52: Write(writer, v52, codec); return true;
				case OfflineInventorySnapshot v53: Write(writer, v53, codec); return true;
				case OfflineKeySetKeysItem v54: Write(writer, v54, codec); return true;
				case OfflineKeySet v55: Write(writer, v55, codec); return true;
				case P2pIceServersReplyIceServersItem v56: Write(writer, v56, codec); return true;
				case P2pIceServersReply v57: Write(writer, v57, codec); return true;
				case P2pSignalAckEvent v58: Write(writer, v58, codec); return true;
				case P2pSignalAck v59: Write(writer, v59, codec); return true;
				case P2pSignalReceived v60: Write(writer, v60, codec); return true;
				case P2pSignal v61: Write(writer, v61, codec); return true;
				case PresenceStatusEmoji v62: Write(writer, v62, codec); return true;
				case PresenceStatus v63: Write(writer, v63, codec); return true;
				case PresenceAvailability v64: Write(writer, v64, codec); return true;
				case Presence v65: Write(writer, v65, codec); return true;
				case SafetyBundleManifest v66: Write(writer, v66, codec); return true;
				case SessionChatDeclared v67: Write(writer, v67, codec); return true;
				case SessionClosed v68: Write(writer, v68, codec); return true;
				case SessionMemberJoined v69: Write(writer, v69, codec); return true;
				case SessionMemberLeft v70: Write(writer, v70, codec); return true;
				case SessionPeerConnected v71: Write(writer, v71, codec); return true;
				case SessionResumeReply v72: Write(writer, v72, codec); return true;
				case SessionResumeRequest v73: Write(writer, v73, codec); return true;
				case SessionUpdated v74: Write(writer, v74, codec); return true;
				case SetupManifestEnginesItemStepsItem v75: Write(writer, v75, codec); return true;
				case SetupManifestEnginesItemInstall v76: Write(writer, v76, codec); return true;
				case SetupManifestEnginesItemConfigFile v77: Write(writer, v77, codec); return true;
				case SetupManifestEnginesItem v78: Write(writer, v78, codec); return true;
				case SetupManifestConfigKeysItem v79: Write(writer, v79, codec); return true;
				case SetupManifestEnvironmentsItem v80: Write(writer, v80, codec); return true;
				case SetupManifestUrlTemplates v81: Write(writer, v81, codec); return true;
				case SetupManifest v82: Write(writer, v82, codec); return true;
				case SignedDepotBuildSignaturesItem v83: Write(writer, v83, codec); return true;
				case SignedDepotBuild v84: Write(writer, v84, codec); return true;
				case WsAuthExpiredDroppedTypesItem v85: Write(writer, v85, codec); return true;
				case WsAuthExpiredDropped v86: Write(writer, v86, codec); return true;
				case WsAuthRequestSdk v87: Write(writer, v87, codec); return true;
				case WsAuthRequest v88: Write(writer, v88, codec); return true;
				case WsChatChannelEvent v89: Write(writer, v89, codec); return true;
				case WsChatDmEventFriend v90: Write(writer, v90, codec); return true;
				case WsChatDmEvent v91: Write(writer, v91, codec); return true;
				case WsChatEditRequest v92: Write(writer, v92, codec); return true;
				case WsChatMemberEvent v93: Write(writer, v93, codec); return true;
				case WsChatMessageEvent v94: Write(writer, v94, codec); return true;
				case WsChatSendRequest v95: Write(writer, v95, codec); return true;
				case WsChatServerEvent v96: Write(writer, v96, codec); return true;
				case WsChatTypingEvent v97: Write(writer, v97, codec); return true;
				case WsChatTypingRequest v98: Write(writer, v98, codec); return true;
				case WsClientFrame v99: Write(writer, v99, codec); return true;
				case WsDroppedFramesTypesItem v100: Write(writer, v100, codec); return true;
				case WsDroppedFrames v101: Write(writer, v101, codec); return true;
				case WsHandshakeSdk v102: Write(writer, v102, codec); return true;
				case WsHandshakeContract v103: Write(writer, v103, codec); return true;
				case WsHandshake v104: Write(writer, v104, codec); return true;
				case WsNotificationGetRequest v105: Write(writer, v105, codec); return true;
				case WsNotificationReadRequest v106: Write(writer, v106, codec); return true;
				case WsNotificationUpdateRequest v107: Write(writer, v107, codec); return true;
				case WsNotification v108: Write(writer, v108, codec); return true;
				case WsPresenceEventStatus v109: Write(writer, v109, codec); return true;
				case WsPresenceEventAvailability v110: Write(writer, v110, codec); return true;
				case WsPresenceEvent v111: Write(writer, v111, codec); return true;
				case WsServerEvent v112: Write(writer, v112, codec); return true;
				case WsServerReply v113: Write(writer, v113, codec); return true;
				default: return false;
			}
		}

		internal static bool TryRead(Type type, IHaivenJsonNode node, out object? value)
		{
			if (type == typeof(AccountIdentityLinkFailed)) { value = ReadAccountIdentityLinkFailed(node, "AccountIdentityLinkFailed"); return true; }
			if (type == typeof(AccountIdentityLinked)) { value = ReadAccountIdentityLinked(node, "AccountIdentityLinked"); return true; }
			if (type == typeof(AgegateUpdated)) { value = ReadAgegateUpdated(node, "AgegateUpdated"); return true; }
			if (type == typeof(ChatChannelRemoved)) { value = ReadChatChannelRemoved(node, "ChatChannelRemoved"); return true; }
			if (type == typeof(ChatChannel)) { value = ReadChatChannel(node, "ChatChannel"); return true; }
			if (type == typeof(ChatCommunityDeleted)) { value = ReadChatCommunityDeleted(node, "ChatCommunityDeleted"); return true; }
			if (type == typeof(ChatCommunityMemberUser)) { value = ReadChatCommunityMemberUser(node, "ChatCommunityMemberUser"); return true; }
			if (type == typeof(ChatCommunityMember)) { value = ReadChatCommunityMember(node, "ChatCommunityMember"); return true; }
			if (type == typeof(ChatCommunityUpdate)) { value = ReadChatCommunityUpdate(node, "ChatCommunityUpdate"); return true; }
			if (type == typeof(ChatDmFriendUser)) { value = ReadChatDmFriendUser(node, "ChatDmFriendUser"); return true; }
			if (type == typeof(ChatDmFriend)) { value = ReadChatDmFriend(node, "ChatDmFriend"); return true; }
			if (type == typeof(ChatDm)) { value = ReadChatDm(node, "ChatDm"); return true; }
			if (type == typeof(ChatEditRequest)) { value = ReadChatEditRequest(node, "ChatEditRequest"); return true; }
			if (type == typeof(ChatMessageModerated)) { value = ReadChatMessageModerated(node, "ChatMessageModerated"); return true; }
			if (type == typeof(ChatMessageReactionUser)) { value = ReadChatMessageReactionUser(node, "ChatMessageReactionUser"); return true; }
			if (type == typeof(ChatMessageReactionEmoji)) { value = ReadChatMessageReactionEmoji(node, "ChatMessageReactionEmoji"); return true; }
			if (type == typeof(ChatMessageReaction)) { value = ReadChatMessageReaction(node, "ChatMessageReaction"); return true; }
			if (type == typeof(ChatMessageSubmissionMessageCustomEmojiItem)) { value = ReadChatMessageSubmissionMessageCustomEmojiItem(node, "ChatMessageSubmissionMessageCustomEmojiItem"); return true; }
			if (type == typeof(ChatMessageSubmissionMessageAuthor)) { value = ReadChatMessageSubmissionMessageAuthor(node, "ChatMessageSubmissionMessageAuthor"); return true; }
			if (type == typeof(ChatMessageSubmissionMessage)) { value = ReadChatMessageSubmissionMessage(node, "ChatMessageSubmissionMessage"); return true; }
			if (type == typeof(ChatMessageSubmission)) { value = ReadChatMessageSubmission(node, "ChatMessageSubmission"); return true; }
			if (type == typeof(ChatMessageCustomEmojiItem)) { value = ReadChatMessageCustomEmojiItem(node, "ChatMessageCustomEmojiItem"); return true; }
			if (type == typeof(ChatMessageAuthor)) { value = ReadChatMessageAuthor(node, "ChatMessageAuthor"); return true; }
			if (type == typeof(ChatMessage)) { value = ReadChatMessage(node, "ChatMessage"); return true; }
			if (type == typeof(ChatSendRequest)) { value = ReadChatSendRequest(node, "ChatSendRequest"); return true; }
			if (type == typeof(ChatTyping)) { value = ReadChatTyping(node, "ChatTyping"); return true; }
			if (type == typeof(ContentSafetyInput)) { value = ReadContentSafetyInput(node, "ContentSafetyInput"); return true; }
			if (type == typeof(DepotBuildLaunch)) { value = ReadDepotBuildLaunch(node, "DepotBuildLaunch"); return true; }
			if (type == typeof(DepotBuild)) { value = ReadDepotBuild(node, "DepotBuild"); return true; }
			if (type == typeof(EntitlementsUpdated)) { value = ReadEntitlementsUpdated(node, "EntitlementsUpdated"); return true; }
			if (type == typeof(ErrorGuidanceMapItem)) { value = ReadErrorGuidanceMapItem(node, "ErrorGuidanceMapItem"); return true; }
			if (type == typeof(ErrorGuidanceRecordsItemTombstone)) { value = ReadErrorGuidanceRecordsItemTombstone(node, "ErrorGuidanceRecordsItemTombstone"); return true; }
			if (type == typeof(ErrorGuidanceRecordsItem)) { value = ReadErrorGuidanceRecordsItem(node, "ErrorGuidanceRecordsItem"); return true; }
			if (type == typeof(ErrorGuidanceCategoriesItem)) { value = ReadErrorGuidanceCategoriesItem(node, "ErrorGuidanceCategoriesItem"); return true; }
			if (type == typeof(ErrorGuidance)) { value = ReadErrorGuidance(node, "ErrorGuidance"); return true; }
			if (type == typeof(FriendRelationshipPresenceStatusEmoji)) { value = ReadFriendRelationshipPresenceStatusEmoji(node, "FriendRelationshipPresenceStatusEmoji"); return true; }
			if (type == typeof(FriendRelationshipPresenceStatus)) { value = ReadFriendRelationshipPresenceStatus(node, "FriendRelationshipPresenceStatus"); return true; }
			if (type == typeof(FriendRelationshipPresenceAvailability)) { value = ReadFriendRelationshipPresenceAvailability(node, "FriendRelationshipPresenceAvailability"); return true; }
			if (type == typeof(FriendRelationshipPresence)) { value = ReadFriendRelationshipPresence(node, "FriendRelationshipPresence"); return true; }
			if (type == typeof(FriendRelationship)) { value = ReadFriendRelationship(node, "FriendRelationship"); return true; }
			if (type == typeof(FriendRemoved)) { value = ReadFriendRemoved(node, "FriendRemoved"); return true; }
			if (type == typeof(FriendRequest)) { value = ReadFriendRequest(node, "FriendRequest"); return true; }
			if (type == typeof(LocalSafetyAssessment)) { value = ReadLocalSafetyAssessment(node, "LocalSafetyAssessment"); return true; }
			if (type == typeof(Motd)) { value = ReadMotd(node, "Motd"); return true; }
			if (type == typeof(NotificationDelete)) { value = ReadNotificationDelete(node, "NotificationDelete"); return true; }
			if (type == typeof(NotificationGetRequest)) { value = ReadNotificationGetRequest(node, "NotificationGetRequest"); return true; }
			if (type == typeof(NotificationListItem)) { value = ReadNotificationListItem(node, "NotificationListItem"); return true; }
			if (type == typeof(NotificationReadRequest)) { value = ReadNotificationReadRequest(node, "NotificationReadRequest"); return true; }
			if (type == typeof(NotificationUpdateRequest)) { value = ReadNotificationUpdateRequest(node, "NotificationUpdateRequest"); return true; }
			if (type == typeof(Notification)) { value = ReadNotification(node, "Notification"); return true; }
			if (type == typeof(OfflineEntitlementsSnapshotEntitlementsItem)) { value = ReadOfflineEntitlementsSnapshotEntitlementsItem(node, "OfflineEntitlementsSnapshotEntitlementsItem"); return true; }
			if (type == typeof(OfflineEntitlementsSnapshot)) { value = ReadOfflineEntitlementsSnapshot(node, "OfflineEntitlementsSnapshot"); return true; }
			if (type == typeof(OfflineInventorySnapshotItemsItem)) { value = ReadOfflineInventorySnapshotItemsItem(node, "OfflineInventorySnapshotItemsItem"); return true; }
			if (type == typeof(OfflineInventorySnapshot)) { value = ReadOfflineInventorySnapshot(node, "OfflineInventorySnapshot"); return true; }
			if (type == typeof(OfflineKeySetKeysItem)) { value = ReadOfflineKeySetKeysItem(node, "OfflineKeySetKeysItem"); return true; }
			if (type == typeof(OfflineKeySet)) { value = ReadOfflineKeySet(node, "OfflineKeySet"); return true; }
			if (type == typeof(P2pIceServersReplyIceServersItem)) { value = ReadP2pIceServersReplyIceServersItem(node, "P2pIceServersReplyIceServersItem"); return true; }
			if (type == typeof(P2pIceServersReply)) { value = ReadP2pIceServersReply(node, "P2pIceServersReply"); return true; }
			if (type == typeof(P2pSignalAckEvent)) { value = ReadP2pSignalAckEvent(node, "P2pSignalAckEvent"); return true; }
			if (type == typeof(P2pSignalAck)) { value = ReadP2pSignalAck(node, "P2pSignalAck"); return true; }
			if (type == typeof(P2pSignalReceived)) { value = ReadP2pSignalReceived(node, "P2pSignalReceived"); return true; }
			if (type == typeof(P2pSignal)) { value = ReadP2pSignal(node, "P2pSignal"); return true; }
			if (type == typeof(PresenceStatusEmoji)) { value = ReadPresenceStatusEmoji(node, "PresenceStatusEmoji"); return true; }
			if (type == typeof(PresenceStatus)) { value = ReadPresenceStatus(node, "PresenceStatus"); return true; }
			if (type == typeof(PresenceAvailability)) { value = ReadPresenceAvailability(node, "PresenceAvailability"); return true; }
			if (type == typeof(Presence)) { value = ReadPresence(node, "Presence"); return true; }
			if (type == typeof(SafetyBundleManifest)) { value = ReadSafetyBundleManifest(node, "SafetyBundleManifest"); return true; }
			if (type == typeof(SessionChatDeclared)) { value = ReadSessionChatDeclared(node, "SessionChatDeclared"); return true; }
			if (type == typeof(SessionClosed)) { value = ReadSessionClosed(node, "SessionClosed"); return true; }
			if (type == typeof(SessionMemberJoined)) { value = ReadSessionMemberJoined(node, "SessionMemberJoined"); return true; }
			if (type == typeof(SessionMemberLeft)) { value = ReadSessionMemberLeft(node, "SessionMemberLeft"); return true; }
			if (type == typeof(SessionPeerConnected)) { value = ReadSessionPeerConnected(node, "SessionPeerConnected"); return true; }
			if (type == typeof(SessionResumeReply)) { value = ReadSessionResumeReply(node, "SessionResumeReply"); return true; }
			if (type == typeof(SessionResumeRequest)) { value = ReadSessionResumeRequest(node, "SessionResumeRequest"); return true; }
			if (type == typeof(SessionUpdated)) { value = ReadSessionUpdated(node, "SessionUpdated"); return true; }
			if (type == typeof(SetupManifestEnginesItemStepsItem)) { value = ReadSetupManifestEnginesItemStepsItem(node, "SetupManifestEnginesItemStepsItem"); return true; }
			if (type == typeof(SetupManifestEnginesItemInstall)) { value = ReadSetupManifestEnginesItemInstall(node, "SetupManifestEnginesItemInstall"); return true; }
			if (type == typeof(SetupManifestEnginesItemConfigFile)) { value = ReadSetupManifestEnginesItemConfigFile(node, "SetupManifestEnginesItemConfigFile"); return true; }
			if (type == typeof(SetupManifestEnginesItem)) { value = ReadSetupManifestEnginesItem(node, "SetupManifestEnginesItem"); return true; }
			if (type == typeof(SetupManifestConfigKeysItem)) { value = ReadSetupManifestConfigKeysItem(node, "SetupManifestConfigKeysItem"); return true; }
			if (type == typeof(SetupManifestEnvironmentsItem)) { value = ReadSetupManifestEnvironmentsItem(node, "SetupManifestEnvironmentsItem"); return true; }
			if (type == typeof(SetupManifestUrlTemplates)) { value = ReadSetupManifestUrlTemplates(node, "SetupManifestUrlTemplates"); return true; }
			if (type == typeof(SetupManifest)) { value = ReadSetupManifest(node, "SetupManifest"); return true; }
			if (type == typeof(SignedDepotBuildSignaturesItem)) { value = ReadSignedDepotBuildSignaturesItem(node, "SignedDepotBuildSignaturesItem"); return true; }
			if (type == typeof(SignedDepotBuild)) { value = ReadSignedDepotBuild(node, "SignedDepotBuild"); return true; }
			if (type == typeof(WsAuthExpiredDroppedTypesItem)) { value = ReadWsAuthExpiredDroppedTypesItem(node, "WsAuthExpiredDroppedTypesItem"); return true; }
			if (type == typeof(WsAuthExpiredDropped)) { value = ReadWsAuthExpiredDropped(node, "WsAuthExpiredDropped"); return true; }
			if (type == typeof(WsAuthRequestSdk)) { value = ReadWsAuthRequestSdk(node, "WsAuthRequestSdk"); return true; }
			if (type == typeof(WsAuthRequest)) { value = ReadWsAuthRequest(node, "WsAuthRequest"); return true; }
			if (type == typeof(WsChatChannelEvent)) { value = ReadWsChatChannelEvent(node, "WsChatChannelEvent"); return true; }
			if (type == typeof(WsChatDmEventFriend)) { value = ReadWsChatDmEventFriend(node, "WsChatDmEventFriend"); return true; }
			if (type == typeof(WsChatDmEvent)) { value = ReadWsChatDmEvent(node, "WsChatDmEvent"); return true; }
			if (type == typeof(WsChatEditRequest)) { value = ReadWsChatEditRequest(node, "WsChatEditRequest"); return true; }
			if (type == typeof(WsChatMemberEvent)) { value = ReadWsChatMemberEvent(node, "WsChatMemberEvent"); return true; }
			if (type == typeof(WsChatMessageEvent)) { value = ReadWsChatMessageEvent(node, "WsChatMessageEvent"); return true; }
			if (type == typeof(WsChatSendRequest)) { value = ReadWsChatSendRequest(node, "WsChatSendRequest"); return true; }
			if (type == typeof(WsChatServerEvent)) { value = ReadWsChatServerEvent(node, "WsChatServerEvent"); return true; }
			if (type == typeof(WsChatTypingEvent)) { value = ReadWsChatTypingEvent(node, "WsChatTypingEvent"); return true; }
			if (type == typeof(WsChatTypingRequest)) { value = ReadWsChatTypingRequest(node, "WsChatTypingRequest"); return true; }
			if (type == typeof(WsClientFrame)) { value = ReadWsClientFrame(node, "WsClientFrame"); return true; }
			if (type == typeof(WsDroppedFramesTypesItem)) { value = ReadWsDroppedFramesTypesItem(node, "WsDroppedFramesTypesItem"); return true; }
			if (type == typeof(WsDroppedFrames)) { value = ReadWsDroppedFrames(node, "WsDroppedFrames"); return true; }
			if (type == typeof(WsHandshakeSdk)) { value = ReadWsHandshakeSdk(node, "WsHandshakeSdk"); return true; }
			if (type == typeof(WsHandshakeContract)) { value = ReadWsHandshakeContract(node, "WsHandshakeContract"); return true; }
			if (type == typeof(WsHandshake)) { value = ReadWsHandshake(node, "WsHandshake"); return true; }
			if (type == typeof(WsNotificationGetRequest)) { value = ReadWsNotificationGetRequest(node, "WsNotificationGetRequest"); return true; }
			if (type == typeof(WsNotificationReadRequest)) { value = ReadWsNotificationReadRequest(node, "WsNotificationReadRequest"); return true; }
			if (type == typeof(WsNotificationUpdateRequest)) { value = ReadWsNotificationUpdateRequest(node, "WsNotificationUpdateRequest"); return true; }
			if (type == typeof(WsNotification)) { value = ReadWsNotification(node, "WsNotification"); return true; }
			if (type == typeof(WsPresenceEventStatus)) { value = ReadWsPresenceEventStatus(node, "WsPresenceEventStatus"); return true; }
			if (type == typeof(WsPresenceEventAvailability)) { value = ReadWsPresenceEventAvailability(node, "WsPresenceEventAvailability"); return true; }
			if (type == typeof(WsPresenceEvent)) { value = ReadWsPresenceEvent(node, "WsPresenceEvent"); return true; }
			if (type == typeof(WsServerEvent)) { value = ReadWsServerEvent(node, "WsServerEvent"); return true; }
			if (type == typeof(WsServerReply)) { value = ReadWsServerReply(node, "WsServerReply"); return true; }
			if (type == typeof(System.Collections.Generic.List<NotificationListItem>)) { value = ReadNotificationList(node, "NotificationList"); return true; }
			value = null;
			return false;
		}
	}
}
