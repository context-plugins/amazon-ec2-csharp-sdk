using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyVpnTunnelOptions operation.
/// </summary>
public sealed record ModifyVpnTunnelOptionsOperationRequest
{
    public required ActionModifyVpnTunnelOptionsRequest Body { get; init; }
}
