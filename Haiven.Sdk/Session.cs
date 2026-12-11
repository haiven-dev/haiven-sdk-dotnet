using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Haiven.Sdk.Json;

namespace Haiven.Sdk
{
    public enum HaivenSessionState
    {
        Pending,
        Authenticated,
        Expired,
        Closed,
    }

    /// <summary>
    /// What a socket close means for the credential that opened it. Finite and
    /// SDK-local: the server sends a close code and a reason string, and this is
    /// the part of them a game acts on.
    /// </summary>
    public enum HaivenSessionCloseKind
    {
        /// <summary>
        /// The connection ended for a reason unrelated to the credential: network
        /// loss, a server restart, or the caller's own close. The credential is
        /// still good, and a new socket may authenticate with it.
        /// </summary>
        Transport,

        /// <summary><c>1008 unauthorized</c>: the server refused the credential in the handshake.</summary>
        CredentialRefused,

        /// <summary>
        /// <c>1008 credential_revoked</c>: the player or an operator revoked the
        /// game credential while the socket was open.
        /// </summary>
        CredentialRevoked,

        /// <summary>
        /// Any other <c>1008</c>, for example <c>parental_consent_denied</c>. The
        /// server refused this socket for a reason a new socket with the same
        /// credential does not change.
        /// </summary>
        Policy,
    }

    /// <summary>Classifies socket closes, identically in every Haiven SDK.</summary>
    public static class HaivenSessionClose
    {
        /// <summary><c>websocket.StatusPolicyViolation</c>: every close the server makes on purpose.</summary>
        public const int PolicyViolation = 1008;

        /// <summary>Classifies a close by its code and reason alone.</summary>
        public static HaivenSessionCloseKind Classify(int code, string? reason)
        {
            if (code != PolicyViolation) return HaivenSessionCloseKind.Transport;
            switch (reason)
            {
                case "unauthorized":
                    return HaivenSessionCloseKind.CredentialRefused;
                case "credential_revoked":
                    return HaivenSessionCloseKind.CredentialRevoked;
                default:
                    return HaivenSessionCloseKind.Policy;
            }
        }

        /// <summary>
        /// True when the credential will not authenticate again: discard it and
        /// run the game login handoff before opening another socket.
        /// </summary>
        public static bool RequiresSignIn(HaivenSessionCloseKind kind) =>
            kind == HaivenSessionCloseKind.CredentialRefused || kind == HaivenSessionCloseKind.CredentialRevoked;

        /// <summary>
        /// True when a new socket may authenticate with the same credential. Only
        /// a transport close qualifies; reconnecting after any <c>1008</c> repeats
        /// the refusal.
        /// </summary>
        public static bool MayReconnect(HaivenSessionCloseKind kind) => kind == HaivenSessionCloseKind.Transport;
    }

    /// <summary>A parsed server frame together with the exact text received.</summary>
    public sealed class ReceivedFrame
    {
        public ReceivedFrame(string json, ServerFrame frame)
        {
            Json = json;
            Frame = frame;
        }

        public string Json { get; }

        public ServerFrame Frame { get; }
    }

    /// <summary>
    /// The server refused a request made with <see cref="HaivenSessionCore.RequestAsync(string, object?, CancellationToken)"/>:
    /// its reply carried <c>success: false</c>. The realtime counterpart of
    /// <see cref="HaivenRestException"/>.
    ///
    /// Branch on <see cref="Code"/>, never on the message. A refusal because the
    /// session had lapsed is never one of these: the session re-authenticates and
    /// resends that request, and the task completes with the resent request's reply.
    /// </summary>
    public sealed class HaivenWsRequestException : Exception
    {
        public HaivenWsRequestException(string requestType, ServerFrame frame, string? environment)
            : base("haiven: " + requestType + " was refused" + (frame?.Error is null ? "." : " (" + frame.Error + ")."))
        {
            RequestType = requestType;
            Frame = frame ?? throw new ArgumentNullException(nameof(frame));
            RequestId = frame.RequestId ?? "";
            Code = frame.Error;
            IsCodeRecognised = frame.IsErrorRecognised;
            Guidance = frame.Guidance ?? ErrorGuidance.For(ErrorGuidanceSurface.Ws, Code ?? "", null, environment);
        }

