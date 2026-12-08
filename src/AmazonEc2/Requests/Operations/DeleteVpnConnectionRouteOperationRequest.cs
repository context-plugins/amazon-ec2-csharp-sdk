using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DeleteVpnConnectionRoute operation.
/// </summary>
public sealed record DeleteVpnConnectionRouteOperationRequest
{
    public required ActionDeleteVpnConnectionRouteRequest Body { get; init; }
}
