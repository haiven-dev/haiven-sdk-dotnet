using System;
using System.Threading;
using System.Threading.Tasks;
using Haiven.Wire;

namespace Haiven.Sdk
{
    /// <summary>
    /// Desktop sign-in in one call. The game passes the sign-in page, the
    /// exchange URL, the integration id, and an <c>http://127.0.0.1</c> or
    /// <c>http://[::1]</c> redirect. A saved credential that is still valid is
    /// returned without opening the browser. Otherwise the SDK binds that
    /// redirect, opens the browser, and returns the exchanged credential.
    /// </summary>
    /// <remarks>
    /// The default token store is a new <see cref="MemoryHandoffTokenStore"/>
    /// for that call, so the next call cannot resume it. Pass the same
    /// <see cref="IHandoffCredentialStore"/> to keep a player signed in.
    /// A custom scheme or HTTPS callback is not this helper: use
    /// <see cref="HandoffCoordinator"/> and the host's deep-link receiver.
    /// Pass <c>replace</c> to clear a still-valid credential and start a fresh
    /// handoff, for a revoke or a refusal. The clear happens before the
    /// callback port is bound, so a busy port does not leave that credential
    /// saved. Call it on the host's main thread when the HTTP transport needs
    /// that thread.
    /// </remarks>
    public static class HandoffSignIn
    {
        public static Task<HandoffCredential> StartAsync(
            Uri entryUri,
            Uri exchangeUri,
            string integrationId,
            Uri redirectUri,
            IHandoffBrowser browser,
            IHandoffHttpTransport http,
            IHandoffDispatcher dispatcher,
            IHandoffTokenStore? tokens = null,
            CancellationToken cancellationToken = default,
            HandoffCredentialEndReason? replace = null) =>
            StartAsync(
                new HandoffOptions(entryUri, exchangeUri, integrationId, redirectUri),
                browser,
                http,
                dispatcher,
                tokens,
                cancellationToken,
                replace: replace);

        public static Task<HandoffCredential> StartAsync(
            HaivenConfig config,
            IHandoffBrowser browser,
            IHandoffHttpTransport http,
            IHandoffDispatcher dispatcher,
            IHandoffTokenStore? tokens = null,
            CancellationToken cancellationToken = default,
            HandoffCredentialEndReason? replace = null)
        {
            if (config is null) throw new ArgumentNullException(nameof(config));
            return StartAsync(
                config.CreateHandoffOptions(),
                browser,
                http,
                dispatcher,
                tokens,
                cancellationToken,
                replace: replace);
        }

        public static async Task<HandoffCredential> StartAsync(
            HandoffOptions options,
            IHandoffBrowser browser,
            IHandoffHttpTransport http,
            IHandoffDispatcher dispatcher,
            IHandoffTokenStore? tokens = null,
            CancellationToken cancellationToken = default,
            IHandoffClock? clock = null,
            HandoffCredentialEndReason? replace = null)
        {
            if (options is null) throw new ArgumentNullException(nameof(options));
            if (browser is null) throw new ArgumentNullException(nameof(browser));
            if (http is null) throw new ArgumentNullException(nameof(http));
            if (dispatcher is null) throw new ArgumentNullException(nameof(dispatcher));
            if (replace.HasValue && !Enum.IsDefined(typeof(HandoffCredentialEndReason), replace.Value))
                throw new ArgumentOutOfRangeException(nameof(replace));

            RequireLoopback(options);
            tokens ??= new MemoryHandoffTokenStore();
            var coordinator = new HandoffCoordinator(
                options,
                browser,
                new MemoryHandoffTransactionStore(),
                tokens,
                http,
                dispatcher,
                clock);

            if (replace.HasValue)
            {
                // Clear before binding. RestartLogin would open the browser in
                // the same step, and a busy port must not leave the ended
                // credential for the next resume.
                tokens.Clear();
                using (var listener = LoopbackHandoffListener.Start(options.RedirectUri))
                {
                    coordinator.BeginLogin();
                    var callback = await listener.ReceiveAsync(cancellationToken);
                    return await coordinator.CompleteAsync(callback, cancellationToken);
                }
            }

            var saved = coordinator.Resume();
            if (saved != null) return saved;

            using (var listener = LoopbackHandoffListener.Start(options.RedirectUri))
                return await coordinator.LoginAsync(listener, cancellationToken);
        }

        /// <summary>
        /// Rejects a redirect this helper cannot serve, before a browser opens.
        /// <c>localhost</c> keeps <see cref="SdkErrorCode.RedirectUriLocalhost"/>.
        /// Anything else is a deep-link callback, not a desktop loopback.
        /// </summary>
        private static void RequireLoopback(HandoffOptions options)
        {
            try
            {
                LoopbackHandoffListener.LoopbackAddress(options.RedirectUri);
            }
            catch (ArgumentException error)
            {
                if (error is ArgumentNullException) throw;
                var localhost = string.Equals(
                    options.RedirectUri.Host, "localhost", StringComparison.OrdinalIgnoreCase);
                var message = localhost
                    ? "A loopback redirect must use 127.0.0.1 or [::1], not localhost."
                    : "Desktop sign-in accepts only an http://127.0.0.1 or http://[::1] redirect. "
                      + "A custom scheme or HTTPS callback uses HandoffCoordinator and the deep-link receiver. "
                      + error.Message;
                throw new HandoffException(
                    message,
                    localhost ? SdkErrorCode.RedirectUriLocalhost : (SdkErrorCode?)null,
                    error,
                    options.Environment);
            }
        }
    }
}
