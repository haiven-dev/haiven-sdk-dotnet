using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Haiven.Sdk.Json;
using Haiven.Sdk.Rest;

namespace Haiven.Sdk
{
    /// <summary>
    /// Schedules analytics work for the host runtime. Unity supplies a coroutine-backed
    /// implementation for WebGL; ordinary .NET hosts use the built-in task scheduler.
    /// </summary>
    public interface IAnalyticsScheduler
    {
        /// <summary>Runs <paramref name="operation"/> later. Throwing means it was not scheduled.</summary>
        void Start(Func<Task> operation);
        Task Delay(TimeSpan duration, CancellationToken cancellationToken);
        void Post(Action callback);
    }

    /// <summary>
    /// The telemetry consent mode. The host application sets it after applying its own
    /// notice, consent, age-gating, region and platform rules; the SDK never infers it.
    /// A value outside the three named modes is treated as <see cref="TelemetryConsent.Disabled"/>.
    /// </summary>
    public enum TelemetryConsent
    {
        /// <summary>Nothing is queued or sent. The default.</summary>
        Disabled,

        /// <summary>
        /// Only <c>sdk.health</c> and <c>game.launch</c>, which need no consent prompt, and
        /// with no analytics session id. Every other event type is dropped.
        /// </summary>
        Essential,

        /// <summary>
        /// Every event type. Set it only after the player opts in; one opt-in covers product
        /// analytics and diagnostic reports.
        /// </summary>
        Extended,
    }

    /// <summary>Bounds, retry policy and starting consent for <see cref="AnalyticsBatcher"/>.</summary>
    public sealed class AnalyticsBatcherOptions
    {
        private int batchSize = 100;
        private int maxBufferedEvents = 1000;
        private int maxRetries = 3;
        private TimeSpan flushInterval = TimeSpan.FromSeconds(1);
        private TimeSpan initialRetryDelay = TimeSpan.FromSeconds(1);
        private TimeSpan maxRetryDelay = TimeSpan.FromSeconds(30);

        /// <summary>Events per request. The analytics endpoint accepts 1 through 100.</summary>
        public int BatchSize
        {
            get => batchSize;
            set => batchSize = value >= 1 && value <= 100
                ? value
                : throw new ArgumentOutOfRangeException(nameof(value), "Batch size must be between 1 and 100.");
        }

        /// <summary>Maximum queued plus in-flight events retained in memory.</summary>
        public int MaxBufferedEvents
        {
            get => maxBufferedEvents;
            set => maxBufferedEvents = value >= 1
                ? value
                : throw new ArgumentOutOfRangeException(nameof(value));
        }

        /// <summary>Retries after the first send attempt.</summary>
        public int MaxRetries
        {
            get => maxRetries;
            set => maxRetries = value >= 0
                ? value
                : throw new ArgumentOutOfRangeException(nameof(value));
        }

        /// <summary>Collection window before a newly started drain sends its first batch.</summary>
        public TimeSpan FlushInterval
        {
            get => flushInterval;
            set => flushInterval = value >= TimeSpan.Zero
                ? value
                : throw new ArgumentOutOfRangeException(nameof(value));
        }

        public TimeSpan InitialRetryDelay
        {
            get => initialRetryDelay;
            set => initialRetryDelay = value > TimeSpan.Zero
                ? value
                : throw new ArgumentOutOfRangeException(nameof(value));
        }

        public TimeSpan MaxRetryDelay
        {
            get => maxRetryDelay;
            set => maxRetryDelay = value > TimeSpan.Zero
                ? value
                : throw new ArgumentOutOfRangeException(nameof(value));
        }

        /// <summary>
        /// The consent mode the batcher starts in. Defaults to
        /// <see cref="TelemetryConsent.Disabled"/>, which queues and sends nothing. Change it
        /// later with <see cref="AnalyticsBatcher.SetConsent"/>.
        /// </summary>
        public TelemetryConsent Consent { get; set; } = TelemetryConsent.Disabled;

        internal void Validate()
        {
            if (MaxBufferedEvents < BatchSize)
                throw new ArgumentException("MaxBufferedEvents must be at least BatchSize.");
            if (MaxRetryDelay < InitialRetryDelay)
                throw new ArgumentException("MaxRetryDelay must be at least InitialRetryDelay.");
        }
    }

    public enum AnalyticsDiagnosticKind
    {
        QueueFull,
        RetryScheduled,
        BatchDropped,
        EventRejected,
    }

