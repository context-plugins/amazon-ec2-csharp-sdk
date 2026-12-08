using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetVpnTunnelReplacementStatus operation.
/// </summary>
public sealed record GetVpnTunnelReplacementStatusOperationRequest
{
    public required ActionGetVpnTunnelReplacementStatusRequest Body { get; init; }
}
