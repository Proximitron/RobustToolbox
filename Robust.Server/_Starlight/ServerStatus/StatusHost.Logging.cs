using System;
using System.IO;
using System.Net.Sockets;
using SpaceWizards.HttpListener;
using HttpListenerContext = SpaceWizards.HttpListener.HttpListenerContext;

// ReSharper disable once CheckNamespace
namespace Robust.Server.ServerStatus;

internal sealed partial class StatusHost
{
    private static bool IsClientDisconnect(Exception e)
    {
        return e is HttpListenerException
            || e is IOException { InnerException: SocketException or HttpListenerException };
    }

    private void AbortResponse(HttpListenerContext? context)
    {
        try
        {
            context?.Response.Abort();
        }
        catch (Exception e)
        {
            _httpSawmill.Debug($"Failed to abort HTTP response: {e.Message}");
        }
    }
}
