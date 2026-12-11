// HaivenSessionCore.RequestAsync: a realtime request awaited the way a REST
// call is, over a recording socket.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Haiven.Sdk;

static class SessionRequestTests
{
    public static async Task RunAsync(Action<string, bool> check)
    {
        await ResolvesWithTheReply(check);
        await WaitsForTheHandshake(check);
        await RejectsARefusal(check);
        await FollowsTheResendAfterAnExpiry(check);
        await SettlesOnClose(check);
        await SettlesOnDispose(check);
        await Cancels(check);
        await NeverResendsACancelledWrittenRequest(check);
        await NeverWritesARequestCancelledBeforeItsWrite(check);
        await ChannelTimeoutNeverResends(check);
        await SettlesWhenASubscriberThrows(check);
        await SettlesWhenASubscriberClosesOnTheReply(check);
    }

    private static (RecordingSocket socket, HaivenSessionCore session) Authenticated()
    {
        var socket = new RecordingSocket();
        var next = 0;
        var session = new HaivenSessionCore(socket, () => "token", () => "rq-" + ++next);
        session.Opened();
        socket.Receive("""{"type":"auth.success","requestId":"","success":true}""");
        return (socket, session);
    }

    private static string Field(string json, string name)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.TryGetProperty(name, out var value) ? value.ToString() : "";
    }

    private static string LastId(RecordingSocket socket, string type) =>
        Field(socket.Sent.Last(frame => Field(frame, "type") == type), "requestId");

    private static async Task<Exception?> Failure(Task task)
    {
        try
        {
            await task.ConfigureAwait(false);
            return null;
        }
        catch (Exception error)
        {
            return error;
        }
    }

    private static async Task ResolvesWithTheReply(Action<string, bool> check)
    {
        var (socket, session) = Authenticated();

        var listed = session.RequestAsync(WsTypes.NotificationsList, null, WsApi.DecodeNotificationsListReply);
        var id = LastId(socket, "notifications.list");
        check("RequestAsync sends no payload for a request without one", !socket.Sent.Last().Contains("\"payload\"", StringComparison.Ordinal));
        socket.Receive("""{"type":"notifications.list","requestId":"someone-else","success":true,"payload":[]}""");
        check("another request's reply does not complete it", !listed.IsCompleted);

        socket.Receive("{\"type\":\"notifications.list\",\"requestId\":\"" + id + "\",\"success\":true,\"payload\":[]}");
        var list = await listed;
        check("RequestAsync completes with the decoded reply payload", list != null && list.Count == 0);

        var read = session.RequestAsync(WsTypes.NotificationsRead, new Dictionary<string, object?> { ["kind"] = "chat" });
        var readSent = socket.Sent.Last();
        check("RequestAsync sends the payload", readSent.Contains("\"kind\":\"chat\"", StringComparison.Ordinal));
        socket.Receive("{\"type\":\"notifications.read\",\"requestId\":\"" + Field(readSent, "requestId") + "\",\"success\":true}");
        var frame = await read;
        check("a reply without a payload completes with its frame", frame.Success == true && frame.Payload is null);
    }

    private static async Task WaitsForTheHandshake(Action<string, bool> check)
    {
        var socket = new RecordingSocket();
        var session = new HaivenSessionCore(socket, () => "token", () => "rq-1");

        var pinged = session.RequestAsync("ping");
        check("RequestAsync writes nothing before the socket opens", socket.Sent.Count == 0);
        session.Opened();
        socket.Receive("""{"type":"auth.success","requestId":"","success":true}""");
        check("the queued request follows the handshake", socket.Sent.Count == 2 && Field(socket.Sent[1], "type") == "ping");
        socket.Receive("""{"type":"pong","requestId":"rq-1","success":true}""");
        check("pong completes ping", (await pinged).Type == "pong");
    }

    private static async Task RejectsARefusal(Action<string, bool> check)
    {
        var (socket, session) = Authenticated();

        var send = session.RequestAsync(WsTypes.ChatSend, new Dictionary<string, object?> { ["channelId"] = "c1", ["content"] = "hi" });
        var id = LastId(socket, "chat.send");
        socket.Receive("{\"type\":\"chat.send\",\"requestId\":\"" + id + "\",\"success\":false,\"error\":\"not_channel_member\"}");
        var refused = await Failure(send) as HaivenWsRequestException;
        check("a refusal faults with HaivenWsRequestException", refused != null);
        check("with the request type and id", refused?.RequestType == "chat.send" && refused.RequestId == id);
        check("with the code, recognised", refused?.Code == "not_channel_member" && refused.IsCodeRecognised);
        check("with guidance", refused != null && refused.Guidance.NextStep.Length > 0);
        check("with the frame", refused?.Frame.Success == false);
        check("TryDescribe names the code",
            refused != null && ErrorGuidance.TryDescribe(refused, out var line) && line.StartsWith("haiven[not_channel_member]: ", StringComparison.Ordinal));

        var later = session.RequestAsync(WsTypes.NotificationsList);
        socket.Receive("{\"type\":\"notifications.list\",\"requestId\":\"" + LastId(socket, "notifications.list") + "\",\"success\":false,\"error\":\"minted_later\"}");
        var unknown = await Failure(later) as HaivenWsRequestException;
        check("a code minted later is kept, unrecognised", unknown?.Code == "minted_later" && !unknown.IsCodeRecognised);
    }

    private static async Task FollowsTheResendAfterAnExpiry(Action<string, bool> check)
    {
        var (socket, session) = Authenticated();

        var listed = session.RequestAsync(WsTypes.NotificationsList);
        var id = LastId(socket, "notifications.list");
        socket.Receive("{\"type\":\"auth.expired\",\"requestId\":\"" + id + "\",\"success\":false,\"error\":\"expired_token\"}");
        check("a correlated expiry does not fault the request", !listed.IsCompleted);
        socket.Receive("{\"type\":\"auth.success\",\"requestId\":\"" + LastId(socket, "auth") + "\",\"success\":true}");
        check("the refused request is resent under its id",
            socket.Sent.Count(frame => Field(frame, "type") == "notifications.list" && Field(frame, "requestId") == id) == 2);
        socket.Receive("{\"type\":\"notifications.list\",\"requestId\":\"" + id + "\",\"success\":true,\"payload\":[]}");
        check("the resent request's reply completes it", (await listed).Success == true);
    }

    private static async Task SettlesOnClose(Action<string, bool> check)
    {
        var (socket, session) = Authenticated();

        var first = session.RequestAsync(WsTypes.NotificationsList);
        var second = session.RequestAsync("ping");
        socket.Finish(1008, "credential_revoked");
        foreach (var task in new[] { first, second })
        {
            var closed = await Failure(task) as HaivenWsRequestClosedException;
            check("a close faults every waiting request", closed != null);
            check("with how the socket closed", closed?.CloseKind == HaivenSessionCloseKind.CredentialRevoked && closed.CloseGuidance != null);
        }

        var before = socket.Sent.Count;
        var late = await Failure(session.RequestAsync("ping")) as HaivenWsRequestClosedException;
        check("a closed session faults at once", late != null && late.RequestId == "");
        check("and sends nothing", socket.Sent.Count == before);
    }

    private static async Task SettlesOnDispose(Action<string, bool> check)
    {
        var (_, session) = Authenticated();

        var waiting = session.RequestAsync("ping");
        session.Dispose();
        var closed = await Failure(waiting) as HaivenWsRequestClosedException;
        check("disposing faults a waiting request", closed != null && closed.CloseKind is null);
        check("and a request after it", await Failure(session.RequestAsync("ping")) is HaivenWsRequestClosedException);
    }

    private static async Task Cancels(Action<string, bool> check)
    {
        var (socket, session) = Authenticated();

        using var source = new CancellationTokenSource();
        var listed = session.RequestAsync(WsTypes.NotificationsList, null, source.Token);
        var id = LastId(socket, "notifications.list");
        source.Cancel();
        check("cancelling cancels the wait", await Failure(listed) is OperationCanceledException && listed.IsCanceled);
        socket.Receive("{\"type\":\"notifications.list\",\"requestId\":\"" + id + "\",\"success\":true,\"payload\":[]}");

        var before = socket.Sent.Count;
        var already = session.RequestAsync("ping", null, new CancellationToken(true));
        check("an already-cancelled token sends nothing", already.IsCanceled && socket.Sent.Count == before);

        // Cancelled while the session is not usable yet: the queued frame is dropped.
        var pendingSocket = new RecordingSocket();
        var pendingIds = 0;
        var pendingSession = new HaivenSessionCore(pendingSocket, () => "token", () => "pending-" + ++pendingIds);
        using var pendingSource = new CancellationTokenSource();
        var dropped = pendingSession.RequestAsync(WsTypes.NotificationsList, null, pendingSource.Token);
        var kept = pendingSession.RequestAsync("ping");
        pendingSource.Cancel();
        check("a request cancelled before the handshake is cancelled", await Failure(dropped) is OperationCanceledException);
        pendingSession.Opened();
        pendingSocket.Receive("""{"type":"auth.success","requestId":"","success":true}""");
        check("and its queued frame is never sent",
            pendingSocket.Sent.Count == 2 && Field(pendingSocket.Sent[0], "type") == "auth" && Field(pendingSocket.Sent[1], "type") == "ping");
        pendingSocket.Receive("{\"type\":\"pong\",\"requestId\":\"" + Field(pendingSocket.Sent[1], "requestId") + "\",\"success\":true}");
        check("while the other queued request still completes", (await kept).Type == "pong");
    }

    private static int CountSent(RecordingSocket socket, string type) =>
        socket.Sent.Count(frame => Field(frame, "type") == type);

    // A written request whose wait was cancelled is not resent by recovery:
    // neither for a correlated auth.expired nor for a loss report naming it.
    private static async Task NeverResendsACancelledWrittenRequest(Action<string, bool> check)
    {
        var (socket, session) = Authenticated();

        using (var source = new CancellationTokenSource())
        {
            var refused = session.RequestAsync(WsTypes.ChatSend, new Dictionary<string, object?> { ["channelId"] = "c1", ["content"] = "hi" }, source.Token);
            var refusedId = LastId(socket, "chat.send");
            source.Cancel();
            check("the written request is cancelled", await Failure(refused) is OperationCanceledException);
            socket.Receive("{\"type\":\"auth.expired\",\"requestId\":\"" + refusedId + "\",\"success\":false,\"error\":\"expired_token\"}");
            socket.Receive("{\"type\":\"auth.success\",\"requestId\":\"" + LastId(socket, "auth") + "\",\"success\":true}");
            check("a correlated expiry does not resend a cancelled request", CountSent(socket, "chat.send") == 1);
        }

        using (var source = new CancellationTokenSource())
        {
            var dropped = session.RequestAsync(WsTypes.NotificationsList, null, source.Token);
            var droppedId = LastId(socket, "notifications.list");
            var kept = session.RequestAsync("ping");
            source.Cancel();
            check("the second written request is cancelled", await Failure(dropped) is OperationCanceledException);
            socket.Receive("{\"type\":\"auth.expired.dropped\",\"requestId\":\"\",\"success\":true,\"payload\":{\"count\":2,\"types\":[],\"requestIds\":[\"" + droppedId + "\"],\"truncated\":true}}");
            check("a loss report naming it does not resend it", CountSent(socket, "notifications.list") == 1);
            check("the request still waiting is resent", CountSent(socket, "ping") == 2);
            socket.Receive("{\"type\":\"pong\",\"requestId\":\"" + LastId(socket, "ping") + "\",\"success\":true}");
            check("and completes", (await kept).Type == "pong");
        }
    }

    private static async Task NeverWritesARequestCancelledBeforeItsWrite(Action<string, bool> check)
    {
        // The cancellation lands between registration and the write, as one on
        // another thread can: here, while the request id is being picked.
        var socket = new RecordingSocket();
        using var source = new CancellationTokenSource();
        var next = 0;
        var cancelOnNext = false;
        var session = new HaivenSessionCore(socket, () => "token", () =>
        {
            if (cancelOnNext) source.Cancel();
            return "rq-" + ++next;
        });
        session.Opened();
        socket.Receive("""{"type":"auth.success","requestId":"","success":true}""");
        var before = socket.Sent.Count;

        cancelOnNext = true;
        var request = session.RequestAsync(WsTypes.NotificationsList, null, source.Token);
        cancelOnNext = false;
        check("a request cancelled before its write is cancelled", await Failure(request) is OperationCanceledException);
        check("and its frame is never written", socket.Sent.Count == before);
    }

    private static async Task ChannelTimeoutNeverResends(Action<string, bool> check)
    {
        var (socket, session) = Authenticated();
        using var channel = new HaivenSessionChannel(session);

        var timedOut = channel.RequestAsync("session.resume", null, TimeSpan.FromMilliseconds(1));
        var timedOutId = LastId(socket, "session.resume");
        check("a channel request with no reply times out", await Failure(timedOut) is TimeoutException);
        var kept = session.RequestAsync("ping");
        socket.Receive("{\"type\":\"auth.expired.dropped\",\"requestId\":\"\",\"success\":true,\"payload\":{\"count\":2,\"types\":[],\"requestIds\":[\"" + timedOutId + "\"],\"truncated\":true}}");
        check("a loss report naming a timed-out channel request does not resend it", CountSent(socket, "session.resume") == 1);
        check("the request still waiting is resent", CountSent(socket, "ping") == 2);
        socket.Receive("{\"type\":\"pong\",\"requestId\":\"" + LastId(socket, "ping") + "\",\"success\":true}");
        check("and completes", (await kept).Type == "pong");
    }

    private static async Task SettlesWhenASubscriberClosesOnTheReply(Action<string, bool> check)
    {
        var (socket, session) = Authenticated();
        session.FrameReceived += received =>
        {
            if (received.Frame.Type != "notifications.list") return;
            session.Close();
            socket.Finish(1000, "");
        };

        var listed = session.RequestAsync(WsTypes.NotificationsList);
        socket.Receive("{\"type\":\"notifications.list\",\"requestId\":\"" + LastId(socket, "notifications.list") + "\",\"success\":true,\"payload\":[]}");
        check("a FrameReceived subscriber that closes on the reply leaves it answered",
            session.State == HaivenSessionState.Closed && (await Failure(listed)) is null && listed.Result.Success == true);

        var (refusingSocket, refusing) = Authenticated();
        refusing.ReplyReceived += received =>
        {
            if (received.Frame.Type != "chat.send") return;
            refusing.Close();
            refusingSocket.Finish(1000, "");
        };
        var send = refusing.RequestAsync(WsTypes.ChatSend, new Dictionary<string, object?> { ["channelId"] = "c1", ["content"] = "hi" });
        refusingSocket.Receive("{\"type\":\"chat.send\",\"requestId\":\"" + LastId(refusingSocket, "chat.send") + "\",\"success\":false,\"error\":\"not_channel_member\"}");
        check("a ReplyReceived subscriber that closes on a refusal leaves the refusal",
            await Failure(send) is HaivenWsRequestException { Code: "not_channel_member" });
    }

    private static async Task SettlesWhenASubscriberThrows(Action<string, bool> check)
    {
        var (socket, session) = Authenticated();
        session.ReplyReceived += _ => throw new InvalidOperationException("subscriber failed");

        var pinged = session.RequestAsync("ping");
        try
        {
            socket.Receive("{\"type\":\"pong\",\"requestId\":\"" + LastId(socket, "ping") + "\",\"success\":true}");
        }
        catch (InvalidOperationException)
        {
            // The subscriber's own failure reaches the socket; the request is still answered.
        }

        check("a throwing reply subscriber does not strand the request", (await pinged).Type == "pong");
    }
}
