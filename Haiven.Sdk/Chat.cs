using System;
using System.Collections.Generic;
using System.Linq;
using Haiven.Sdk.Contracts.V0;

namespace Haiven.Sdk
{
    /// <summary>Where a message this player sent stands.</summary>
    public enum OutgoingChatState
    {
        /// <summary>Written, or queued until the session authenticates; no reply yet.</summary>
        Sending,
        /// <summary>
        /// Not answered: the socket closed before the reply, or the send waits for
        /// its channel (a session channel during a resume). It is sent again under
        /// the same client message id once a session can carry it.
        /// </summary>
        Unconfirmed,
        /// <summary>Accepted and visible to the channel (<c>allowed</c> or <c>warned</c>).</summary>
        Accepted,
        /// <summary>
        /// Accepted but held for moderation (<c>pending</c> or <c>review_pending</c>).
        /// Not final: a later <c>chat.message.moderated</c> moves it on.
        /// </summary>
        Held,
        /// <summary>Accepted but not shown (<c>hidden</c> or <c>blocked</c>).</summary>
        Removed,
        /// <summary>Refused with an error code; resending the same message cannot succeed.</summary>
        Refused,
    }

    /// <summary>One message this player sent, tracked by its client message id.</summary>
    public sealed class OutgoingChatMessage
    {
        internal OutgoingChatMessage(string clientMessageId, string channelId, string content, string? parentMessageId)
        {
            ClientMessageId = clientMessageId;
            ChannelId = channelId;
            Content = content;
            ParentMessageId = parentMessageId;
        }

        /// <summary>The deduplication key: a resend under it is the same message to the server.</summary>
        public string ClientMessageId { get; }
        public string ChannelId { get; }
        public string Content { get; }
        public string? ParentMessageId { get; }
        public OutgoingChatState State { get; internal set; } = OutgoingChatState.Sending;
        /// <summary>The server's message id, once a reply named it.</summary>
        public string? MessageId { get; internal set; }
        /// <summary>The server's moderation state, as the reply or a later <c>chat.message.moderated</c> carried it.</summary>
        public string? ModerationState { get; internal set; }
        /// <summary>The error code of a refusal.</summary>
        public string? Error { get; internal set; }
    }

    /// <summary>
    /// Headless chat over the session core: send, receive and typing, with no UI.
    ///
    /// A session is one socket, so this sits above sessions. Each send carries a
    /// client message id. When a socket closes before a send's reply, the send
    /// becomes <see cref="OutgoingChatState.Unconfirmed"/>, and <see cref="Attach"/>
    /// on the next session resends it under the same id. The server treats that
    /// as the same message (clientMessageId deduplication), so a
    /// lost reply never becomes a lost or doubled message.
    ///
    /// A held message stays in the outbox. The server tells only its author when a
    /// later moderation decision changes it, with <c>chat.message.moderated</c>
    /// carrying the client message id, and that moves the message to its new state.
    ///
    /// Nothing here throws on a network failure: a send without a usable session
    /// is kept and resent on attach. That is what keeps a chat failure from
    /// interrupting gameplay.
    /// </summary>
    public sealed class HaivenChat : IDisposable
    {
        private readonly Func<string> newClientMessageId;
        private readonly List<OutgoingChatMessage> outbox = new List<OutgoingChatMessage>();
        // The request each in-flight send went out under, on the attached session.
        private readonly Dictionary<string, OutgoingChatMessage> byRequestId = new Dictionary<string, OutgoingChatMessage>();
        // Channels whose sends wait until every gate on them opens, such as a P2P
        // session's channel while the participation resumes on a new socket. A
        // channel can have several, one for each filter built on it.
        private readonly Dictionary<string, List<Func<HaivenSessionCore, bool>>> gates =
            new Dictionary<string, List<Func<HaivenSessionCore, bool>>>();
        private HaivenSessionCore? session;
        // The channel marked open with chat.channel.active, whether that mark was written,
        // and which session wrote it. A new socket must write it again; a second filter
        // restoring the same channel on that socket must not.
        private string? activeChannelId;
        private bool activeChannelWritten;
        private HaivenSessionCore? activeChannelSession;

