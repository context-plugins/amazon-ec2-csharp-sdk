using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ReplaceVpnTunnel operation.
/// </summary>
public sealed record ReplaceVpnTunnelOperationRequest
{
    public required ActionReplaceVpnTunnelRequest Body { get; init; }
}
