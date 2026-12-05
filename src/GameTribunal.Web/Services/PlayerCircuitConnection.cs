using Microsoft.AspNetCore.Components.Server.Circuits;

namespace GameTribunal.Web.Services;

/// <summary>
/// Tracks the browser's connection separately from the retained Blazor circuit and its server-side hub client.
/// </summary>
internal sealed class PlayerCircuitConnection : CircuitHandler
{
    private volatile bool _isConnected;

    /// <summary>Whether the circuit currently has a browser connection.</summary>
    public bool IsConnected => _isConnected;

    public override Task OnConnectionUpAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        _isConnected = true;
        return Task.CompletedTask;
    }

    public override Task OnConnectionDownAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        _isConnected = false;
        return Task.CompletedTask;
    }
}
