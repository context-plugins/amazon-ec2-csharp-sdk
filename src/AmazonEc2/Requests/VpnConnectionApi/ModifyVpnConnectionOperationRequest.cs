using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpnConnectionApi;

/// <summary>
/// The inputs of the ModifyVpnConnection operation.
/// </summary>
public sealed record ModifyVpnConnectionOperationRequest
{
    public required ActionModifyVpnConnectionRequest Body { get; init; }
}
