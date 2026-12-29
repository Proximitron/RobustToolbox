using System.Collections.Generic;
using Robust.Shared.Network;
using Robust.Shared.Network.Messages;
using Robust.Shared.Timing;

// ReSharper disable once CheckNamespace
namespace Robust.Server.GameObjects;

public sealed partial class ServerEntityManager
{
    private const float MaxEntityMessageFutureSeconds = 2f;
    private const int MaxQueuedEntityMessagesPerChannel = 1024;

    private readonly Dictionary<INetChannel, int> _queuedEntityMessages = new();

    /// <summary>
    /// The source tick is client controlled, a far future tick would keep the message queued forever
    /// and hold back every later sequenced message of that client.
    /// </summary>
    private GameTick ClampEntityMessageTick(GameTick tick)
    {
        var maxTick = _gameTiming.CurTick + (uint) (_gameTiming.TickRate * MaxEntityMessageFutureSeconds);
        return tick > maxTick ? maxTick : tick;
    }

    /// <summary>
    /// Counts a message that is about to be queued. Disconnects the channel if it has too many queued messages.
    /// </summary>
    private bool TryReserveEntityMessageSlot(INetChannel channel)
    {
        var queued = _queuedEntityMessages.GetValueOrDefault(channel) + 1;
        if (queued > MaxQueuedEntityMessagesPerChannel)
        {
            _netEntSawmill.Warning($"Too many queued MsgEntity from {channel.UserName}, disconnecting");
            channel.Disconnect("Too many queued entity messages");
            return false;
        }

        _queuedEntityMessages[channel] = queued;
        return true;
    }

    private void DequeuedEntityNetworkMessage(MsgEntity message)
    {
        var channel = message.MsgChannel;
        if (!_queuedEntityMessages.TryGetValue(channel, out var queued))
            return;

        if (queued <= 1 || !channel.IsConnected)
            _queuedEntityMessages.Remove(channel);
        else
            _queuedEntityMessages[channel] = queued - 1;
    }
}
