using AmazonEc2.Models;

namespace AmazonEc2.Requests.ClientVpnRouteApi;

/// <summary>
/// The inputs of the DeleteClientVpnRoute operation.
/// </summary>
public sealed record DeleteClientVpnRouteOperationRequest
{
    public required ActionDeleteClientVpnRouteRequest Body { get; init; }
}
