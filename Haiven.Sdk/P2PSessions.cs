#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Haiven.Sdk.Rest;

namespace Haiven.Sdk
{
    /// <summary>Who may find and join a session, as the game service names it.</summary>
    public enum HaivenSessionVisibility
    {
        /// <summary>Listed for every player the server lets in; always relay-only.</summary>
        Public,

        /// <summary>Listed for the host's friends only.</summary>
        Friends,

        /// <summary>Never listed; joined with the six-character code.</summary>
        Private,
    }

    /// <summary>What a create asks for. Only <see cref="MaxMembers"/> has no default.</summary>
    public sealed class HaivenSessionCreateOptions
    {
        public HaivenSessionCreateOptions(int maxMembers) => MaxMembers = maxMembers;

        public int MaxMembers { get; }

        public HaivenSessionVisibility Visibility { get; set; } = HaivenSessionVisibility.Public;

        /// <summary>Allowed only for friends and private sessions; the server decides the age group itself.</summary>
        public bool AllowMixedAges { get; set; }

        /// <summary>Forces relay-only even where the server would allow direct candidates.</summary>
        public bool RequireRelay { get; set; }

        /// <summary>Handed to every guest on join, at most 512 bytes.</summary>
        public string? JoinPayload { get; set; }

        /// <summary>Shown in the session list, such as a room name.</summary>
        public Dictionary<string, string>? Metadata { get; set; }
    }

    /// <summary>The caller's place in a session, from a create or a join.</summary>
    public sealed class HaivenSessionAdmission
    {
        internal HaivenSessionAdmission(
            string sessionId, string participationId, string hostUserId, string relayPolicy,
            string chatChannelId, string? joinCode, string? joinPayload, string resumeToken, string connectionId, bool hosting)
        {
            SessionId = sessionId;
            ParticipationId = participationId;
            HostUserId = hostUserId;
            RelayPolicy = relayPolicy;
            ChatChannelId = chatChannelId;
            JoinCode = joinCode;
            JoinPayload = joinPayload;
            ResumeToken = resumeToken;
            ConnectionId = connectionId;
            Hosting = hosting;
        }

        public string SessionId { get; }

        public string ParticipationId { get; }

        /// <summary>The host's user id. On the host it is read from the roster after the create, and empty if that read failed.</summary>
        public string HostUserId { get; internal set; }

        /// <summary><c>auto</c> or <c>relay-only</c>.</summary>
        public string RelayPolicy { get; }

        /// <summary>
        /// The session's default automatic global chat, which every member is in.
        /// Read additional game-defined global chats from <see cref="Roster.GlobalChats"/>.
        /// </summary>
        public string ChatChannelId { get; }

        /// <summary>The code a private or mixed-age session is joined with; null on a guest.</summary>
        public string? JoinCode { get; }

        public string? JoinPayload { get; }

        public bool Hosting { get; }

        /// <summary>The socket the participation is bound to; it moves with every resume.</summary>
        public string ConnectionId { get; internal set; }

        /// <summary>The proof for <c>session.resume</c>, kept in memory only (SDK-P2P-2) and never logged.</summary>
        internal string ResumeToken { get; }
    }

    /// <summary>
    /// The REST half of P2P sessions for one game, over the
    /// generated <see cref="RestApi"/>. The game is the one the environment id
    /// names. Every admission names the game socket it binds to, which must be
    /// opened with the game credential. A refusal surfaces as a
    /// <see cref="HaivenRestException"/>; branch on its <c>Code</c>. Without an
    /// environment id, each call fails with <see cref="InvalidOperationException"/>.
    /// </summary>
    public sealed class HaivenSessionsClient
    {
        private readonly RestApi api;

        /// <param name="transport">Sends the session requests.</param>
        /// <param name="environmentId">The environment id from Studio.</param>
        public HaivenSessionsClient(IRestApiTransport transport, string environmentId)
            : this(new RestApi(transport ?? throw new ArgumentNullException(nameof(transport)), null, environmentId))
        {
        }

        /// <param name="api">A client built with the environment id from Studio.</param>
        public HaivenSessionsClient(RestApi api)
        {
            this.api = api ?? throw new ArgumentNullException(nameof(api));
        }

        /// <summary>The sessions this player may join. The server filters by age group and never lists mixed-age sessions.</summary>
        public async Task<IReadOnlyList<ListedSession>> ListAsync(int limit = 50, CancellationToken cancellationToken = default)
        {
            var list = await api.GetGamesSessionsAsync(null, limit, cancellationToken).ConfigureAwait(false);
            return (IReadOnlyList<ListedSession>?)list?.Items ?? Array.Empty<ListedSession>();
        }

        /// <summary>Creates a session with the caller as host, bound to the socket <paramref name="connectionId"/>.</summary>
        public Task<HaivenSessionAdmission> CreateAsync(
            string connectionId, HaivenSessionCreateOptions options, CancellationToken cancellationToken = default) =>
            CreateAsync(connectionId, options, NewAdmissionId(), NewResumeToken(), cancellationToken);

        /// <summary>Joins a listed session, or a private or mixed-age one with its code.</summary>
        public Task<HaivenSessionAdmission> JoinAsync(
            string connectionId, string sessionId, string? joinCode = null, CancellationToken cancellationToken = default) =>
            JoinAsync(connectionId, sessionId, joinCode, NewAdmissionId(), NewResumeToken(), cancellationToken);

        // A repeated admissionId with the same body and resumeToken returns the
        // server's first answer (SDK-P2P-3), so the controller passes them in to
        // repeat an admission whose reply was lost.
        internal async Task<HaivenSessionAdmission> CreateAsync(
            string connectionId, HaivenSessionCreateOptions options, string admissionId, string resumeToken,
            CancellationToken cancellationToken)
        {
            if (options is null) throw new ArgumentNullException(nameof(options));
            var created = await api.PostGamesSessionsAsync(new CreateRequest
            {
                ConnectionId = connectionId,
                AdmissionId = admissionId,
                ResumeToken = resumeToken,
                Visibility = Wire(options.Visibility),
                MaxMembers = options.MaxMembers,
                AllowMixedAges = options.AllowMixedAges && options.Visibility != HaivenSessionVisibility.Public,
                RequireRelay = options.RequireRelay ? true : (bool?)null,
                JoinPayload = options.JoinPayload,
                Metadata = options.Metadata,
            }, cancellationToken).ConfigureAwait(false) ?? throw Empty();
            return new HaivenSessionAdmission(
                created.SessionId ?? "", created.ParticipationId ?? "", "", created.RelayPolicy ?? "",
                created.ChatChannelId ?? "", created.JoinCode, options.JoinPayload, resumeToken, connectionId, hosting: true);
        }