    /// <summary>A non-fatal observation from the background analytics pipeline.</summary>
    public sealed class AnalyticsDiagnostic
    {
        internal AnalyticsDiagnostic(
            AnalyticsDiagnosticKind kind,
            IReadOnlyList<string> eventIds,
            int attempt = 0,
            TimeSpan? delay = null,
            Exception? exception = null,
            string? reason = null)
        {
            Kind = kind;
            EventIds = eventIds;
            Attempt = attempt;
            Delay = delay;
            Exception = exception;
            Reason = reason;
        }

        public AnalyticsDiagnosticKind Kind { get; }
        public IReadOnlyList<string> EventIds { get; }
        public int Attempt { get; }
        public TimeSpan? Delay { get; }
        public Exception? Exception { get; }
        public string? Reason { get; }
    }

    /// <summary>
    /// Unity-safe analytics queue over the shared .NET REST client. Enqueue is bounded and
    /// synchronous; the host scheduler drives HTTP, retries, and diagnostics asynchronously.
    /// </summary>
    /// <remarks>
    /// Nothing is queued or sent until the host sets a <see cref="TelemetryConsent"/> mode
    /// other than <see cref="TelemetryConsent.Disabled"/>, the default. Under
    /// <see cref="TelemetryConsent.Essential"/> the batcher sends no analytics session id and
    /// must not attribute a batch to a player, but the REST client's transport, not the
    /// batcher, decides whether a bearer is attached. An event accepted under Essential keeps
    /// the anonymous client even if consent is raised before the batch is taken. Any other
    /// event uses the signed-in <c>api</c> while consent is Extended, and the anonymous client
    /// if consent is lowered before the batch is taken. A batch contains only events that share
    /// a sender, and that choice holds across its retries. Without an
    /// <c>anonymousApi</c> the batcher cannot send an Essential batch safely, so Essential then
    /// queues and sends nothing, like Disabled.
    /// </remarks>
    public sealed class AnalyticsBatcher : IDisposable
    {
        private readonly object gate = new object();
        private readonly Queue<QueuedEvent> queue = new Queue<QueuedEvent>();
        private readonly Func<IngestAnalyticsRequest, CancellationToken, Task<IngestAnalyticsResponse?>> send;
        // Sends batches taken under Essential; null when the host supplied no anonymous client.
        private readonly Func<IngestAnalyticsRequest, CancellationToken, Task<IngestAnalyticsResponse?>>? sendAnonymous;
        private readonly IAnalyticsScheduler scheduler;
        private readonly Func<string> nextEventId;
        private readonly Func<DateTimeOffset> utcNow;
        private readonly AnalyticsContext context;
        private readonly AnalyticsBatcherOptions options;
        private readonly string analyticsSessionId;
        private readonly CancellationTokenSource stopped = new CancellationTokenSource();
        private TelemetryConsent consent;
        // Moves on every lowering of the consent mode, so a batch taken from the queue
        // before the change is dropped rather than sent or retried.
        private long consentEpoch;
        // Moves when the host ends the sign-in that produced signed-in batches.
        private long signedInEpoch;
        private TaskCompletionSource<bool> idle = CompletedSignal();
        private bool pumping;
        private bool disposed;
        private int bufferedEvents;
        private long droppedEvents;
        private long retryCount;

        /// <param name="api">Sends batches taken under Extended; may attach the player's bearer.</param>
        /// <param name="context">The runtime context every batch carries.</param>
        /// <param name="options">Bounds, retry policy and starting consent.</param>
        /// <param name="analyticsSessionId">The Extended analytics session id; generated when null.</param>
        /// <param name="scheduler">Runs the drain; the built-in task scheduler when null.</param>
        /// <param name="anonymousApi">
        /// Sends batches taken under Essential. Its transport must attach no player credential.
        /// When null, Essential queues and sends nothing. It may be the same client as
        /// <paramref name="api"/> only when that client never attaches a bearer.
        /// </param>
        public AnalyticsBatcher(
            RestApi api,
            AnalyticsContext context,
            AnalyticsBatcherOptions? options = null,
            string? analyticsSessionId = null,
            IAnalyticsScheduler? scheduler = null,
            RestApi? anonymousApi = null)
            : this(
                (request, cancellationToken) => api.PostSdkAnalyticsEventsAsync(request, cancellationToken),
                anonymousApi is null
                    ? null
                    : (request, cancellationToken) => anonymousApi.PostSdkAnalyticsEventsAsync(request, cancellationToken),
                context,
                options,
                analyticsSessionId,
                scheduler ?? new TaskAnalyticsScheduler(),
                () => Guid.NewGuid().ToString("D"),
                () => DateTimeOffset.UtcNow)
        {
            if (api is null) throw new ArgumentNullException(nameof(api));
        }

