using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayRouteTableApi;

/// <summary>
/// The inputs of the DescribeTransitGatewayRouteTables operation.
/// </summary>
public sealed record DescribeTransitGatewayRouteTablesOperationRequest
{
    public required ActionDescribeTransitGatewayRouteTablesRequest Body { get; init; }
}