        internal async Task<HaivenSessionAdmission> JoinAsync(
            string connectionId, string sessionId, string? joinCode, string admissionId, string resumeToken,
            CancellationToken cancellationToken)
        {
            var joined = await api.PostGamesSessionsSessionIdMembersAsync(sessionId, new JoinRequest
            {
                ConnectionId = connectionId,
                AdmissionId = admissionId,
                ResumeToken = resumeToken,
                JoinCode = string.IsNullOrEmpty(joinCode) ? null : joinCode,
            }, cancellationToken).ConfigureAwait(false) ?? throw Empty();
            return new HaivenSessionAdmission(
                joined.SessionId ?? sessionId, joined.ParticipationId ?? "", joined.HostUserId ?? "", joined.RelayPolicy ?? "",
                joined.ChatChannelId ?? "", null, joined.JoinPayload, resumeToken, connectionId, hosting: false);
        }

        /// <summary>
        /// The session as a member sees it, with its members.
        /// <see cref="Roster.ChatChannelId"/> is the default automatic global chat.
        /// Additional game-defined global chats are in <see cref="Roster.GlobalChats"/>.
        /// </summary>
        public async Task<Roster> RosterAsync(string sessionId, CancellationToken cancellationToken = default) =>
            await api.GetGamesSessionsSessionIdAsync(sessionId, cancellationToken).ConfigureAwait(false)
                ?? throw Empty();

        /// <summary>
        /// Declares a member chat in the session: a chat only the listed players
        /// read, beside the session's global chats. List 2 to 16 current, signed-in
        /// members, each once, with this player among them; the list is fixed.
        /// Every listed member's game socket receives <c>session.chat.declared</c>.
        /// A listed player who is not a current member, or is signed out, is
        /// refused with <c>resource_not_found</c>, the same answer for both.
        /// </summary>
        /// <returns>The new chat's channel id and its members in user id order.</returns>
        public async Task<DeclareChatResponse> DeclareChatAsync(
            string sessionId, IEnumerable<string> memberUserIds, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(sessionId)) throw new ArgumentException("haiven: sessionId is required", nameof(sessionId));
            if (memberUserIds is null) throw new ArgumentNullException(nameof(memberUserIds));
            return await api.PostGamesSessionsSessionIdChatsAsync(sessionId, new DeclareChatRequest
            {
                MemberUserIds = memberUserIds.ToList(),
            }, cancellationToken).ConfigureAwait(false) ?? throw Empty();
        }

