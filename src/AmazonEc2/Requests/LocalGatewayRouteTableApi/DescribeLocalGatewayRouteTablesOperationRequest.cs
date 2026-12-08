using AmazonEc2.Models;

namespace AmazonEc2.Requests.LocalGatewayRouteTableApi;

/// <summary>
/// The inputs of the DescribeLocalGatewayRouteTables operation.
/// </summary>
public sealed record DescribeLocalGatewayRouteTablesOperationRequest
{
    public required ActionDescribeLocalGatewayRouteTablesRequest Body { get; init; }
}
