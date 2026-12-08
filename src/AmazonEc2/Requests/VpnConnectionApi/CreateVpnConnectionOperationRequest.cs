using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpnConnectionApi;

/// <summary>
/// The inputs of the CreateVpnConnection operation.
/// </summary>
public sealed record CreateVpnConnectionOperationRequest
{
    public required ActionCreateVpnConnectionRequest Body { get; init; }
}