        /// <summary>The wire type of the refused request.</summary>
        public string RequestType { get; }

        public string RequestId { get; }

        /// <summary>The server's error code, verbatim; null when the refusal carried none. Branch on this.</summary>
        public string? Code { get; }

        /// <summary>Whether this build's realtime error vocabulary knows <see cref="Code"/>, reported apart from its value.</summary>
        public bool IsCodeRecognised { get; }

        /// <summary>What to do about it: the guidance for <see cref="Code"/>, or the <c>unknown-code</c> guidance.</summary>
        public ErrorGuidance Guidance { get; }

        /// <summary>The refusal as it arrived.</summary>
        public ServerFrame Frame { get; }
    }

    /// <summary>
    /// The session closed, or the game disposed it, before a request made with
    /// <see cref="HaivenSessionCore.RequestAsync(string, object?, CancellationToken)"/>
    /// was answered. Whether the server acted on the request is unknown.
    /// </summary>
    public sealed class HaivenWsRequestClosedException : InvalidOperationException
    {
        public HaivenWsRequestClosedException(string requestType, string requestId, HaivenSessionCloseKind? closeKind, ErrorGuidance? closeGuidance)
            : base("haiven: the session closed before " + requestType + " was answered.")
        {
            RequestType = requestType;
            RequestId = requestId;
            CloseKind = closeKind;
            CloseGuidance = closeGuidance;
        }

        /// <summary>The wire type of the unanswered request.</summary>
        public string RequestType { get; }

        /// <summary>Its request id; empty when the session was already closed and nothing was sent.</summary>
        public string RequestId { get; }

        /// <summary>How the socket closed; null when the game disposed the session without a close.</summary>
        public HaivenSessionCloseKind? CloseKind { get; }

        /// <summary>The session's <see cref="HaivenSessionCore.CloseGuidance"/>, when the server gave a close reason.</summary>
        public ErrorGuidance? CloseGuidance { get; }
    }

    /// <summary>
    /// Engine-neutral Haiven session state over an injected socket.
    ///
    /// The host owns connection establishment. Call <see cref="Opened"/> once
    /// the socket is writable; the session then performs the required first-frame
    /// authentication, queues application frames until it succeeds, and
    /// re-authenticates on the same socket after <c>auth.expired</c>.
    /// </summary>
    public sealed class HaivenSessionCore : IDisposable
    {
        private const string Auth = "auth";
        private const string AuthSuccess = "auth.success";
        private const string AuthExpired = "auth.expired";
        private const string AuthFailure = "auth.failure";
        private const string AuthExpiredDropped = "auth.expired.dropped";

        private readonly IHaivenSocket socket;
        private readonly Func<string> tokenSource;
        private readonly Func<string> nextRequestId;
        private readonly IHaivenJsonCodec codec;
        private readonly Queue<ClientFrame> pending = new Queue<ClientFrame>();

        // Written and not yet answered, oldest first. Only what the server names
        // as refused or dropped is resent from here: a request it accepted before
        // a lapse has its reply parked and replayed, so a blind resend duplicates
        // it (SDK-RECOVERY-1..5).
        private readonly List<ClientFrame> inFlight = new List<ClientFrame>();

        // Refused or dropped requests, written again after the next auth.success.
        private readonly List<ClientFrame> awaitingResend = new List<ClientFrame>();
        private bool opened;
        private bool disposed;
        private volatile string? connectionId;
        private volatile string? authenticationFailure;

        // Requests made with RequestAsync, by request id, until a reply, a close
        // or a cancellation settles them.
        private readonly ConcurrentDictionary<string, Waiter> waiters = new ConcurrentDictionary<string, Waiter>();

        // Requests whose wait was cancelled, so a frame of theirs still queued for
        // the next auth.success, or recovered after an expiry or a loss report, is
        // dropped instead of written. The cancellation callback may run on any
        // thread, so it only records the id here; the session's own thread drops
        // the frame when it flushes or requeues.
        private readonly ConcurrentDictionary<string, byte> cancelled = new ConcurrentDictionary<string, byte>();