        internal AnalyticsBatcher(
            Func<IngestAnalyticsRequest, CancellationToken, Task<IngestAnalyticsResponse?>> send,
            AnalyticsContext context,
            AnalyticsBatcherOptions? options,
            string? analyticsSessionId,
            Func<TimeSpan, CancellationToken, Task> delay,
            Func<string> nextEventId,
            Func<DateTimeOffset> utcNow,
            Func<IngestAnalyticsRequest, CancellationToken, Task<IngestAnalyticsResponse?>>? sendAnonymous = null)
            : this(
                send,
                sendAnonymous,
                context,
                options,
                analyticsSessionId,
                new TaskAnalyticsScheduler(delay),
                nextEventId,
                utcNow)
        {
        }

        private AnalyticsBatcher(
            Func<IngestAnalyticsRequest, CancellationToken, Task<IngestAnalyticsResponse?>> send,
            Func<IngestAnalyticsRequest, CancellationToken, Task<IngestAnalyticsResponse?>>? sendAnonymous,
            AnalyticsContext context,
            AnalyticsBatcherOptions? options,
            string? analyticsSessionId,
            IAnalyticsScheduler scheduler,
            Func<string> nextEventId,
            Func<DateTimeOffset> utcNow)
        {
            this.send = send ?? throw new ArgumentNullException(nameof(send));
            this.sendAnonymous = sendAnonymous;
            this.context = context ?? throw new ArgumentNullException(nameof(context));
            this.options = options ?? new AnalyticsBatcherOptions();
            this.options.Validate();
            consent = Recognised(this.options.Consent);
            this.analyticsSessionId = string.IsNullOrWhiteSpace(analyticsSessionId)
                ? Guid.NewGuid().ToString("D")
                : analyticsSessionId!;
            this.scheduler = scheduler ?? throw new ArgumentNullException(nameof(scheduler));
            this.nextEventId = nextEventId ?? throw new ArgumentNullException(nameof(nextEventId));
            this.utcNow = utcNow ?? throw new ArgumentNullException(nameof(utcNow));
        }

        /// <summary>
        /// Raised asynchronously, except when the scheduler itself refuses to start. That failure is
        /// delivered inline because the scheduler cannot be trusted to dispatch it.
        /// </summary>
        public event Action<AnalyticsDiagnostic>? Diagnostic;

        public int BufferedEventCount
        {
            get { lock (gate) return bufferedEvents; }
        }

        public long DroppedEventCount => Interlocked.Read(ref droppedEvents);
        public long RetryCount => Interlocked.Read(ref retryCount);

        /// <summary>The consent mode currently in force.</summary>
        public TelemetryConsent Consent
        {
            get { lock (gate) return consent; }
        }

        /// <summary>
        /// Records a new consent mode from the host. It applies to queued events at once:
        /// <see cref="TelemetryConsent.Disabled"/> deletes every unsent event, and
        /// <see cref="TelemetryConsent.Essential"/> deletes every unsent event it does not allow
        /// and removes the analytics session id from the rest. A batch already handed to the
        /// transport cannot be recalled, but it is not retried after a lowering. Raising the mode
        /// never restores a deleted event. Deleted events count as dropped and are reported as
        /// <see cref="AnalyticsDiagnosticKind.BatchDropped"/>. An unrecognised value is treated as
        /// <see cref="TelemetryConsent.Disabled"/>, and so is Essential when the batcher has no
        /// anonymous client.
        /// </summary>
        public void SetConsent(TelemetryConsent mode)
        {
            List<string>? deletedIds = null;
            lock (gate)
            {
                var next = Recognised(mode);
                var lowered = next < consent;
                consent = next;
                if (!lowered) return;
                consentEpoch++;
                if (queue.Count == 0) return;
                deletedIds = new List<string>();
                var kept = new List<QueuedEvent>(queue.Count);
                foreach (var queued in queue)
                {
                    if (!Allows(next, queued.Event.Type))
                    {
                        deletedIds.Add(EventId(queued.Event));
                        continue;
                    }
                    if (next != TelemetryConsent.Extended) queued.Event.AnalyticsSessionId = null;
                    kept.Add(queued);
                }
                queue.Clear();
                foreach (var queued in kept) queue.Enqueue(queued);
                bufferedEvents -= deletedIds.Count;
            }
            if (deletedIds.Count == 0) return;
            Interlocked.Add(ref droppedEvents, deletedIds.Count);
            Publish(new AnalyticsDiagnostic(
                AnalyticsDiagnosticKind.BatchDropped, deletedIds, reason: "telemetry consent withdrawn"));
        }

