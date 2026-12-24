using System;
using Haiven.Sdk.Contracts.V0;

namespace Haiven.Sdk
{
    /// <summary>
    /// A session-scoped view of headless chat. It sends on the admission's
    /// moderated channel and drops events for every other channel before the
    /// game sees them. It marks that channel open with <c>chat.channel.active</c>,
    /// because the server delivers <c>chat.typing</c> only to the users who have
    /// the channel open.
    ///
    /// Built from a <see cref="HaivenP2PSession"/>, it also holds sends on the
    /// channel while the participation is not on the chat's socket. After a drop,
    /// the game service keeps the participation, and with it the channel membership, on
    /// the old connection until <c>session.resume</c> moves it. A send that reached
    /// the new socket first would be refused with <c>not_channel_member</c> for
    /// good, so it waits as <see cref="OutgoingChatState.Unconfirmed"/> and goes
    /// out on <see cref="HaivenP2PSession.Resumed"/>.
    /// </summary>
    public sealed class SessionChatChannelFilter : IDisposable
    {
        private readonly HaivenChat chat;
        private readonly HaivenP2PSession? p2p;
        private readonly Func<HaivenSessionCore, bool>? mayWrite;
        private HaivenSessionAdmission? boundRoom;
        private bool disposed;

        /// <summary>
        /// Filters <paramref name="chat"/> to the channel of the session
        /// <paramref name="session"/> is in and holds sends on it during a resume.
        /// When the participation resumes, it restores whichever channel the game
        /// has open, using the admission channel if none is open. Attach the same
        /// game sockets to both, as each one replaces the last.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// <paramref name="session"/> is not in a session: it is idle, or its create
        /// or join has not returned yet.
        /// </exception>
        /// <exception cref="ArgumentException">The admission has no chat channel id.</exception>
        /// <remarks>
        /// Attach <paramref name="chat"/> to the same <see cref="HaivenSessionCore"/>
        /// given to <see cref="HaivenP2PSession.Attach"/>, including after a reconnect.
        /// The server refuses session-channel requests from any other socket with
        /// <c>not_channel_member</c>.
        /// </remarks>
        public SessionChatChannelFilter(HaivenChat chat, HaivenP2PSession session)
            : this(chat, RoomOf(session).ChatChannelId, session)
        {
        }

        /// <summary>
        /// Filters <paramref name="chat"/> to <paramref name="channelId"/>, a member
        /// chat or a game-defined global chat of the session <paramref name="session"/>
        /// is in: the <c>ChatChannelId</c> of <see cref="HaivenP2PSession.DeclareChatAsync"/>,
        /// <see cref="HaivenP2PSession.DeclareGlobalChatAsync"/>,
        /// <see cref="HaivenP2PSession.ChatDeclared"/> or the roster's
        /// <c>MemberChats</c> or <c>GlobalChats</c>. A global chat's declaration
        /// event carries kind and the key. Sends wait during a resume as on the
        /// session's automatic chat. Building it marks this chat open once the
        /// participation is on the attached socket, so typing on another chat
        /// stops arriving until that chat is marked open again
        /// with <see cref="HaivenChat.SetActiveChannel"/>.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// <paramref name="session"/> is not in a session: it is idle, or its create
        /// or join has not returned yet.
        /// </exception>
        /// <exception cref="ArgumentException"><paramref name="channelId"/> is empty.</exception>
        public SessionChatChannelFilter(HaivenChat chat, HaivenP2PSession session, string channelId)
            : this(chat, MemberChatOf(session, channelId), session)
        {
        }

        // Holds sends on the channel while the participation is off the chat's
        // socket, and follows the session's resume and end.
        private Func<HaivenSessionCore, bool> Bind(HaivenChat chat, HaivenP2PSession session)
        {
            var room = session.Room;
            boundRoom = room;
            // Write on the socket the participation is bound to, or anywhere once
            // this session is over, when a send gets the server's final answer.
            // That socket may be re-authenticating after auth.expired: the core
            // queues the frame until auth.success, and the chat already holds
            // sends from a closed core.
            Func<HaivenSessionCore, bool> gate = core => session.Room != room
                || (session.State == HaivenP2PState.InSession && session.Channel?.Session == core);
            chat.Gate(ChannelId, gate);
            session.Resumed += OnResumed;
            session.Ended += OnEnded;
            return gate;
        }

        /// <summary>
        /// Filters <paramref name="chat"/> to the channel of a session admission.
        /// Sends do not wait for a resume; build the filter from the
        /// <see cref="HaivenP2PSession"/> for that.
        /// </summary>
        /// <exception cref="ArgumentException">The admission has no chat channel id.</exception>
        /// <remarks>
        /// Attach <paramref name="chat"/> to the same <see cref="HaivenSessionCore"/>
        /// given to <see cref="HaivenP2PSession.Attach"/>. The server refuses
        /// session-channel sends from any other socket with <c>not_channel_member</c>.
        /// </remarks>
        public SessionChatChannelFilter(HaivenChat chat, HaivenSessionAdmission admission)
            : this(chat, admission?.ChatChannelId ?? throw new ArgumentNullException(nameof(admission)))
        {
        }

