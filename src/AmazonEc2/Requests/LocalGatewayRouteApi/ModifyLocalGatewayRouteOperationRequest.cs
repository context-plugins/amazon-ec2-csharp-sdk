using AmazonEc2.Models;

namespace AmazonEc2.Requests.LocalGatewayRouteApi;

/// <summary>
/// The inputs of the ModifyLocalGatewayRoute operation.
/// </summary>
public sealed record ModifyLocalGatewayRouteOperationRequest
{
    public required ActionModifyLocalGatewayRouteRequest Body { get; init; }
}