        /// <summary>
        /// Drops queued events that were not accepted under Essential, and abandons an in-flight
        /// signed-in batch so it is not retried. Call it when the sign-in that produced those
        /// events ends, before another account's bearer can be attached. Essential still allows
        /// a <c>game.launch</c> or <c>sdk.health</c> accepted under Extended to stay queued, but
        /// that event belongs to the signed-in account: keeping it because the current mode would
        /// send it anonymously lets a later raise send it with the next account's bearer. Only
        /// events accepted under Essential stay queued.
        /// </summary>
        public void DropSignedInWork()
        {
            List<string>? droppedIds = null;
            lock (gate)
            {
                signedInEpoch++;
                if (queue.Count == 0) return;
                droppedIds = new List<string>();
                var kept = new List<QueuedEvent>(queue.Count);
                foreach (var queued in queue)
                {
                    // AcceptedAnonymous, not RequiresAnonymous: under Essential the latter is
                    // true for every queued event, including one accepted under Extended.
                    if (queued.AcceptedAnonymous) kept.Add(queued);
                    else droppedIds.Add(EventId(queued.Event));
                }
                queue.Clear();
                foreach (var queued in kept) queue.Enqueue(queued);
                bufferedEvents -= droppedIds.Count;
            }
            if (droppedIds == null || droppedIds.Count == 0) return;
            Interlocked.Add(ref droppedEvents, droppedIds.Count);
            Publish(new AnalyticsDiagnostic(
                AnalyticsDiagnosticKind.BatchDropped, droppedIds, reason: "sign-in ended"));
        }

        /// <summary>
        /// Adds an event without waiting for network I/O. Returns false when the current
        /// <see cref="Consent"/> does not allow the event type (Essential allows none without an
        /// anonymous client), or when the configured memory
        /// bound has been reached. A missing event id and occurredAt are filled once; under
        /// <see cref="TelemetryConsent.Extended"/> a missing analytics session id is filled too,
        /// and under <see cref="TelemetryConsent.Essential"/> the queued copy carries none.
        /// When the scheduler refuses to start a drain, the queue is dropped (reported as
        /// <see cref="AnalyticsDiagnosticKind.BatchDropped"/>), flushes settle, and the error is rethrown.
        /// </summary>
        public bool TryEnqueue(AnalyticsEvent analyticsEvent)
        {
            if (analyticsEvent is null) throw new ArgumentNullException(nameof(analyticsEvent));

            var startPump = false;
            lock (gate)
            {
                ThrowIfDisposed();
                if (!Allows(consent, analyticsEvent.Type)) return false;

                if (string.IsNullOrWhiteSpace(analyticsEvent.EventId)) analyticsEvent.EventId = nextEventId();
                if (consent == TelemetryConsent.Extended && string.IsNullOrWhiteSpace(analyticsEvent.AnalyticsSessionId))
                    analyticsEvent.AnalyticsSessionId = analyticsSessionId;
                if (string.IsNullOrWhiteSpace(analyticsEvent.OccurredAt))
                    analyticsEvent.OccurredAt = utcNow().ToUniversalTime().ToString("O");

                if (bufferedEvents >= options.MaxBufferedEvents)
                {
                    Interlocked.Increment(ref droppedEvents);
                    Publish(new AnalyticsDiagnostic(
                        AnalyticsDiagnosticKind.QueueFull,
                        new[] { analyticsEvent.EventId! },
                        reason: "analytics queue is full"));
                    return false;
                }

                var snapshot = Snapshot(analyticsEvent);
                if (consent != TelemetryConsent.Extended) snapshot.AnalyticsSessionId = null;
                queue.Enqueue(new QueuedEvent(snapshot, consent == TelemetryConsent.Essential));
                bufferedEvents++;
                if (!pumping)
                {
                    pumping = true;
                    idle = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                    startPump = true;
                }
            }

            if (startPump) StartPump();
            return true;
        }

