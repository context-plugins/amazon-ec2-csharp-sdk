using AmazonEc2.Models;

namespace AmazonEc2.Requests.LocalGatewayRouteTableVirtualInterfaceGroupAssociationApi;

/// <summary>
/// The inputs of the DescribeLocalGatewayRouteTableVirtualInterfaceGroupAssociations operation.
/// </summary>
public sealed record DescribeLocalGatewayRouteTableVirtualInterfaceGroupAssociationsOperationRequest
{
    public required ActionDescribeLocalGatewayRouteTableVirtualInterfaceGroupAssociationsRequest Body { get; init; }
}