        public HaivenChat(Func<string>? newClientMessageId = null)
        {
            this.newClientMessageId = newClientMessageId ?? (() => Guid.NewGuid().ToString());
        }

        /// <summary>Messages this player sent, oldest first, until <see cref="Forget"/>.</summary>
        public IReadOnlyList<OutgoingChatMessage> Outbox => outbox;

        /// <summary>Raised whenever an outgoing message changes state, including a held message a later moderation decision settles.</summary>
        public event Action<OutgoingChatMessage>? OutgoingChanged;

        /// <summary><c>chat.message</c>: a message reached a channel this player is in.</summary>
        public event Action<ChatMessage>? MessageReceived;

        /// <summary><c>chat.message.updated</c>: a message was edited.</summary>
        public event Action<ChatMessage>? MessageUpdated;

        /// <summary><c>chat.message.deleted</c>: a message was deleted.</summary>
        public event Action<ChatMessage>? MessageDeleted;

        /// <summary><c>chat.typing</c>: someone is typing.</summary>
        public event Action<ChatTyping>? Typing;

        /// <summary>The channel marked open with <see cref="SetActiveChannel"/>, if any.</summary>
        public string? ActiveChannelId => activeChannelId;

        /// <summary>
        /// Uses this session from now on, and resends every unconfirmed message
        /// through it. It also writes a <see cref="SetActiveChannel"/> mark that no
        /// session has written yet. Attach each new session after a reconnect.
        /// </summary>
        public void Attach(HaivenSessionCore next)
        {
            if (next is null) throw new ArgumentNullException(nameof(next));
            Detach();
            session = next;
            next.ReplyReceived += OnReply;
            next.EventReceived += OnEvent;
            next.Closed += OnClosed;
            foreach (var message in outbox.Where(m => m.State == OutgoingChatState.Unconfirmed && !Waits(m.ChannelId)).ToList())
            {
                Write(message);
            }
            if (!activeChannelWritten) WriteActiveChannel();
        }

        /// <summary>Sends a message, or keeps it to send on the next attach.</summary>
        public OutgoingChatMessage Send(string channelId, string content, string? parentMessageId = null)
        {
            if (string.IsNullOrEmpty(channelId)) throw new ArgumentException("haiven: channelId is required", nameof(channelId));
            if (content is null) throw new ArgumentNullException(nameof(content));
            var message = new OutgoingChatMessage(newClientMessageId(), channelId, content, parentMessageId);
            outbox.Add(message);
            if (session is { State: not HaivenSessionState.Closed } && !Waits(channelId)) Write(message);
            else Change(message, OutgoingChatState.Unconfirmed);
            return message;
        }

        /// <summary>Sends <c>chat.typing</c> with <c>isTyping</c> true. Typing is best effort and is never resent.</summary>
        public void SendTyping(string channelId)
        {
            if (session is { State: not HaivenSessionState.Closed } && !Waits(channelId))
            {
                session.Send(WsTypes.ChatTyping, new ChatTyping { ChannelId = channelId, IsTyping = true });
            }
        }

        /// <summary>
        /// Marks <paramref name="channelId"/> as the channel this player has open,
        /// with <c>chat.channel.active</c>: now, or on the next <see cref="Attach"/>
        /// when no session is attached. The server delivers <c>chat.typing</c> only
        /// to the users who have a channel open. It keeps the mark per socket, and
        /// on a session channel it refuses the mark from a socket the participation
        /// has not resumed on. A <see cref="SessionChatChannelFilter"/> built from
        /// the <see cref="HaivenP2PSession"/> holds the mark while the participation
        /// resumes and then restores whichever channel is open. One channel is
        /// open at a time; marking another replaces it.
        /// </summary>
        /// <exception cref="ArgumentException"><paramref name="channelId"/> is empty.</exception>
        public void SetActiveChannel(string channelId)
        {
            if (string.IsNullOrEmpty(channelId)) throw new ArgumentException("haiven: channelId is required", nameof(channelId));
            activeChannelId = channelId;
            activeChannelWritten = false;
            WriteActiveChannel();
        }