        private sealed class Waiter
        {
            public Waiter(string type)
            {
                Type = type;
            }

            public string Type { get; }

            public TaskCompletionSource<ServerFrame> Reply { get; } =
                new TaskCompletionSource<ServerFrame>(TaskCreationOptions.RunContinuationsAsynchronously);

            public CancellationTokenRegistration Cancellation { get; set; }
        }

        public HaivenSessionCore(
            IHaivenSocket socket,
            Func<string> tokenSource,
            Func<string>? nextRequestId = null,
            IHaivenJsonCodec? codec = null)
        {
            this.socket = socket ?? throw new ArgumentNullException(nameof(socket));
            this.tokenSource = tokenSource ?? throw new ArgumentNullException(nameof(tokenSource));
            this.nextRequestId = nextRequestId ?? DefaultRequestId;
            this.codec = codec ?? HaivenJson.Default;
            socket.Received += Receive;
            socket.Closed += SocketClosed;
        }

        public HaivenSessionState State { get; private set; } = HaivenSessionState.Pending;

        /// <summary>
        /// The server's id for this socket, from the <c>connectionId</c> of its
        /// <c>auth.success</c>; null before the first one, after the socket closes
        /// and after <see cref="Dispose"/>. A re-auth on the same socket keeps it.
        /// P2P admission binds a participation to this id, so a
        /// <see cref="HaivenP2PSession"/> attached after the handshake reads it here.
        /// </summary>
        public string? ConnectionId => connectionId;

        /// <summary>The game called <see cref="Dispose"/>.</summary>
        internal bool IsDisposed => disposed;

        // What the close meant for the credential (SDK-CREDENTIAL-1 to -4), decided
        // once from the state the session was in when it closed; Retain before then.
        // A P2P admission refused after the close, including on a channel attached
        // later, gives the same advice as CredentialActionRequired did.
        internal HaivenCredentialAction CloseCredentialAction { get; private set; } = HaivenCredentialAction.Retain;

        // The reason the socket closed with, such as unauthorized; null before the close.
        internal string? CloseReason { get; private set; }

        // The code of the auth.failure that refused this socket's re-authentication,
        // until a later auth.success; read by a P2P channel attached afterwards.
        internal string? AuthenticationFailure => authenticationFailure;

        /// <summary>The JSON codec this session parses and writes frames with.</summary>
        public IHaivenJsonCodec Codec => codec;

        public event Action<ReceivedFrame>? FrameReceived;

        public event Action<ReceivedFrame>? ReplyReceived;

        public event Action<ReceivedFrame>? EventReceived;

        public event Action? Authenticated;

        public event Action? Expired;

        /// <summary>
        /// The server refused a re-auth credential (<c>auth.failure</c> on a live
        /// socket), with its code. The session stops same-socket re-authentication;
        /// <see cref="CredentialActionRequired"/> says whether to retry fresh.
        /// </summary>
        public event Action<string?>? AuthenticationFailed;

        /// <summary>
        /// Asks the credential owner to clear a rejected credential or retry a
        /// refused same-socket re-auth on a fresh socket. Ordinary disconnects
        /// deliberately produce no action.
        /// </summary>
        public event Action<HaivenCredentialAction>? CredentialActionRequired;

        /// <summary>
        /// The socket closed, with the code and reason it closed with. <see cref="CloseKind"/>
        /// is already set when this is raised.
        /// </summary>
        public event Action<int, string>? Closed;

        /// <summary>
        /// What the close means for the credential, once the session is closed;
        /// null before. See <see cref="HaivenSessionClose"/>.
        /// </summary>
        public HaivenSessionCloseKind? CloseKind { get; private set; }

        /// <summary>
        /// What to do about a close the server gave a reason for, looked up as
        /// <c>&lt;code&gt;:&lt;reason&gt;</c> on the <c>ws-close</c> surface; null
        /// before the close, and for a close with no reason, such as a dropped connection.
        /// </summary>
        public ErrorGuidance? CloseGuidance { get; private set; }

