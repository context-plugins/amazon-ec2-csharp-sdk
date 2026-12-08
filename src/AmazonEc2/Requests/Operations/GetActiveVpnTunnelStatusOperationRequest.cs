using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetActiveVpnTunnelStatus operation.
/// </summary>
public sealed record GetActiveVpnTunnelStatusOperationRequest
{
    public required ActionGetActiveVpnTunnelStatusRequest Body { get; init; }
}
