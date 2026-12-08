using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the CreateVpnConnectionRoute operation.
/// </summary>
public sealed record CreateVpnConnectionRouteOperationRequest
{
    public required ActionCreateVpnConnectionRouteRequest Body { get; init; }
}
