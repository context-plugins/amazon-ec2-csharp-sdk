using AmazonEc2.Models;

namespace AmazonEc2.Requests.LocalGatewayRouteTableVpcAssociationApi;

/// <summary>
/// The inputs of the DescribeLocalGatewayRouteTableVpcAssociations operation.
/// </summary>
public sealed record DescribeLocalGatewayRouteTableVpcAssociationsOperationRequest
{
    public required ActionDescribeLocalGatewayRouteTableVpcAssociationsRequest Body { get; init; }
}
