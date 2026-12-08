using AmazonEc2.Models;

namespace AmazonEc2.Requests.LocalGatewayRouteApi;

/// <summary>
/// The inputs of the SearchLocalGatewayRoutes operation.
/// </summary>
public sealed record SearchLocalGatewayRoutesOperationRequest
{
    public required ActionSearchLocalGatewayRoutesRequest Body { get; init; }
}