        /// <summary>
        /// Writes <paramref name="channelId"/> once on <paramref name="resumed"/>.
        /// Each filter restores the selected channel after a resume; only the
        /// first write on that socket is sent. The server forgot the mark with
        /// the previous socket. When chat is still attached there, the mark
        /// stays pending: writing it on the old socket would not restore
        /// typing, and leaving it marked written would make
        /// <see cref="Attach"/> on the resumed socket skip it.
        /// </summary>
        internal void RestoreActiveChannel(string channelId, HaivenSessionCore? resumed)
        {
            if (resumed != null && activeChannelId == channelId && activeChannelWritten
                && ReferenceEquals(activeChannelSession, resumed))
                return;
            if (resumed == null || !ReferenceEquals(session, resumed))
            {
                activeChannelId = channelId;
                activeChannelWritten = false;
                activeChannelSession = null;
                return;
            }
            SetActiveChannel(channelId);
        }

        /// <summary>
        /// Forgets the mark for <paramref name="channelId"/>, so a later
        /// <see cref="Attach"/> does not write it. It does nothing when another
        /// channel is open. The server drops a socket's mark when that socket closes.
        /// </summary>
        public void ClearActiveChannel(string channelId)
        {
            if (activeChannelId == channelId) activeChannelId = null;
        }

        /// <summary>
        /// Stops tracking a message that reached a final state. <see cref="OutgoingChatState.Held"/>
        /// is not final: a forgotten held message never learns its moderation decision.
        /// </summary>
        public void Forget(OutgoingChatMessage message) => outbox.Remove(message);

        public void Dispose() => Detach();

        /// <summary>
        /// Holds sends on <paramref name="channelId"/> while <paramref name="mayWrite"/>,
        /// or any other gate on that channel, returns false for the attached session: they stay
        /// <see cref="OutgoingChatState.Unconfirmed"/>, and <see cref="Attach"/> does
        /// not resend them. <see cref="Resend"/> writes them once the gate opens.
        /// </summary>
        internal void Gate(string channelId, Func<HaivenSessionCore, bool> mayWrite)
        {
            if (!gates.TryGetValue(channelId, out var onChannel)) gates[channelId] = onChannel = new List<Func<HaivenSessionCore, bool>>();
            onChannel.Add(mayWrite);
        }

        /// <summary>Removes <paramref name="mayWrite"/> from <paramref name="channelId"/>; the channel's other gates stay.</summary>
        internal void Ungate(string channelId, Func<HaivenSessionCore, bool> mayWrite)
        {
            if (gates.TryGetValue(channelId, out var onChannel) && onChannel.Remove(mayWrite) && onChannel.Count == 0) gates.Remove(channelId);
            RetryUnfilteredActiveChannel();
        }

        // The open channel may belong to a separate chat that was waiting for
        // the shared socket. Do not retry an ended session's filtered channels.
        // A mark written on an earlier socket does not cover this one. A refused
        // resume ends the participation without RestoreActiveChannel, so a direct
        // chat selected before the drop stays pending until this socket can write it.
        internal void RetryUnfilteredActiveChannel()
        {
            if (activeChannelId == null || gates.ContainsKey(activeChannelId)) return;
            var current = session is { State: not HaivenSessionState.Closed } ? session : null;
            if (activeChannelWritten && current != null && ReferenceEquals(activeChannelSession, current)) return;
            activeChannelWritten = false;
            activeChannelSession = null;
            WriteActiveChannel();
        }

        /// <summary>Writes the unconfirmed messages on <paramref name="channelId"/> now, when the session and the gate allow.</summary>
        internal void Resend(string channelId)
        {
            if (session == null || session.State == HaivenSessionState.Closed || Waits(channelId)) return;
            foreach (var message in outbox.Where(m => m.ChannelId == channelId && m.State == OutgoingChatState.Unconfirmed).ToList())
            {
                Write(message);
            }
        }

        private bool Waits(string channelId) =>
            session != null && gates.TryGetValue(channelId, out var onChannel) && onChannel.Any(mayWrite => !mayWrite(session));

        private void Write(OutgoingChatMessage message)
        {
            var frame = session!.Send(WsTypes.ChatSend, new ChatSendRequest
            {
                ChannelId = message.ChannelId,
                ParentMessageId = message.ParentMessageId,
                ClientMessageId = message.ClientMessageId,
                Content = message.Content,
            });
            byRequestId[frame.RequestId] = message;
            Change(message, OutgoingChatState.Sending);
        }