        /// <summary>Convenience overload for gameplay call sites.</summary>
        public bool TryEnqueue(
            string type,
            IReadOnlyDictionary<string, object?>? properties = null,
            DateTimeOffset? occurredAt = null)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("An event type is required.", nameof(type));
            Dictionary<string, IHaivenJsonNode>? encoded = null;
            if (properties is not null)
            {
                encoded = properties.ToDictionary(
                    pair => pair.Key,
                    pair => HaivenJson.Parse(HaivenJson.Serialize(pair.Value)));
            }

            return TryEnqueue(new AnalyticsEvent
            {
                Type = type,
                Properties = encoded,
                OccurredAt = occurredAt?.ToUniversalTime().ToString("O"),
            });
        }

        /// <summary>Completes after every event accepted before the queue becomes idle is sent or dropped.</summary>
        public Task FlushAsync()
        {
            lock (gate) return idle.Task;
        }

        public void Dispose()
        {
            List<string>? queuedIds = null;
            lock (gate)
            {
                if (disposed) return;
                disposed = true;
                stopped.Cancel();
                if (queue.Count > 0)
                {
                    queuedIds = queue.Select(queued => EventId(queued.Event)).ToList();
                    bufferedEvents -= queue.Count;
                    queue.Clear();
                    Interlocked.Add(ref droppedEvents, queuedIds.Count);
                }
                if (!pumping) idle.TrySetResult(true);
            }
            if (queuedIds is not null)
                Publish(new AnalyticsDiagnostic(AnalyticsDiagnosticKind.BatchDropped, queuedIds, reason: "batcher disposed"));
        }

        private void StartPump()
        {
            try
            {
                scheduler.Start(PumpAsync);
            }
            catch (Exception error)
            {
                // A host scheduler can refuse work (a destroyed Unity component
                // throws ObjectDisposedException). No pump owns the queue then, so
                // drop what it holds and settle FlushAsync now; leaving pumping set
                // would make every later flush wait out its caller's timeout.
                List<string> queuedIds;
                lock (gate)
                {
                    pumping = false;
                    queuedIds = queue.Select(queued => EventId(queued.Event)).ToList();
                    bufferedEvents -= queue.Count;
                    queue.Clear();
                    idle.TrySetResult(true);
                }
                Interlocked.Add(ref droppedEvents, queuedIds.Count);
                PublishInline(new AnalyticsDiagnostic(
                    AnalyticsDiagnosticKind.BatchDropped,
                    queuedIds,
                    exception: error,
                    reason: "analytics scheduler failed to start"));
                throw;
            }
        }

        private async Task PumpAsync()
        {
            try
            {
                if (options.FlushInterval > TimeSpan.Zero)
                    await scheduler.Delay(options.FlushInterval, stopped.Token);

                while (true)
                {
                    List<AnalyticsEvent> batch;
                    long epoch;
                    long takenSignedInEpoch;
                    bool anonymousBatch;
                    Func<IngestAnalyticsRequest, CancellationToken, Task<IngestAnalyticsResponse?>>? sender;
                    lock (gate)
                    {
                        epoch = consentEpoch;
                        if (queue.Count == 0)
                        {
                            pumping = false;
                            idle.TrySetResult(true);
                            return;
                        }
                        // An event accepted under Essential keeps the anonymous client across a
                        // later raise. The batch keeps that client for every retry.
                        anonymousBatch = RequiresAnonymous(queue.Peek());
                        takenSignedInEpoch = signedInEpoch;
                        sender = anonymousBatch ? sendAnonymous : send;
                        batch = new List<AnalyticsEvent>(Math.Min(options.BatchSize, queue.Count));
                        while (batch.Count < options.BatchSize && queue.Count > 0
                            && RequiresAnonymous(queue.Peek()) == anonymousBatch)
                            batch.Add(queue.Dequeue().Event);
                    }

                    await SendWithRetryAsync(batch, epoch, sender, anonymousBatch, takenSignedInEpoch);
                    lock (gate) bufferedEvents -= batch.Count;
                }
            }
            catch (OperationCanceledException)
            {
                var abandoned = 0;
                lock (gate)
                {
                    pumping = false;
                    // A host scheduler can be destroyed independently of this
                    // batcher (Unity tears components down by object lifetime).
                    // Cancellation must settle FlushAsync even when it did not
                    // originate from Dispose's token.
                    abandoned = bufferedEvents;
                    bufferedEvents = 0;
                    queue.Clear();
                    idle.TrySetResult(true);
                }
                if (abandoned > 0) Interlocked.Add(ref droppedEvents, abandoned);
            }
        }