        /// <summary>
        /// The configured environment (<see cref="HaivenConfig.Environment"/>),
        /// whose docs host the guidance on frames and closes links to; null uses
        /// the default environment's docs.
        /// </summary>
        public string? Environment { get; set; }

        /// <summary>
        /// The game let go of this session with <see cref="Dispose"/>. Raised
        /// once, and only when the socket had not closed first: a socket the
        /// game disposes without closing raises no <see cref="Closed"/>.
        /// </summary>
        public event Action? Disposed;

        /// <summary>Starts the required first-frame authentication exactly once.</summary>
        public void Opened()
        {
            ThrowIfDisposed();
            if (State == HaivenSessionState.Closed)
            {
                throw new InvalidOperationException("haiven: cannot open a closed session");
            }

            if (opened) return;
            opened = true;
            try
            {
                Authenticate();
            }
            catch
            {
                // A socket that refused the handshake (one not yet connected, say)
                // leaves the session openable once the host fixes the order.
                opened = false;
                throw;
            }
        }

        /// <summary>Sends a frame, or queues it until authentication succeeds.</summary>
        public ClientFrame Send(string type, object? payload = null)
        {
            ThrowIfDisposed();
            if (State == HaivenSessionState.Closed)
            {
                throw new InvalidOperationException("haiven: send on a closed session");
            }

            var frame = new ClientFrame
            {
                Type = type,
                RequestId = nextRequestId(),
                Payload = payload,
            };

            if (State == HaivenSessionState.Authenticated)
            {
                Write(frame);
            }
            else
            {
                pending.Enqueue(frame);
            }

            return frame;
        }

        /// <summary>
        /// Sends a request and completes with the reply that accepts it, the way a
        /// generated REST method completes with its response. Decode the reply's
        /// payload with the matching <c>WsApi.Decode…Reply</c>, or use
        /// <see cref="RequestAsync{T}(string, object?, Func{ServerFrame, T}, CancellationToken)"/>.
        /// </summary>
        /// <remarks>
        /// <para>The frame goes out exactly as <see cref="Send"/> would send it:
        /// queued while the session is not usable yet, and resent by the session
        /// when the server names it as lost to an expiry. The task follows the
        /// request, not one write of it, so it completes with whichever reply
        /// answers it first.</para>
        /// <para>Faults with <see cref="HaivenWsRequestException"/> when the server
        /// refuses the request, and with <see cref="HaivenWsRequestClosedException"/>
        /// when the session closes or is disposed first (or already has been). Is
        /// cancelled by <paramref name="cancellationToken"/>, which stops the wait:
        /// a frame not yet written (still queued for the next <c>auth.success</c>)
        /// is dropped, and one already written is not recalled, though the session
        /// never resends it after an expiry or a loss report. There is no built-in
        /// timeout. Completes off the socket's thread, and an <c>await</c> resumes
        /// on the caller's context.</para>
        /// <para><c>chat.typing</c> and <c>chat.channel.active</c> are answered only
        /// when refused; send them with <see cref="Send"/>.</para>
        /// </remarks>
        public Task<ServerFrame> RequestAsync(string type, object? payload = null, CancellationToken cancellationToken = default)
        {
            if (type is null) throw new ArgumentNullException(nameof(type));
            if (cancellationToken.IsCancellationRequested) return Task.FromCanceled<ServerFrame>(cancellationToken);
            if (disposed || State == HaivenSessionState.Closed)
            {
                return Task.FromException<ServerFrame>(new HaivenWsRequestClosedException(type, "", CloseKind, CloseGuidance));
            }

            var frame = new ClientFrame
            {
                Type = type,
                RequestId = nextRequestId(),
                Payload = payload,
            };
            var waiter = new Waiter(type);
            // Registered before the write: a socket may deliver the reply from
            // inside Send.
            waiters[frame.RequestId] = waiter;
            if (cancellationToken.CanBeCanceled)
            {
                waiter.Cancellation = cancellationToken.Register(() =>
                {
                    if (!waiters.TryRemove(frame.RequestId, out var stopped)) return;
                    cancelled[frame.RequestId] = 0;
                    stopped.Reply.TrySetCanceled(cancellationToken);
                });
            }

            try
            {
                // A cancellation from another thread may already have run, even
                // inside Register: its frame is dropped, never written.
                if (State == HaivenSessionState.Authenticated) WriteUnlessCancelled(frame);
                else pending.Enqueue(frame);
            }
            catch (Exception failure)
            {
                if (waiters.TryRemove(frame.RequestId, out var failed))
                {
                    failed.Cancellation.Dispose();
                    failed.Reply.TrySetException(failure);
                }
            }

            return waiter.Reply.Task;
        }