        private void WriteActiveChannel()
        {
            if (activeChannelId != null && session is { State: not HaivenSessionState.Closed } core)
            {
                // The selected channel may have no filter of its own. The mark is
                // socket-wide, so wait while any bound filter is holding this socket.
                if (gates.Values.Any(onChannel => onChannel.Any(mayWrite => !mayWrite(core)))) return;
                core.Send(WsTypes.ChatChannelActive, activeChannelId);
                activeChannelWritten = true;
                activeChannelSession = core;
            }
        }

        private void Detach()
        {
            if (session is null) return;
            session.ReplyReceived -= OnReply;
            session.EventReceived -= OnEvent;
            session.Closed -= OnClosed;
            session = null;
            byRequestId.Clear();
        }

        private void OnReply(ReceivedFrame received)
        {
            var frame = received.Frame;
            if (frame.RequestId is null || !byRequestId.TryGetValue(frame.RequestId, out var message)) return;
            byRequestId.Remove(frame.RequestId);
            if (frame.Success != true)
            {
                message.Error = frame.Error;
                Change(message, OutgoingChatState.Refused);
                return;
            }
            var submission = WsApi.DecodeChatSendReply(frame);
            message.MessageId = submission?.Message?.Id;
            message.ModerationState = submission?.ModerationState;
            Change(message, StateFor(submission?.ModerationState));
        }

        private void OnEvent(ReceivedFrame received)
        {
            var frame = received.Frame;
            switch (frame.Type)
            {
                case WsTypes.ChatMessage when WsApi.Decode<ChatMessage>(frame) is { } message:
                    MessageReceived?.Invoke(message);
                    break;
                case WsTypes.ChatMessageUpdated when WsApi.Decode<ChatMessage>(frame) is { } message:
                    MessageUpdated?.Invoke(message);
                    break;
                case WsTypes.ChatMessageDeleted when WsApi.Decode<ChatMessage>(frame) is { } message:
                    MessageDeleted?.Invoke(message);
                    break;
                case WsTypes.ChatTyping when WsApi.Decode<ChatTyping>(frame) is { } typing:
                    Typing?.Invoke(typing);
                    break;
                case WsTypes.ChatMessageModerated when WsApi.Decode<ChatMessageModerated>(frame) is { } moderated:
                    Moderated(moderated);
                    break;
            }
        }

        // A later moderation decision on a message this player sent, such as a
        // held message the moderation service allowed or blocked. The event goes
        // only to the author and carries the client message id the send used.
        private void Moderated(ChatMessageModerated moderated)
        {
            var message = Find(moderated.ClientMessageId, moderated.MessageId);
            // A refused send never became a message, so no decision applies to it.
            if (message is null || message.State == OutgoingChatState.Refused) return;
            message.MessageId ??= moderated.MessageId;
            message.ModerationState = moderated.ModerationState;
            Change(message, StateFor(moderated.ModerationState));
        }

        private OutgoingChatMessage? Find(string? clientMessageId, string? messageId)
        {
            if (!string.IsNullOrEmpty(clientMessageId)) return outbox.FirstOrDefault(m => m.ClientMessageId == clientMessageId);
            if (!string.IsNullOrEmpty(messageId)) return outbox.FirstOrDefault(m => m.MessageId == messageId);
            return null;
        }

        private void OnClosed(int code, string reason)
        {
            // Unanswered sends may or may not have landed; the next attach resends
            // them under the same client message id, which the server deduplicates.
            foreach (var message in byRequestId.Values.ToList()) Change(message, OutgoingChatState.Unconfirmed);
            byRequestId.Clear();
        }

        private void Change(OutgoingChatMessage message, OutgoingChatState state)
        {
            message.State = state;
            OutgoingChanged?.Invoke(message);
        }

        internal static OutgoingChatState StateFor(string? moderationState) => moderationState switch
        {
            "allowed" or "warned" => OutgoingChatState.Accepted,
            "hidden" or "blocked" => OutgoingChatState.Removed,
            // pending, review_pending, and any state minted after this build:
            // the message exists but is not known to be visible.
            _ => OutgoingChatState.Held,
        };
    }
}
