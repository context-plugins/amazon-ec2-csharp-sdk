using AmazonEc2.Models;

namespace AmazonEc2.Requests.ClientVpnRouteApi;

/// <summary>
/// The inputs of the CreateClientVpnRoute operation.
/// </summary>
public sealed record CreateClientVpnRouteOperationRequest
{
    public required ActionCreateClientVpnRouteRequest Body { get; init; }
}