        /// <summary>
        /// <see cref="RequestAsync(string, object?, CancellationToken)"/>, with the
        /// accepting reply's payload decoded by <paramref name="decode"/>, such as
        /// <c>WsApi.DecodeNotificationsListReply</c>.
        /// </summary>
        public async Task<T> RequestAsync<T>(string type, object? payload, Func<ServerFrame, T> decode, CancellationToken cancellationToken = default)
        {
            if (decode is null) throw new ArgumentNullException(nameof(decode));
            var reply = await RequestAsync(type, payload, cancellationToken).ConfigureAwait(false);
            return decode(reply);
        }

        public void Close()
        {
            ThrowIfDisposed();
            if (State != HaivenSessionState.Closed) socket.Close();
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            connectionId = null;
            socket.Received -= Receive;
            socket.Closed -= SocketClosed;
            AbandonWaiters();
            if (State != HaivenSessionState.Closed) Disposed?.Invoke();
        }

        /// <summary>Session control frames: never the reply to a request made with <see cref="RequestAsync(string, object?, CancellationToken)"/>.</summary>
        private static bool IsControlType(string? type) =>
            type == AuthSuccess || type == AuthExpired || type == AuthFailure || type == AuthExpiredDropped;

        /// <summary>Settles the request this reply answers, if one is waiting.</summary>
        private void SettleWaiter(ServerFrame frame)
        {
            if (string.IsNullOrEmpty(frame.RequestId) || !waiters.TryRemove(frame.RequestId!, out var waiter)) return;
            waiter.Cancellation.Dispose();
            if (frame.Success == true) waiter.Reply.TrySetResult(frame);
            else waiter.Reply.TrySetException(new HaivenWsRequestException(waiter.Type, frame, Environment));
        }

        /// <summary>Faults every request still waiting; the session closed or was disposed.</summary>
        private void AbandonWaiters()
        {
            foreach (var requestId in waiters.Keys)
            {
                if (!waiters.TryRemove(requestId, out var waiter)) continue;
                waiter.Cancellation.Dispose();
                waiter.Reply.TrySetException(new HaivenWsRequestClosedException(waiter.Type, requestId, CloseKind, CloseGuidance));
            }
        }

        private void Authenticate()
        {
#if UNITY_5_3_OR_NEWER
            var payload = new Dictionary<string, object>
            {
                ["token"] = tokenSource(),
                ["sdk"] = new Dictionary<string, string>
                {
                    ["name"] = "haiven-unity",
                    ["version"] = "0.1.0-preview.2", // x-release-please-version
                    ["platform"] = "unity",
                },
            };
#else
            var payload = tokenSource();
#endif
            Write(new ClientFrame
            {
                Type = Auth,
                RequestId = nextRequestId(),
                Payload = payload,
            });
        }

        private void Write(ClientFrame frame)
        {
            if (frame.Type != Auth) inFlight.Add(frame);
            socket.Send(codec.Write(writer => WriteFrame(writer, frame)));
        }

        // The envelope by hand, so no reflection reaches it: camelCase members, and
        // a null payload absent rather than null, as the reflective writer it
        // replaces spelled it.
        private void WriteFrame(IHaivenJsonWriter writer, ClientFrame frame)
        {
            writer.WriteStartObject();
            writer.WritePropertyName("type");
            writer.WriteString(frame.Type);
            writer.WritePropertyName("requestId");
            writer.WriteString(frame.RequestId);
            if (frame.Payload != null)
            {
                writer.WritePropertyName("payload");
                HaivenJsonWrite.Value(writer, frame.Payload, codec);
            }

            writer.WriteEndObject();
        }

