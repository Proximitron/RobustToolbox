using System;
using System.Threading.Tasks;

// ReSharper disable once CheckNamespace
namespace Robust.Shared.Network.Transfer;

internal abstract partial class BaseTransferImpl
{
    private bool _receivingClosed;

    protected abstract partial class ChunkedSendStream
    {
        private void FinishAbandoned()
        {
            if (_disposed || Parent == null!)
                return;

            _disposed = true;
            Task.Run(async () =>
            {
                try
                {
                    await FlushAsync(finish: true).ConfigureAwait(false);
                }
                catch (Exception e)
                {
                    Parent.Sawmill.Debug($"Failed to finish abandoned transfer stream: {e.Message}");
                }
            });
        }
    }
}
