using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using Lidgren.Network;

// ReSharper disable once CheckNamespace
namespace Robust.Shared.Network;

public sealed partial class NetManager
{
    private const string AuthTimeoutReason = "Authentication server did not respond in time, please try again.";

    private readonly Dictionary<NetConnection, AuthRequest> _pendingJoins = new();

    private async Task<NetIncomingMessage> AwaitLoginData(
        NetConnection connection,
        HandshakeDeadline deadline,
        string expected)
    {
        try
        {
            return await AwaitData(connection, deadline.Token);
        }
        catch (OperationCanceledException) when (deadline.TimedOut)
        {
            throw new LoginDataTimeoutException(expected);
        }
    }

    private async Task<HasJoinedResponse?> QueryHasJoined(string url)
    {
        using var request = new AuthRequest(_config.GetCVar(CVars.NetHandshakeHasJoinedTimeout));
        return await request.Run(token => _http.Client.GetFromJsonAsync<HasJoinedResponse>(url, token));
    }

    private async Task<HttpResponseMessage> SendJoinRequest(
        NetConnection connection,
        HttpRequestMessage message,
        CancellationToken cancel)
    {
        using var request = new AuthRequest(_config.GetCVar(CVars.NetHandshakeJoinTimeout), cancel);
        _pendingJoins.Add(connection, request);
        try
        {
            return await request.Run(token => _http.Client.SendAsync(message, token));
        }
        finally
        {
            _pendingJoins.Remove(connection);
        }
    }

    private void AbortPendingJoin(NetConnection connection, string reason)
    {
        if (_pendingJoins.Remove(connection, out var request))
            request.Abort(reason);
    }

    private sealed class LoginDataTimeoutException(string expected) : Exception($"Timed out waiting for {expected}")
    {
        public string Expected { get; } = expected;
    }

    internal sealed class AuthRequestTimeoutException(Exception inner) : Exception(AuthTimeoutReason, inner);

    internal sealed class AuthRequest : IDisposable
    {
        private readonly CancellationToken _cancel;
        private readonly CancellationTokenSource _stop;
        private string? _abortReason;

        public AuthRequest(float seconds, CancellationToken cancel = default)
        {
            _cancel = cancel;
            _stop = CancellationTokenSource.CreateLinkedTokenSource(cancel);
            if (seconds > 0)
                _stop.CancelAfter(TimeSpan.FromSeconds(seconds));
        }

        public async Task<T> Run<T>(Func<CancellationToken, Task<T>> send)
        {
            try
            {
                var result = await send(_stop.Token);
                if (_abortReason == null)
                    return result;

                (result as IDisposable)?.Dispose();
            }
            catch (Exception) when (_abortReason != null)
            {
            }
            catch (OperationCanceledException e) when (!_cancel.IsCancellationRequested)
            {
                throw new AuthRequestTimeoutException(e);
            }

            throw new ClientDisconnectedException($"Disconnected: {_abortReason}");
        }

        public void Abort(string reason)
        {
            _abortReason = reason;
            _stop.Cancel();
        }

        public void Dispose()
        {
            _stop.Dispose();
        }
    }
}