        private void Flush()
        {
            var resend = awaitingResend.ToArray();
            awaitingResend.Clear();
            foreach (var frame in resend) WriteUnlessCancelled(frame);
            while (pending.Count > 0) WriteUnlessCancelled(pending.Dequeue());
        }

        /// <summary>
        /// Gives up on a request sent with <see cref="Send"/> whose wait its
        /// caller abandoned, such as on a timeout of its own: a frame still queued
        /// is dropped, and one already written is never resent by an expiry or a
        /// loss report. Safe from any thread; the session's thread drops the
        /// frame when it flushes or requeues.
        /// </summary>
        internal void Abandon(string requestId)
        {
            if (string.IsNullOrEmpty(requestId) || State == HaivenSessionState.Closed) return;
            cancelled[requestId] = 0;
        }

        /// <summary>
        /// Writes a queued or recovered frame, unless its request's wait was
        /// cancelled: recovery never resends a request the caller gave up on.
        /// </summary>
        private void WriteUnlessCancelled(ClientFrame frame)
        {
            if (cancelled.TryRemove(frame.RequestId, out _)) return;
            Write(frame);
        }

        /// <summary>Removes and returns the unanswered request with this id, if any.</summary>
        private ClientFrame? TakeInFlight(string requestId)
        {
            var index = inFlight.FindIndex(frame => frame.RequestId == requestId);
            if (index < 0) return null;
            var frame = inFlight[index];
            inFlight.RemoveAt(index);
            return frame;
        }

        /// <summary>Sends recovered requests now if the session is usable, else after the next auth.success.</summary>
        private void Requeue(IEnumerable<ClientFrame> frames)
        {
            foreach (var frame in frames)
            {
                // A loss report arrives after the auth.success that ended its
                // episode, so its resends go out here, not through Flush. A
                // cancelled request is not resent on either path.
                if (State == HaivenSessionState.Authenticated) WriteUnlessCancelled(frame);
                else awaitingResend.Add(frame);
            }
        }

        private void HandleExpired(ServerFrame frame)
        {
            // A correlated notice names the one request the lapse refused.
            if (!string.IsNullOrEmpty(frame.RequestId) && TakeInFlight(frame.RequestId!) is { } refused)
            {
                awaitingResend.Add(refused);
            }

            // One re-auth per episode, on the same socket, however many notices it produced.
            if (State == HaivenSessionState.Expired) return;
            State = HaivenSessionState.Expired;
            Expired?.Invoke();
            Authenticate();
        }

        /// <summary>
        /// The overflow half of an expiry. It arrives after the auth.success that ended
        /// the episode, so what it names goes out at once rather than waiting.
        /// </summary>
        private void HandleDropped(ServerFrame frame)
        {
            var named = new List<ClientFrame>();
            var truncated = false;
            if (frame.Payload is { Kind: HaivenJsonKind.Object } report)
            {
                if (report.TryGetProperty("requestIds", out var ids) && ids.Kind == HaivenJsonKind.Array)
                {
                    foreach (var id in ids.EnumerateArray())
                    {
                        if (id.Kind == HaivenJsonKind.String && TakeInFlight(id.GetString()) is { } dropped)
                        {
                            named.Add(dropped);
                        }
                    }
                }

                truncated = report.TryGetProperty("truncated", out var flag) && flag.Kind == HaivenJsonKind.True;
            }

            // A truncated list is a sample: every request still unanswered is suspect.
            // Read before resending, because a resend is in flight again.
            var suspect = truncated ? inFlight.ToArray() : Array.Empty<ClientFrame>();
            if (truncated) inFlight.Clear();
            Requeue(named);
            Requeue(suspect);
        }