        private async Task SendWithRetryAsync(
            List<AnalyticsEvent> batch,
            long epoch,
            Func<IngestAnalyticsRequest, CancellationToken, Task<IngestAnalyticsResponse?>>? sender,
            bool anonymousBatch,
            long takenSignedInEpoch)
        {
            var ids = batch.Select(EventId).ToArray();
            if (sender is null)
            {
                // Essential admits nothing without an anonymous client, so this is a guard only.
                Interlocked.Add(ref droppedEvents, batch.Count);
                Publish(new AnalyticsDiagnostic(
                    AnalyticsDiagnosticKind.BatchDropped, ids, reason: "no anonymous client for an Essential batch"));
                return;
            }
            try
            {
                for (var attempt = 0; ; attempt++)
                {
                    if (Abandoned(epoch, anonymousBatch, takenSignedInEpoch, out var abandonReason))
                    {
                        Interlocked.Add(ref droppedEvents, batch.Count);
                        Publish(new AnalyticsDiagnostic(
                            AnalyticsDiagnosticKind.BatchDropped, ids, attempt, reason: abandonReason));
                        return;
                    }

                    try
                    {
                        var response = await sender(
                            new IngestAnalyticsRequest { Context = context, Events = batch },
                            stopped.Token);
                        PublishRejections(response, batch);
                        return;
                    }
                    catch (OperationCanceledException) when (stopped.IsCancellationRequested)
                    {
                        throw;
                    }
                    catch (Exception error)
                    {
                        if (Abandoned(epoch, anonymousBatch, takenSignedInEpoch, out var failedAbandonReason))
                        {
                            Interlocked.Add(ref droppedEvents, batch.Count);
                            Publish(new AnalyticsDiagnostic(
                                AnalyticsDiagnosticKind.BatchDropped,
                                ids,
                                attempt + 1,
                                exception: error,
                                reason: failedAbandonReason));
                            return;
                        }

                        if (attempt >= options.MaxRetries)
                        {
                            Interlocked.Add(ref droppedEvents, batch.Count);
                            Publish(new AnalyticsDiagnostic(
                                AnalyticsDiagnosticKind.BatchDropped,
                                ids,
                                attempt + 1,
                                exception: error,
                                reason: "retry limit reached"));
                            return;
                        }

                        var retryAttempt = attempt + 1;
                        var retryDelay = Backoff(retryAttempt);
                        Interlocked.Increment(ref retryCount);
                        Publish(new AnalyticsDiagnostic(
                            AnalyticsDiagnosticKind.RetryScheduled,
                            ids,
                            retryAttempt,
                            retryDelay,
                            error));
                        await scheduler.Delay(retryDelay, stopped.Token);
                    }
                }
            }
            catch (OperationCanceledException) when (stopped.IsCancellationRequested)
            {
                Interlocked.Add(ref droppedEvents, batch.Count);
                Publish(new AnalyticsDiagnostic(
                    AnalyticsDiagnosticKind.BatchDropped, ids, exception: null, reason: "batcher disposed"));
            }
        }

        private void PublishRejections(IngestAnalyticsResponse? response, IReadOnlyList<AnalyticsEvent> batch)
        {
            if (response?.Rejected is null) return;
            foreach (var rejected in response.Rejected)
            {
                var index = rejected.Index ?? -1;
                var ids = index >= 0 && index < batch.Count
                    ? new[] { EventId(batch[(int)index]) }
                    : Array.Empty<string>();
                Publish(new AnalyticsDiagnostic(
                    AnalyticsDiagnosticKind.EventRejected,
                    ids,
                    reason: rejected.Reason ?? "server rejected analytics event"));
            }
        }

        private TimeSpan Backoff(int retryAttempt)
        {
            var multiplier = Math.Pow(2, retryAttempt - 1);
            var ticks = Math.Min(options.InitialRetryDelay.Ticks * multiplier, options.MaxRetryDelay.Ticks);
            return TimeSpan.FromTicks((long)ticks);
        }