        /// <summary>
        /// Defines a global chat named <paramref name="key"/>. Only the host may
        /// define one; anyone else is refused with <c>forbidden</c>. The key is
        /// 1 to 32 characters, starting with a letter or digit, then letters,
        /// digits, "_" or "-". The same key twice is <c>resource_already_exists</c>.
        /// Every current participant is in it, and so is anyone who joins later.
        /// A rejoin restores it. This is in addition to the default automatic global chat,
        /// <see cref="HaivenSessionAdmission.ChatChannelId"/>.
        /// </summary>
        /// <remarks>
        /// The 201 body carries <c>kind</c> <c>global</c> and the key. Each current
        /// member receives <c>session.chat.declared</c>, which carries kind and
        /// key. Match <c>chatChannelId</c> on the next
        /// <see cref="Roster.GlobalChats"/>.
        /// </remarks>
        /// <returns>The new chat, its key, and every current participant.</returns>
        public async Task<DeclareChatResponse> DeclareGlobalChatAsync(
            string sessionId, string key, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(sessionId)) throw new ArgumentException("haiven: sessionId is required", nameof(sessionId));
            if (string.IsNullOrEmpty(key)) throw new ArgumentException("haiven: key is required", nameof(key));
            return await api.PostGamesSessionsSessionIdChatsAsync(sessionId, new DeclareChatRequest
            {
                Kind = "global",
                Key = key,
            }, cancellationToken).ConfigureAwait(false) ?? throw Empty();
        }

        /// <summary>Leaves the session; the host leaving closes it for everyone.</summary>
        public Task LeaveAsync(string sessionId, CancellationToken cancellationToken = default) =>
            api.DeleteGamesSessionsSessionIdMembersMeAsync(sessionId, cancellationToken);

        internal static string Wire(HaivenSessionVisibility visibility) => visibility switch
        {
            HaivenSessionVisibility.Public => "public",
            HaivenSessionVisibility.Friends => "friends",
            _ => "private",
        };

        internal static string NewAdmissionId() => Guid.NewGuid().ToString("D");

        // 32 bytes from the platform CSPRNG, unpadded base64url.
        internal static string NewResumeToken()
        {
            var bytes = new byte[32];
            using (var random = RandomNumberGenerator.Create()) random.GetBytes(bytes);
            return Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        }

        private static InvalidOperationException Empty() => new InvalidOperationException("haiven: the session response is empty");
    }

    /// <summary>
    /// The peer connections a game's networking layer holds, as the controller
    /// needs to see them. The game's transport adapter implements it.
    /// </summary>
    public interface IHaivenPeerRoster
    {
        /// <summary>The user ids of the peers connected now.</summary>
        IEnumerable<string> ConnectedUsers();

        /// <summary>Closes the connection to one peer. False when there was none.</summary>
        bool DropUser(string userId);
    }

    /// <summary>What the controller is doing.</summary>
    public enum HaivenP2PState
    {
        /// <summary>Not in a session.</summary>
        Idle,

        /// <summary>A create or join is running.</summary>
        Admitting,

        InSession,

        /// <summary>The game socket dropped; the participation resumes on the next one within 30 seconds.</summary>
        Resuming,
    }

    /// <summary>Why the controller left a session.</summary>
    public enum HaivenP2PEndReason
    {
        /// <summary>The game called <see cref="HaivenP2PSession.LeaveAsync"/>.</summary>
        Left,

        /// <summary><c>session.closed</c>, or a roster read found the session gone.</summary>
        Closed,

        /// <summary><c>session.member.left</c> named this participation.</summary>
        Removed,

        /// <summary>The server refused <c>session.resume</c>.</summary>
        ResumeRefused,

        /// <summary>No socket came back within the resume window.</summary>
        ResumeWindowElapsed,

        /// <summary>
        /// The credential no longer authenticates: the game socket closed with
        /// <c>1008 credential_revoked</c> or <c>1008 unauthorized</c>, or a REST call
        /// answered <c>401</c> (SDK-P2P-6). The game signs the player in again.
        /// </summary>
        SignedOut,

        /// <summary>
        /// The server refused the game socket with another <c>1008</c>, such as
        /// <c>parental_consent_denied</c>. A new socket with the same credential is refused too.
        /// </summary>
        SocketRefused,
    }

    /// <summary>
    /// The P2P controller of the SDK client specification: one participation
    /// in one session, its signaling, its ICE servers, its resume and its
    /// roster, over the game socket and the sessions REST routes.
    ///
    /// It holds no engine or networking-stack type. The game drives it from
    /// one thread: it calls <see cref="Tick"/> every frame, gives it each new
    /// game socket with <see cref="Attach"/>, hands <see cref="Signaling"/> and
    /// <see cref="IceOptions"/> to its transport adapter, reports the open data
    /// channel with <see cref="ReportPeerConnected"/>, and sets
    /// <see cref="Peers"/> so the host can drop peers the server removed.
    /// Every event is raised on that thread.
    /// </summary>
    public sealed class HaivenP2PSession : IDisposable
    {
        /// <summary>How long the server holds a dropped participation.</summary>
        public const double ResumeWindowSeconds = 30;

        /// <summary>How often the host reads the roster.</summary>
        public const double RosterIntervalSeconds = 30;

        /// <summary>How long to wait before fetching ICE servers again after a failed fetch (SDK-P2P-14).</summary>
        public const double IceRetrySeconds = 30;

        /// <summary>
        /// The default <see cref="AuthenticationTimeout"/>: how long a create or join
        /// waits for the attached socket to authenticate, the same as the resume window.
        /// </summary>
        public const double AuthenticationTimeoutSeconds = ResumeWindowSeconds;

        private static readonly TimeSpan RequestTimeout = TimeSpan.FromSeconds(10);

        private readonly HaivenSessionsClient sessions;
        private readonly Func<double> clock;
        private HaivenSessionChannel? channel;
        private HaivenSessionAdmission? room;
        // session.chat.declared events that arrived while this player was still
        // entering, raised from the first Tick after it has entered.
        private readonly List<Contracts.V0.SessionChatDeclared> heldDeclared = new List<Contracts.V0.SessionChatDeclared>();
        private double? lostAt;
        private double nextRoster;
        private double? refreshIceAt;
        private bool resumeInFlight;
        private bool rosterRunning;
        private bool iceRunning;
        private bool disposed;
        private bool entering;
        private Admission? unanswered;

        // Set while a create or join waits for the attached socket to authenticate.
        // When the game attaches a replacement for a socket that had already closed
        // or been refused, from its Closed handler say, the refusal that close owed
        // the waiting call is kept here, so the call ends with it (SDK-P2P-1).
        private volatile bool awaitingAuthentication;
        private InvalidOperationException? refusedDuringWait;

        /// <param name="sessions">The sessions REST client for this game.</param>
        /// <param name="clock">Seconds from any fixed point; a monotonic clock when null.</param>
        public HaivenP2PSession(HaivenSessionsClient sessions, Func<double>? clock = null)
        {
            this.sessions = sessions ?? throw new ArgumentNullException(nameof(sessions));
            this.clock = clock ?? HaivenSessionSignaling.MonotonicSeconds();
        }

        public HaivenP2PState State { get; private set; } = HaivenP2PState.Idle;

        /// <summary>
        /// How long <see cref="CreateAsync"/> and <see cref="JoinAsync"/> wait for an
        /// attached socket that is still authenticating, in real time. 30 seconds by default.
        /// <see cref="Timeout.InfiniteTimeSpan"/> waits with no deadline, until the socket
        /// authenticates, fails or closes, or the call is cancelled.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">The value is negative, other than
        /// <see cref="Timeout.InfiniteTimeSpan"/>, or longer than <see cref="int.MaxValue"/> milliseconds.</exception>
        public TimeSpan AuthenticationTimeout
        {
            get => authenticationTimeout;
            set
            {
                if (value != Timeout.InfiniteTimeSpan && (value < TimeSpan.Zero || value.TotalMilliseconds > int.MaxValue))
                    throw new ArgumentOutOfRangeException(nameof(value), value,
                        "haiven: AuthenticationTimeout is zero or more, at most int.MaxValue milliseconds, or Timeout.InfiniteTimeSpan.");
                authenticationTimeout = value;
            }
        }

        private TimeSpan authenticationTimeout = TimeSpan.FromSeconds(AuthenticationTimeoutSeconds);

        /// <summary>The session joined or hosted; null when idle.</summary>
        public HaivenSessionAdmission? Room => room;

        /// <summary>The current game socket channel; null before the first <see cref="Attach"/>.</summary>
        public HaivenSessionChannel? Channel => channel;

        /// <summary>The signaling for the transport adapter while in a session.</summary>
        public HaivenSessionSignaling? Signaling { get; private set; }

        /// <summary>ICE servers and policy for new peer connections while in a session.</summary>
        public PeerConnectionOptions? IceOptions { get; private set; }

        /// <summary>The game's peer connections; the host drops through it.</summary>
        public IHaivenPeerRoster? Peers { get; set; }

        /// <summary>New ICE servers for the next peer connection; open connections keep theirs (SDK-P2P-12).</summary>
        public event Action<PeerConnectionOptions>? IceOptionsChanged;

        /// <summary>A member joined: their user id.</summary>
        public event Action<string>? MemberJoined;

        /// <summary>
        /// A member is gone: their user id and the server's reason, or
        /// <c>not_on_roster</c> when the host's roster read found them missing.
        /// On the host their connection is already dropped through <see cref="Peers"/>.
        /// </summary>
        public event Action<string, string>? MemberLeft;

        /// <summary>
        /// A member of this session declared a chat this player is in, with
        /// <see cref="DeclareChatAsync"/>, <see cref="DeclareGlobalChatAsync"/>,
        /// or from another client. The event carries kind and the members, and
        /// key when the chat is global. Match <c>ChatChannelId</c> on the next
        /// <see cref="Roster.GlobalChats"/>. A declaration that arrives while this
        /// player is still entering the session is raised from the first
        /// <see cref="Tick"/> after it has entered, so a handler can always build a
        /// <see cref="SessionChatChannelFilter"/> for its <c>ChatChannelId</c> to
        /// read and send on it. <see cref="HaivenSessionsClient.RosterAsync"/> lists
        /// the global chats and the member chats this player is still in, after a
        /// resume for example.
        /// </summary>
        public event Action<Contracts.V0.SessionChatDeclared>? ChatDeclared;

        /// <summary>The game socket dropped while in a session; the controller resumes on the next one.</summary>
        public event Action? ConnectionLost;

        /// <summary>The participation moved to the new socket.</summary>
        public event Action? Resumed;

        /// <summary>The session ended for this player: why, and the server's code or reason when it gave one.</summary>
        public event Action<HaivenP2PEndReason, string?>? Ended;

        /// <summary>A background request failed and will be tried again: what failed.</summary>
        public event Action<string, Exception>? Diagnostic;

        /// <summary>
        /// Uses a game socket, the first one or the one that replaced a dropped
        /// socket, before or after it has authenticated. In a session, the
        /// participation resumes on it once it has authenticated.
        /// <see cref="CreateAsync"/> and <see cref="JoinAsync"/> wait, up to
        /// <see cref="AuthenticationTimeout"/>, for the attached socket to authenticate
        /// (<see cref="HaivenSessionCore.Authenticated"/>).
        /// <paramref name="connectionId"/> is optional: the controller reads
        /// <see cref="HaivenSessionCore.ConnectionId"/>.
        /// </summary>
        public void Attach(HaivenSessionCore session, string? connectionId = null)
        {
            if (session is null) throw new ArgumentNullException(nameof(session));
            ThrowIfDisposed();
            var previous = channel;
            channel = new HaivenSessionChannel(session, connectionId);
            channel.Event += OnEvent;
            channel.Lost += OnLost;
            if (previous != null)
            {
                // Composed before the dispose below, from what the old socket's close or refusal said.
                if (awaitingAuthentication && previous.Ended)
                    Interlocked.CompareExchange(ref refusedDuringWait, SocketNotReady(previous), null);
                previous.Event -= OnEvent;
                previous.Lost -= OnLost;
                previous.Dispose();
                if (room != null) Lose(previous.CloseKind, previous.CloseReason);
            }
        }

        /// <summary>
        /// Creates a session and hosts it. When the reply is lost, calling it
        /// again with the same options repeats that admission: the original
        /// body and proof, including after the game socket is replaced.
        /// The controller then resumes that participation
        /// on the new socket before it fetches ICE servers.
        /// On an attached socket that is still authenticating, it first waits for
        /// <see cref="HaivenSessionCore.Authenticated"/>, up to
        /// <see cref="AuthenticationTimeout"/> or until <paramref name="cancellationToken"/>
        /// is cancelled, sending nothing until then. With no socket attached it throws at once.
        /// </summary>
        public async Task<HaivenSessionAdmission> CreateAsync(HaivenSessionCreateOptions options, CancellationToken cancellationToken = default)
        {
            if (options is null) throw new ArgumentNullException(nameof(options));
            // Taken before any wait for the socket: the game may change or reuse the
            // options object it passed while this call waits, and neither the request
            // nor the replay key may follow it.
            var requested = Snapshot(options);
            var connectionId = await BeginAdmissionAsync(cancellationToken);
            try
            {
                var attempt = Repeat("create", connectionId, CreateKey(requested), requested, null, null);
                var admission = await Admit(attempt, () =>
                    sessions.CreateAsync(attempt.ConnectionId, attempt.Options!, attempt.AdmissionId, attempt.ResumeToken, cancellationToken));
                try
                {
                    var roster = await sessions.RosterAsync(admission.SessionId, cancellationToken);
                    admission.HostUserId = roster.HostUserId ?? "";
                }
                catch (Exception error) when (!(error is OperationCanceledException))
                {
                    Diagnostic?.Invoke("roster", error);
                }
                await EnterAsync(admission);
                return admission;
            }
            catch
            {
                if (State == HaivenP2PState.Admitting) State = HaivenP2PState.Idle;
                if (room == null) heldDeclared.Clear();
                throw;
            }
        }

        /// <summary>
        /// Joins a listed session, or a private or mixed-age one with its code.
        /// When the reply is lost, calling it again with the same arguments
        /// repeats that admission, including after the game socket is replaced.
        /// The controller then resumes that participation
        /// on the new socket before it fetches ICE servers.
        /// It waits for an attached socket to authenticate as <see cref="CreateAsync"/> does.
        /// </summary>
        public async Task<HaivenSessionAdmission> JoinAsync(string sessionId, string? joinCode = null, CancellationToken cancellationToken = default)
        {
            var connectionId = await BeginAdmissionAsync(cancellationToken);
            try
            {
                var attempt = Repeat("join", connectionId, sessionId + "\n" + joinCode, null, sessionId, joinCode);
                var admission = await Admit(attempt, () =>
                    sessions.JoinAsync(attempt.ConnectionId, attempt.SessionId!, attempt.JoinCode, attempt.AdmissionId, attempt.ResumeToken, cancellationToken));
                await EnterAsync(admission);
                return admission;
            }
            catch
            {
                if (State == HaivenP2PState.Admitting) State = HaivenP2PState.Idle;
                if (room == null) heldDeclared.Clear();
                throw;
            }
        }

        /// <summary>
        /// Declares a member chat in the current session for
        /// <paramref name="memberUserIds"/>, this player among them; see
        /// <see cref="HaivenSessionsClient.DeclareChatAsync"/> for the rules.
        /// </summary>
        /// <exception cref="InvalidOperationException">This player is not in a session.</exception>
        public Task<DeclareChatResponse> DeclareChatAsync(IEnumerable<string> memberUserIds, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            var current = room ?? throw new InvalidOperationException("haiven: the P2P session is not in a session");
            return sessions.DeclareChatAsync(current.SessionId, memberUserIds, cancellationToken);
        }

        /// <summary>
        /// Defines a global chat named <paramref name="key"/> in the current
        /// session. Only the host may; see
        /// <see cref="HaivenSessionsClient.DeclareGlobalChatAsync"/> for the rules.
        /// This is in addition to the default automatic global chat on
        /// <see cref="HaivenSessionAdmission.ChatChannelId"/>.
        /// </summary>
        /// <exception cref="InvalidOperationException">This player is not in a session.</exception>
        public Task<DeclareChatResponse> DeclareGlobalChatAsync(string key, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            var current = room ?? throw new InvalidOperationException("haiven: the P2P session is not in a session");
            return sessions.DeclareGlobalChatAsync(current.SessionId, key, cancellationToken);
        }

        /// <summary>Leaves the session. The host leaving closes it for everyone.</summary>
        public async Task LeaveAsync()
        {
            var left = room;
            if (left == null) return;
            End(HaivenP2PEndReason.Left, null);
            try
            {
                await sessions.LeaveAsync(left.SessionId);
            }
            catch (HaivenRestException error) when (error.Code == "session_not_found")
            {
                // Already over on the server: the host closed it, or it timed out.
            }
        }

        /// <summary>
        /// Host side: the data channels to <paramref name="userId"/> are open.
        /// A guest the host never reports loses its place after 60 seconds.
        /// </summary>
        public void ReportPeerConnected(string userId)
        {
            if (room == null || !room.Hosting || channel == null) return;
            channel.Send(WsTypes.SessionPeerConnected, new Contracts.V0.SessionPeerConnected
            {
                SessionId = room.SessionId,
                UserId = userId,
            });
        }

        /// <summary>Runs queued socket events, the resume, the ICE refresh and the host's roster check. Call it every frame.</summary>
        public void Tick()
        {
            if (disposed) return;
            // Held declarations go before newer frames, so they keep their order.
            if (room != null && heldDeclared.Count > 0 && State != HaivenP2PState.Admitting) RaiseHeldChatDeclared();
            channel?.Pump();
            if (room == null) return;
            var now = clock();
            if (State == HaivenP2PState.Resuming)
            {
                KeepResuming(now);
                return;
            }
            // While admitting, the room is known before its ICE servers are,
            // and the roster schedule starts only once the session is entered.
            if (State != HaivenP2PState.InSession) return;
            if (refreshIceAt != null && now >= refreshIceAt) _ = RefreshIceAsync();
            if (room.Hosting && now >= nextRoster) _ = CheckRosterAsync();
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            Signaling?.Stop();
            if (channel != null)
            {
                channel.Event -= OnEvent;
                channel.Lost -= OnLost;
                channel.Dispose();
            }
        }

        /// <summary>Connected peers the roster no longer lists.</summary>
        public static IReadOnlyList<string> NotOnRoster(IEnumerable<string> connected, IEnumerable<string> roster)
        {
            var members = new HashSet<string>(roster);
            return connected.Where(user => !members.Contains(user)).ToList();
        }

        /// <summary>Reads a <c>p2p.ice.servers</c> reply into connection settings and when to fetch them again.</summary>
        public static PeerConnectionOptions ReadIceServers(Contracts.V0.P2pIceServersReply reply, out DateTimeOffset? refreshAt)
        {
            if (reply is null) throw new ArgumentNullException(nameof(reply));
            var servers = new List<PeerIceServer>();
            foreach (var server in reply.IceServers ?? Array.Empty<Contracts.V0.P2pIceServersReplyIceServersItem>())
            {
                if (server?.Urls == null || server.Urls.Length == 0) continue;
                servers.Add(new PeerIceServer(server.Urls, server.Username, server.Credential));
            }
            // A date-time, or null when the reply lists STUN servers only.
            // RefreshAfter stays the Preview 1 object accessor; this is the decoded string.
            var text = reply.RefreshAfterString;
            refreshAt = text != null
                && DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var at)
                    ? at
                    : (DateTimeOffset?)null;
            var policy = reply.RelayPolicy == "relay-only" ? PeerIcePolicy.Relay : PeerIcePolicy.All;
            return new PeerConnectionOptions(servers, policy);
        }

        // The checks that refuse at once run before the controller is marked
        // admitting, so a refused call never resets another call's state.
        private Task<string> BeginAdmissionAsync(CancellationToken cancellationToken)
        {
            ThrowIfDisposed();
            if (State != HaivenP2PState.Idle) throw new InvalidOperationException("haiven: already in a session");
            // A session that ended while its create or join was still entering
            // leaves the controller idle before that call returns. The call
            // still owns the controller until it fails.
            if (entering) throw new InvalidOperationException("haiven: an earlier create or join is still entering");
            cancellationToken.ThrowIfCancellationRequested();
            var current = channel;
            var ready = current == null ? null : OpenConnectionId(current);
            if (ready != null)
            {
                State = HaivenP2PState.Admitting;
                return Task.FromResult(ready);
            }
            // SDK-P2P-1: admission binds the participation to this socket, so no
            // request goes out until the socket has authenticated. A socket that
            // never will is refused now; one still authenticating is awaited.
            if (current == null) throw SocketNotReady(null);
            if (!MayStillAuthenticate(current))
            {
                // auth.success may have landed on the socket thread since the first read.
                var landed = OpenConnectionId(current) ?? throw SocketNotReady(current);
                State = HaivenP2PState.Admitting;
                return Task.FromResult(landed);
            }
            State = HaivenP2PState.Admitting;
            return AwaitAuthenticationAsync(cancellationToken);
        }

        // The id of an open channel, else null. The id is read once, before
        // IsOpen: a close or dispose on the socket thread between two reads could
        // otherwise pair "open" with a cleared id and send admission without one.
        private static string? OpenConnectionId(HaivenSessionChannel current)
        {
            var id = current.ConnectionId;
            return id != null && current.IsOpen ? id : null;
        }

        private static bool MayStillAuthenticate(HaivenSessionChannel current) =>
            !current.IsClosed && current.AuthenticationFailure == null
            && current.Session.State != HaivenSessionState.Authenticated;

        // Waits on whichever socket is attached: one attached during the wait
        // replaces the one before it.
        private async Task<string> AwaitAuthenticationAsync(CancellationToken cancellationToken)
        {
            var deadline = System.Diagnostics.Stopwatch.StartNew();
            Volatile.Write(ref refusedDuringWait, null);
            awaitingAuthentication = true;
            try
            {
                while (true)
                {
                    ThrowIfDisposed();
                    // The socket this call waited on closed or was refused before a
                    // replacement was attached: that ends the call, with no request.
                    if (Volatile.Read(ref refusedDuringWait) is { } refused) throw refused;
                    var current = channel!;
                    var changed = current.Changed;
                    var ready = OpenConnectionId(current);
                    if (ready != null) return ready;
                    if (!MayStillAuthenticate(current))
                    {
                        // A socket attached since the read above replaces this one: wait on it instead.
                        if (!ReferenceEquals(current, channel)) continue;
                        // As in BeginAdmissionAsync: auth.success may have landed since the first read.
                        return OpenConnectionId(current) ?? throw SocketNotReady(current);
                    }
                    // Infinity is decided from the setting, never from remaining, which
                    // is itself -1 ms when the wake lands exactly 1 ms past the deadline.
                    var infinite = authenticationTimeout == Timeout.InfiniteTimeSpan;
                    var remaining = infinite ? Timeout.InfiniteTimeSpan : authenticationTimeout - deadline.Elapsed;
                    if (!infinite && remaining <= TimeSpan.Zero) throw SocketNotReady(current, timedOut: true);
                    using (var stop = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
                    {
                        await Task.WhenAny(changed, Task.Delay(remaining, stop.Token));
                        stop.Cancel();
                    }
                    cancellationToken.ThrowIfCancellationRequested();
                }
            }
            catch
            {
                if (State == HaivenP2PState.Admitting) State = HaivenP2PState.Idle;
                if (room == null) heldDeclared.Clear();
                throw;
            }
            finally
            {
                awaitingAuthentication = false;
                Volatile.Write(ref refusedDuringWait, null);
            }
        }

        // Why admission cannot start on the current socket, and what the game
        // does first. The text keeps the original first clause so a search for
        // the old message still finds it.
        private InvalidOperationException SocketNotReady(HaivenSessionChannel? target, bool timedOut = false)
        {
            const string NotAuthenticated = "haiven: the game socket has not authenticated. ";
            const string Then = " Then call CreateAsync or JoinAsync.";
            const string Reconnect = "connect a new socket, Attach its HaivenSessionCore, call session.Opened() and wait for session.Authenticated.";
            var seconds = AuthenticationTimeout.TotalSeconds.ToString("0.###", CultureInfo.InvariantCulture);
            if (target == null)
                return new InvalidOperationException(NotAuthenticated
                    + "No game socket is attached: call Attach(session) with the HaivenSessionCore of the game socket, "
                    + "call session.Opened() once the socket connects, and wait for session.Authenticated." + Then);
            if (target.IsClosed)
            {
                // A handshake the server refuses ends in a 1008 close, not auth.failure
                // (SDK-SESSION-5), and a new socket with the same credential is refused again.
                // A 1008 unauthorized after authentication keeps the credential (SDK-CREDENTIAL-3).
                if ((target.CloseKind ?? target.Session.CloseKind) is { } kind && !HaivenSessionClose.MayReconnect(kind))
                {
                    // A channel attached after the close, or one the game replaced from its
                    // Closed handler before the channel heard the close, reads the session's.
                    var reason = target.CloseReason ?? target.Session.CloseReason ?? kind.ToString();
                    // SDK-CREDENTIAL-2 and -3: the advice follows the action the close
                    // asked of the credential, which depends on the state it closed in.
                    if (HaivenSessionClose.RequiresSignIn(kind) && target.Session.CloseCredentialAction == HaivenCredentialAction.Clear)
                        return new InvalidOperationException(NotAuthenticated
                            + "The attached game socket is closed: the server refused its credential (" + reason + "). "
                            + "Discard the credential, sign the player in again, then " + Reconnect + Then);
                    if (HaivenSessionClose.RequiresSignIn(kind))
                        return new InvalidOperationException(NotAuthenticated
                            + "The attached game socket is closed: the server closed it (" + reason + ") after it had authenticated. "
                            + "Keep the credential: " + Reconnect + Then);
                    return new InvalidOperationException(NotAuthenticated
                        + "The attached game socket is closed: the server refused it (" + reason + "). "
                        + "A new socket with the same credential is refused the same way: see session.CloseGuidance for what the player must do first.");
                }
                return new InvalidOperationException(NotAuthenticated + "The attached game socket is closed: " + Reconnect + Then);
            }
            if (target.AuthenticationFailure != null)
                return new InvalidOperationException(NotAuthenticated
                    + "The server refused its re-authentication (" + target.AuthenticationFailure + "): "
                    + "sign the player in again if session.CredentialActionRequired asks, then " + Reconnect + Then);
            if (target.Session.State == HaivenSessionState.Authenticated)
                return new InvalidOperationException(NotAuthenticated
                    + "Its auth.success carried no connectionId, which P2P sessions need; check the API base URL "
                    + "points at a Haiven game service with P2P sessions.");
            if (target.Session.State == HaivenSessionState.Expired)
                return new InvalidOperationException(NotAuthenticated
                    + (timedOut ? "It did not finish re-authenticating within " + seconds + " seconds" : "Its credential lapsed and it is re-authenticating")
                    + ": wait for session.Authenticated. If session.AuthenticationFailed fired instead, " + Reconnect + Then);
            if (timedOut)
                return new InvalidOperationException(NotAuthenticated
                    + "It did not authenticate within " + seconds + " seconds: call session.Opened() once the socket connects, "
                    + "open it with the game credential, and wait for session.Authenticated." + Then);
            return new InvalidOperationException(NotAuthenticated
                + "It is still authenticating: call session.Opened() once the socket connects, "
                + "and wait for session.Authenticated." + Then);
        }

        // The admission the server may have taken without its reply arriving.
        // The key is the operation and the body, not the socket that is open
        // now. The server replays that original body before it checks
        // the old socket: a replacement connection must not mint a new
        // admission id. A different body is a new admission. The server
        // answers a different body under the same admission id with 409.
        private Admission Repeat(
            string kind, string connectionId, string arguments,
            HaivenSessionCreateOptions? options, string? sessionId, string? joinCode)
        {
            var key = kind + "\n" + arguments;
            if (unanswered != null && unanswered.Key == key) return unanswered;
            return new Admission(key, connectionId, HaivenSessionsClient.NewAdmissionId(), HaivenSessionsClient.NewResumeToken())
            {
                // CreateAsync passes its own snapshot, taken before the call could wait.
                Options = options,
                SessionId = sessionId,
                JoinCode = joinCode,
            };
        }

        private async Task<HaivenSessionAdmission> Admit(Admission attempt, Func<Task<HaivenSessionAdmission>> send)
        {
            try
            {
                // Leave the proof in place until EnterAsync has the participation
                // on the socket that is open now. A lost resume must retry this
                // same body.
                return await send();
            }
            catch (HaivenRestException)
            {
                // The server answered, so a new call is a new admission.
                unanswered = null;
                throw;
            }
            catch
            {
                // No answer: the server may have admitted us.
                unanswered = attempt;
                throw;
            }
        }

        private static string CreateKey(HaivenSessionCreateOptions options)
        {
            var metadata = options.Metadata == null
                ? ""
                : string.Join("\n", options.Metadata.OrderBy(pair => pair.Key, StringComparer.Ordinal).Select(pair => pair.Key + "=" + pair.Value));
            return string.Join("\n", HaivenSessionsClient.Wire(options.Visibility), options.MaxMembers, options.AllowMixedAges,
                options.RequireRelay, options.JoinPayload, metadata);
        }

        // The request that was actually sent. A later call can mutate the
        // options object the game still holds; the replay must not follow it.
        private static HaivenSessionCreateOptions Snapshot(HaivenSessionCreateOptions options) =>
            new HaivenSessionCreateOptions(options.MaxMembers)
            {
                Visibility = options.Visibility,
                AllowMixedAges = options.AllowMixedAges,
                RequireRelay = options.RequireRelay,
                JoinPayload = options.JoinPayload,
                Metadata = options.Metadata == null ? null : new Dictionary<string, string>(options.Metadata),
            };

        private sealed class Admission
        {
            public Admission(string key, string connectionId, string admissionId, string resumeToken)
            {
                Key = key;
                ConnectionId = connectionId;
                AdmissionId = admissionId;
                ResumeToken = resumeToken;
            }

            public string Key { get; }

            /// <summary>The socket named in the original body. A retry sends this, not the socket open now.</summary>
            public string ConnectionId { get; }

            public string AdmissionId { get; }

            public string ResumeToken { get; }

            public HaivenSessionCreateOptions? Options { get; set; }

            public string? SessionId { get; set; }

            public string? JoinCode { get; set; }
        }

        private async Task EnterAsync(HaivenSessionAdmission admission)
        {
            room = admission;
            entering = true;
            var sameSocket = channel?.IsOpen == true && channel.ConnectionId == admission.ConnectionId;
            // The server has answered. On this socket the participation is
            // ours, so a later failure leaves it. Across a reconnect the proof
            // stays until session.resume moves it here.
            if (sameSocket) unanswered = null;
            try
            {
                if (!sameSocket) await ResumeRecoveredAdmission(admission);
                ThrowIfEndedWhileEntering(admission);
                unanswered = null;
                var ice = await FetchIceAsync(admission);
                ThrowIfEndedWhileEntering(admission);
                IceOptions = ice;
            }
            catch
            {
                // End already ran: the server closed the session or removed
                // this participation, or a 1008 close refused the credential.
                // There is nothing to leave or to replay.
                var ended = room != admission;
                room = null;
                heldDeclared.Clear();
                IceOptions = null;
                refreshIceAt = null;
                // A socket lost or replaced while entering fails the call, and
                // the controller is idle again with no resume pending.
                lostAt = null;
                var heldHere = channel?.IsOpen == true && channel.ConnectionId == admission.ConnectionId;
                if (ended || heldHere) unanswered = null;
                // Without a proof to replay, nothing will resume this
                // participation, but the server holds it for 30 seconds. Leave
                // over REST, which needs no socket, so a host's failed create
                // does not leave a session nobody answers. A kept proof means
                // the resume never reached the server: the next identical call
                // replays it, so the participation stays.
                if (!ended && unanswered == null)
                {
                    try
                    {
                        await sessions.LeaveAsync(admission.SessionId);
                    }
                    catch (HaivenRestException error) when (error.Code == "session_not_found")
                    {
                        // Already over on the server: refused, closed or removed.
                    }
                    catch (Exception error)
                    {
                        Diagnostic?.Invoke("leave", error);
                    }
                }
                State = HaivenP2PState.Idle;
                entering = false;
                throw;
            }
            entering = false;
            Signaling = new HaivenSessionSignaling(channel!, admission.SessionId,
                admission.Hosting ? admission.HostUserId : "", admission.Hosting ? null : admission.HostUserId, clock,
                admission.ParticipationId);
            Signaling.Start(admission.Hosting);
            nextRoster = clock() + RosterIntervalSeconds;
            if (lostAt == null)
            {
                State = HaivenP2PState.InSession;
                return;
            }
            // The socket dropped after the last reply arrived: the session is
            // entered on a closed socket and resumes on the next one, inside
            // the window that started at the drop. The signaling holds its
            // messages until then, as it does after a drop in a session.
            if (channel?.IsOpen != true) Signaling.SocketLost();
            State = HaivenP2PState.Resuming;
            ConnectionLost?.Invoke();
        }

        // Raised from Tick, not from inside the create or join, so a handler's
        // exception or a handler that leaves cannot fail or outlive the entry,
        // and a game that subscribes after the call returns still hears them.
        // One at a time, so a handler that throws leaves the rest for the next
        // Tick, and one that leaves the session drops them (End clears them).
        private void RaiseHeldChatDeclared()
        {
            var entered = room;
            while (!disposed && heldDeclared.Count > 0 && room == entered)
            {
                var declared = heldDeclared[0];
                heldDeclared.RemoveAt(0);
                if (declared.SessionId == entered!.SessionId) ChatDeclared?.Invoke(declared);
            }
        }

        // session.closed, a session.member.left naming this participation, or
        // a 1008 close ended the session while a request was in flight. Its
        // reply must not enter the session that ended, and a replay cannot
        // revive it.
        private void ThrowIfEndedWhileEntering(HaivenSessionAdmission admission)
        {
            if (room == admission) return;
            unanswered = null;
            throw new InvalidOperationException("haiven: the session ended while entering");
        }

        // The create or join that admitted us named the previous socket. Replay
        // already returned its ids. Resume onto the socket that is open now
        // before fetching ICE servers: the game service issues those for the
        // participation's current socket.
        private async Task ResumeRecoveredAdmission(HaivenSessionAdmission admission)
        {
            if (channel != null && channel.IsOpen && channel.ConnectionId == admission.ConnectionId) return;
            if (channel == null || !channel.IsOpen) throw SocketNotReady(channel);
            var reply = await channel.RequestAsync(WsTypes.SessionResume, new Contracts.V0.SessionResumeRequest
            {
                ParticipationId = admission.ParticipationId,
                PreviousConnectionId = admission.ConnectionId,
                ResumeToken = admission.ResumeToken,
            }, RequestTimeout);
            if (reply.Success != true)
            {
                // The server refused it. Replaying the same admission again
                // cannot revive an ended participation.
                unanswered = null;
                throw new InvalidOperationException(reply.Error ?? "session.resume failed");
            }
            var moved = WsApi.DecodeSessionResumeReply(reply)?.ConnectionId;
            admission.ConnectionId = !string.IsNullOrEmpty(moved) ? moved! : channel.ConnectionId ?? admission.ConnectionId;
        }

        // The game service issues the servers for the caller's participation on this
        // socket. A credential is checked only when an allocation is made, so a
        // fresh one matters for the next guest, not for connections already open.
        private async Task<PeerConnectionOptions> FetchIceAsync(HaivenSessionAdmission admission)
        {
            var reply = await channel!.RequestAsync(WsTypes.P2pIceServers, null, RequestTimeout);
            if (reply.Success != true) throw new InvalidOperationException(reply.Error ?? "p2p.ice.servers failed");
            var decoded = WsApi.DecodeP2pIceServersReply(reply)
                ?? throw new InvalidOperationException("haiven: p2p.ice.servers returned no servers");
            var options = ReadIceServers(decoded, out var refreshAt);
            refreshIceAt = refreshAt == null
                ? (double?)null
                : clock() + Math.Max(0, (refreshAt.Value - DateTimeOffset.UtcNow).TotalSeconds);
            return options;
        }

        private async Task RefreshIceAsync()
        {
            if (iceRunning || room == null) return;
            iceRunning = true;
            refreshIceAt = null;
            var current = room;
            try
            {
                var options = await FetchIceAsync(current);
                if (room != current) return;
                IceOptions = options;
                IceOptionsChanged?.Invoke(options);
            }
            catch (Exception error)
            {
                Diagnostic?.Invoke("ice", error);
                if (room == current) refreshIceAt = clock() + IceRetrySeconds;
            }
            finally
            {
                iceRunning = false;
            }
        }

        private void OnLost() => Lose(channel?.CloseKind, channel?.CloseReason);

        // A plain drop, 1013 auth_unavailable included, keeps the credential, so
        // the participation resumes. After any 1008 a new socket with this
        // credential is refused too, so there is nothing to resume on (SDK-P2P-6).
        private void Lose(HaivenSessionCloseKind? kind, string? reason)
        {
            if (room == null) return;
            if (kind != null && !HaivenSessionClose.MayReconnect(kind.Value))
            {
                End(HaivenSessionClose.RequiresSignIn(kind.Value) ? HaivenP2PEndReason.SignedOut : HaivenP2PEndReason.SocketRefused, reason);
                return;
            }
            // While a create or join is entering, the session is not entered
            // yet, so the controller stays admitting. The entry's request fails
            // with the socket; when its reply had already arrived, the entry
            // starts the resume itself.
            if (entering)
            {
                if (lostAt == null) lostAt = clock();
                return;
            }
            if (State == HaivenP2PState.Resuming) return;
            // The peer connections keep running meanwhile (SDK-P2P-5).
            State = HaivenP2PState.Resuming;
            lostAt = clock();
            ConnectionLost?.Invoke();
        }

        private void KeepResuming(double now)
        {
            if (room == null) return;
            // Checked before the in-flight return. A resume that started near
            // the end of the window must not hold the peer channels open for
            // the rest of the request timeout.
            if (ResumeExpired(now))
            {
                ExpireResume();
                return;
            }
            if (resumeInFlight) return;
            if (channel != null && channel.IsOpen && channel.ConnectionId != room.ConnectionId) _ = ResumeAsync();
        }

        private bool ResumeExpired(double now) => lostAt != null && now - lostAt > ResumeWindowSeconds;

        // The participation is over. Close the peer connections the controller
        // knows about, then end, so a late resume reply cannot restore it.
        private void ExpireResume()
        {
            var peers = Peers;
            if (peers != null)
            {
                foreach (var userId in peers.ConnectedUsers().ToList())
                    peers.DropUser(userId);
            }
            End(HaivenP2PEndReason.ResumeWindowElapsed, null);
        }

        private async Task ResumeAsync()
        {
            resumeInFlight = true;
            var resumed = channel!;
            var current = room!;
            try
            {
                var reply = await resumed.RequestAsync(WsTypes.SessionResume, new Contracts.V0.SessionResumeRequest
                {
                    ParticipationId = current.ParticipationId,
                    PreviousConnectionId = current.ConnectionId,
                    ResumeToken = current.ResumeToken,
                }, RequestTimeout);
                if (room != current) return;
                // A reply that arrives after the window does not restore it.
                if (ResumeExpired(clock()))
                {
                    ExpireResume();
                    return;
                }
                if (reply.Success != true)
                {
                    // session_not_found covers every refusal: the window ended,
                    // the session closed, or another socket resumed first.
                    End(HaivenP2PEndReason.ResumeRefused, reply.Error);
                    return;
                }
                var moved = WsApi.DecodeSessionResumeReply(reply)?.ConnectionId;
                current.ConnectionId = !string.IsNullOrEmpty(moved) ? moved! : resumed.ConnectionId ?? "";
                Signaling?.Rebind(resumed);
                State = HaivenP2PState.InSession;
                lostAt = null;
                // After a resume the host reads the roster at once (SDK-P2P-10):
                // an event sent during the gap may be lost.
                nextRoster = 0;
                Resumed?.Invoke();
            }
            catch (Exception error) when (error is TimeoutException || error is InvalidOperationException || error is TaskCanceledException)
            {
                // The new socket closed or did not answer; the next one tries again while the window lasts.
                Diagnostic?.Invoke("resume", error);
            }
            finally
            {
                resumeInFlight = false;
            }
        }

        // The host closes the connection to anyone the server no longer lists,
        // in case a session.member.left was lost.
        private async Task CheckRosterAsync()
        {
            if (rosterRunning || room == null) return;
            rosterRunning = true;
            nextRoster = clock() + RosterIntervalSeconds;
            var current = room;
            try
            {
                var roster = await sessions.RosterAsync(current.SessionId);
                if (room != current || Peers == null) return;
                var members = (roster.Members ?? new List<RosterMember>())
                    .Select(member => member.UserId)
                    .Where(userId => !string.IsNullOrEmpty(userId))
                    .Select(userId => userId!);
                foreach (var userId in NotOnRoster(Peers.ConnectedUsers(), members))
                {
                    Peers.DropUser(userId);
                    MemberLeft?.Invoke(userId, "not_on_roster");
                }
            }
            catch (HaivenRestException error) when (error.Code == "session_not_found")
            {
                if (room == current) End(HaivenP2PEndReason.Closed, error.Code);
            }
            catch (HaivenRestException error) when (error.StatusCode == 401)
            {
                if (room == current) End(HaivenP2PEndReason.SignedOut, error.Code ?? "unauthorized");
            }
            catch (Exception error)
            {
                Diagnostic?.Invoke("roster", error);
            }
            finally
            {
                rosterRunning = false;
            }
        }

        private void OnEvent(ServerFrame frame)
        {
            if (frame.Payload == null) return;
            // A declaration can arrive before the admission reply sets the room.
            if (room == null && !(State == HaivenP2PState.Admitting && frame.Type == WsTypes.SessionChatDeclared)) return;
            try
            {
                switch (frame.Type)
                {
                    case WsTypes.SessionMemberJoined:
                        var joined = Json.V0.ContractsJson.ReadSessionMemberJoined(frame.Payload, "payload");
                        if (joined.SessionId == room!.SessionId) MemberJoined?.Invoke(joined.UserId);
                        break;
                    case WsTypes.SessionMemberLeft:
                        OnMemberLeft(Json.V0.ContractsJson.ReadSessionMemberLeft(frame.Payload, "payload"));
                        break;
                    case WsTypes.SessionChatDeclared:
                        var declared = Json.V0.ContractsJson.ReadSessionChatDeclared(frame.Payload, "payload");
                        // A host may declare a chat as soon as a guest is
                        // admitted, before the guest has entered: hold it until
                        // a chat filter can be built on the session. If admission
                        // completed during the pump, keep newer declarations
                        // behind the ones waiting for the next Tick.
                        if (State == HaivenP2PState.Admitting || heldDeclared.Count > 0) heldDeclared.Add(declared);
                        else if (declared.SessionId == room!.SessionId) ChatDeclared?.Invoke(declared);
                        break;
                    case WsTypes.SessionClosed:
                        var closed = Json.V0.ContractsJson.ReadSessionClosed(frame.Payload, "payload");
                        if (closed.SessionId == room!.SessionId) End(HaivenP2PEndReason.Closed, closed.Reason);
                        break;
                }
            }
            catch (Json.HaivenJsonException error)
            {
                Diagnostic?.Invoke(frame.Type, error);
            }
        }

        // The server ended this participation; close the peer at once rather
        // than wait for the connection to fail (SDK-P2P-11).
        private void OnMemberLeft(Contracts.V0.SessionMemberLeft left)
        {
            if (room == null || left.SessionId != room.SessionId) return;
            if (left.ParticipationId == room.ParticipationId)
            {
                End(HaivenP2PEndReason.Removed, left.Reason);
                return;
            }
            if (!room.Hosting && left.UserId == room.HostUserId)
            {
                End(HaivenP2PEndReason.Closed, left.Reason);
                return;
            }
            if (room.Hosting) Peers?.DropUser(left.UserId);
            MemberLeft?.Invoke(left.UserId, left.Reason);
        }

        private void End(HaivenP2PEndReason reason, string? code)
        {
            if (room == null) return;
            room = null;
            heldDeclared.Clear();
            Signaling?.Stop();
            Signaling = null;
            IceOptions = null;
            refreshIceAt = null;
            lostAt = null;
            State = HaivenP2PState.Idle;
            Ended?.Invoke(reason, code);
        }

        private void ThrowIfDisposed()
        {
            if (disposed) throw new ObjectDisposedException(nameof(HaivenP2PSession));
        }
    }
}
