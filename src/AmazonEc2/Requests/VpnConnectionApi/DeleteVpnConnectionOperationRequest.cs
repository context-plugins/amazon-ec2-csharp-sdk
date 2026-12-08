using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpnConnectionApi;

/// <summary>
/// The inputs of the DeleteVpnConnection operation.
/// </summary>
public sealed record DeleteVpnConnectionOperationRequest
{
    public required ActionDeleteVpnConnectionRequest Body { get; init; }
}