        private void Receive(string json)
        {
            var received = new ReceivedFrame(json, ServerFrame.Parse(json, codec));
            if (received.Frame.Error != null && Environment != null)
            {
                received.Frame.Guidance = ErrorGuidance.For(ErrorGuidanceSurface.Ws, received.Frame.Error, null, Environment);
            }
            // An application reply settles its awaited request before any
            // subscriber sees the frame: one that throws, or closes the session on
            // this reply, cannot strand the request or turn it into a closed one.
            // The task completes asynchronously, so subscribers still run first.
            if (received.Frame.IsReply && !IsControlType(received.Frame.Type)) SettleWaiter(received.Frame);
            if (received.Frame.Type == AuthSuccess) RememberConnectionId(received.Frame);
            // A refusal is recorded before any subscriber sees its frame: a game that
            // attaches a replacement socket from FrameReceived still leaves this session
            // reading as refused, so a P2P create or join waiting on it ends with the
            // refusal instead of following the replacement (SDK-P2P-1). The credential
            // and authentication notifications below keep their order.
            if (received.Frame.Type == AuthFailure)
            {
                // Same-socket refusal is not proof the credential is invalid. A
                // fresh first-frame handshake is the authoritative check.
                State = HaivenSessionState.Expired;
                authenticationFailure = received.Frame.Error ?? "auth.failure";
            }
            FrameReceived?.Invoke(received);

            if (received.Frame.Type == AuthSuccess)
            {
                // A replayed handshake reply on an authenticated session is a no-op.
                if (State == HaivenSessionState.Authenticated) return;
                authenticationFailure = null;
                State = HaivenSessionState.Authenticated;
                Authenticated?.Invoke();
                Flush();
                return;
            }

            if (received.Frame.Type == AuthExpired)
            {
                HandleExpired(received.Frame);
                return;
            }

            if (received.Frame.Type == AuthFailure)
            {
                var credentialAction = HaivenCredentialLifecycle.ForAuthenticationFailure(received.Frame.Error);
                if (credentialAction != HaivenCredentialAction.Retain)
                    CredentialActionRequired?.Invoke(credentialAction);
                AuthenticationFailed?.Invoke(received.Frame.Error);
                return;
            }

            if (received.Frame.Type == AuthExpiredDropped)
            {
                HandleDropped(received.Frame);
                return;
            }

            if (received.Frame.IsReply)
            {
                if (!string.IsNullOrEmpty(received.Frame.RequestId))
                {
                    TakeInFlight(received.Frame.RequestId!);
                    // A cancelled request that was already written is answered here.
                    cancelled.TryRemove(received.Frame.RequestId!, out _);
                }
                ReplyReceived?.Invoke(received);
            }
            else
            {
                EventReceived?.Invoke(received);
            }
        }

        private void RememberConnectionId(ServerFrame frame)
        {
            if (frame.Payload is { Kind: HaivenJsonKind.Object } payload
                && payload.TryGetProperty("connectionId", out var id)
                && id.Kind == HaivenJsonKind.String
                && id.GetString().Length > 0)
            {
                connectionId = id.GetString();
            }
        }

        private void SocketClosed(int code, string reason)
        {
            if (State == HaivenSessionState.Closed) return;
            var previousState = State;
            connectionId = null;
            CloseKind = HaivenSessionClose.Classify(code, reason);
            // Set before State, so a reader that sees Closed sees the action too.
            var credentialAction = HaivenCredentialLifecycle.ForSocketClose(previousState, code, reason);
            CloseCredentialAction = credentialAction;
            CloseReason = reason;
            if (!string.IsNullOrEmpty(reason))
            {
                CloseGuidance = ErrorGuidance.For(
                    ErrorGuidanceSurface.WsClose,
                    code.ToString(System.Globalization.CultureInfo.InvariantCulture) + ":" + reason,
                    null,
                    Environment);
            }
            State = HaivenSessionState.Closed;
            pending.Clear();
            inFlight.Clear();
            awaitingResend.Clear();
            cancelled.Clear();
            AbandonWaiters();
            if (credentialAction != HaivenCredentialAction.Retain)
                CredentialActionRequired?.Invoke(credentialAction);
            Closed?.Invoke(code, reason);
        }

        private static string DefaultRequestId() => Guid.NewGuid().ToString("D");

        private void ThrowIfDisposed()
        {
            if (disposed) throw new ObjectDisposedException(nameof(HaivenSessionCore));
        }
    }
}