        private void Publish(AnalyticsDiagnostic diagnostic)
        {
            var handlers = Diagnostic;
            if (handlers is null) return;
            scheduler.Post(() => NotifyHandlers(handlers, diagnostic));
        }

        private void PublishInline(AnalyticsDiagnostic diagnostic)
        {
            var handlers = Diagnostic;
            if (handlers is null) return;
            NotifyHandlers(handlers, diagnostic);
        }

        private static void NotifyHandlers(Action<AnalyticsDiagnostic> handlers, AnalyticsDiagnostic diagnostic)
        {
            foreach (Action<AnalyticsDiagnostic> handler in handlers.GetInvocationList())
            {
                try { handler(diagnostic); }
                catch { /* Diagnostics must not stop or delay delivery. */ }
            }
        }

        private static AnalyticsEvent Snapshot(AnalyticsEvent analyticsEvent)
        {
            Dictionary<string, IHaivenJsonNode>? properties = null;
            if (analyticsEvent.Properties is not null)
            {
                properties = analyticsEvent.Properties.ToDictionary(
                    pair => pair.Key,
                    pair => pair.Value);
            }

            return new AnalyticsEvent
            {
                AnalyticsSessionId = analyticsEvent.AnalyticsSessionId,
                EventId = analyticsEvent.EventId,
                OccurredAt = analyticsEvent.OccurredAt,
                Properties = properties,
                Type = analyticsEvent.Type,
            };
        }

        private static string EventId(AnalyticsEvent analyticsEvent) => analyticsEvent.EventId ?? string.Empty;

        private static TelemetryConsent Recognised(TelemetryConsent mode) =>
            mode == TelemetryConsent.Essential || mode == TelemetryConsent.Extended ? mode : TelemetryConsent.Disabled;

        // Essential needs an anonymous client: without one, an Essential batch could carry a bearer.
        private bool Allows(TelemetryConsent mode, string? type) =>
            (mode != TelemetryConsent.Essential || sendAnonymous is not null) && Permits(mode, type);

        /// <summary>
        /// An event accepted under Essential stays anonymous. Every other queued event is
        /// anonymous only while consent is not Extended.
        /// </summary>
        private bool RequiresAnonymous(QueuedEvent queued) =>
            queued.AcceptedAnonymous || consent != TelemetryConsent.Extended;

        private bool Abandoned(long epoch, bool anonymousBatch, long takenSignedInEpoch, out string reason)
        {
            lock (gate)
            {
                if (epoch != consentEpoch)
                {
                    reason = "telemetry consent withdrawn";
                    return true;
                }
                if (!anonymousBatch && takenSignedInEpoch != signedInEpoch)
                {
                    reason = "sign-in ended";
                    return true;
                }
            }
            reason = "";
            return false;
        }

        private sealed class QueuedEvent
        {
            public QueuedEvent(AnalyticsEvent analyticsEvent, bool acceptedAnonymous)
            {
                Event = analyticsEvent;
                AcceptedAnonymous = acceptedAnonymous;
            }

            public AnalyticsEvent Event { get; }
            public bool AcceptedAnonymous { get; }
        }

        // sdk.health and game.launch are the only Essential client events.
        private static bool Permits(TelemetryConsent mode, string? type) =>
            mode == TelemetryConsent.Extended
            || (mode == TelemetryConsent.Essential && (type == "sdk.health" || type == "game.launch"));

        private static TaskCompletionSource<bool> CompletedSignal()
        {
            var signal = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            signal.SetResult(true);
            return signal;
        }

        private void ThrowIfDisposed()
        {
            if (disposed) throw new ObjectDisposedException(nameof(AnalyticsBatcher));
        }

        private sealed class TaskAnalyticsScheduler : IAnalyticsScheduler
        {
            private readonly Func<TimeSpan, CancellationToken, Task> delay;

            public TaskAnalyticsScheduler()
                : this((duration, cancellationToken) => Task.Delay(duration, cancellationToken))
            {
            }

            public TaskAnalyticsScheduler(Func<TimeSpan, CancellationToken, Task> delay)
            {
                this.delay = delay ?? throw new ArgumentNullException(nameof(delay));
            }

            public void Start(Func<Task> operation) => _ = Task.Run(operation);

            public Task Delay(TimeSpan duration, CancellationToken cancellationToken) =>
                delay(duration, cancellationToken);

            public void Post(Action callback) => _ = Task.Run(callback);
        }
    }
}