        /// <summary>Filters <paramref name="chat"/> to <paramref name="channelId"/>.</summary>
        /// <exception cref="ArgumentException"><paramref name="channelId"/> is empty.</exception>
        /// <remarks>
        /// Attach <paramref name="chat"/> to the same <see cref="HaivenSessionCore"/>
        /// given to <see cref="HaivenP2PSession.Attach"/>. The server refuses
        /// session-channel sends from any other socket with <c>not_channel_member</c>.
        /// </remarks>
        public SessionChatChannelFilter(HaivenChat chat, string channelId)
            : this(chat, channelId, null)
        {
        }

        private SessionChatChannelFilter(HaivenChat chat, string channelId, HaivenP2PSession? session)
        {
            this.chat = chat ?? throw new ArgumentNullException(nameof(chat));
            if (string.IsNullOrEmpty(channelId))
                throw new ArgumentException("haiven: the session chatChannelId is required", nameof(channelId));
            ChannelId = channelId;
            chat.MessageReceived += OnMessageReceived;
            chat.MessageUpdated += OnMessageUpdated;
            chat.MessageDeleted += OnMessageDeleted;
            chat.Typing += OnTyping;
            p2p = session;
            if (session != null) mayWrite = Bind(chat, session);
            chat.SetActiveChannel(channelId);
        }

        /// <summary>The channel returned by the current session admission.</summary>
        public string ChannelId { get; }

        /// <summary>A new message on this session's channel.</summary>
        public event Action<ChatMessage>? MessageReceived;

        /// <summary>An edited message on this session's channel.</summary>
        public event Action<ChatMessage>? MessageUpdated;

        /// <summary>A deleted message on this session's channel.</summary>
        public event Action<ChatMessage>? MessageDeleted;

        /// <summary>A typing update on this session's channel.</summary>
        public event Action<ChatTyping>? Typing;

        /// <summary>Sends a message to this session's channel.</summary>
        public OutgoingChatMessage Send(string content, string? parentMessageId = null)
        {
            ThrowIfDisposed();
            return chat.Send(ChannelId, content, parentMessageId);
        }

        /// <summary>Sends typing state to this session's channel.</summary>
        public void SendTyping()
        {
            ThrowIfDisposed();
            chat.SendTyping(ChannelId);
        }

        /// <summary>
        /// Stops listening to the chat, and to the P2P session when it was built
        /// from one; its hold on held sends is released, and another filter's stays.
        /// It stops marking the channel open on later sessions. Sends throw after this.
        /// </summary>
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            chat.MessageReceived -= OnMessageReceived;
            chat.MessageUpdated -= OnMessageUpdated;
            chat.MessageDeleted -= OnMessageDeleted;
            chat.Typing -= OnTyping;
            chat.ClearActiveChannel(ChannelId);
            if (p2p == null || mayWrite == null) return;
            p2p.Resumed -= OnResumed;
            p2p.Ended -= OnEnded;
            chat.Ungate(ChannelId, mayWrite);
            // Nothing holds them now; they go out on this socket or the next attach.
            chat.Resend(ChannelId);
        }

        // Admitting sets Room before the session is entered, and entering raises
        // no event that would release a held send, so the filter waits for it.
        private static HaivenSessionAdmission RoomOf(HaivenP2PSession session)
        {
            if (session is null) throw new ArgumentNullException(nameof(session));
            if (session.State != HaivenP2PState.InSession && session.State != HaivenP2PState.Resuming)
                throw new InvalidOperationException("haiven: the P2P session is not in a session yet");
            return session.Room ?? throw new InvalidOperationException("haiven: the P2P session has no room yet");
        }

        private static string MemberChatOf(HaivenP2PSession session, string channelId)
        {
            RoomOf(session);
            if (string.IsNullOrEmpty(channelId))
                throw new ArgumentException("haiven: the member chat's chatChannelId is required", nameof(channelId));
            return channelId;
        }

        // The server forgot the mark with the old socket and refused it from the
        // new one until now, when the participation moved to it. The channel the
        // game has open is marked again, whichever it is, so a member chat keeps
        // the mark; with none open, the session's own chat is. Every filter on
        // this admission restores that same channel, and the chat writes it once
        // on the resumed socket. Chat still attached to the previous socket
        // leaves the mark pending for its attach. A filter left over from an
        // earlier session marks nothing. Each filter still retries its own held sends.
        private void OnResumed()
        {
            if (boundRoom != null && p2p!.Room == boundRoom)
            {
                var open = chat.ActiveChannelId ?? boundRoom.ChatChannelId;
                if (!string.IsNullOrEmpty(open)) chat.RestoreActiveChannel(open, p2p.Channel?.Session);
            }
            chat.Resend(ChannelId);
        }

        private void OnEnded(HaivenP2PEndReason reason, string? code)
        {
            chat.RetryUnfilteredActiveChannel();
            chat.Resend(ChannelId);
        }

        private void OnMessageReceived(ChatMessage message)
        {
            if (message.ChannelId == ChannelId) MessageReceived?.Invoke(message);
        }

        private void OnMessageUpdated(ChatMessage message)
        {
            if (message.ChannelId == ChannelId) MessageUpdated?.Invoke(message);
        }

        private void OnMessageDeleted(ChatMessage message)
        {
            if (message.ChannelId == ChannelId) MessageDeleted?.Invoke(message);
        }

        private void OnTyping(ChatTyping typing)
        {
            if (typing.ChannelId == ChannelId) Typing?.Invoke(typing);
        }

        private void ThrowIfDisposed()
        {
            if (disposed) throw new ObjectDisposedException(nameof(SessionChatChannelFilter));
        }
    }
}
