using AmazonEc2.Models;

namespace AmazonEc2.Requests.LocalGatewayRouteTableVirtualInterfaceGroupAssociationApi;

/// <summary>
/// The inputs of the DeleteLocalGatewayRouteTableVirtualInterfaceGroupAssociation operation.
/// </summary>
public sealed record DeleteLocalGatewayRouteTableVirtualInterfaceGroupAssociationOperationRequest
{
    public required ActionDeleteLocalGatewayRouteTableVirtualInterfaceGroupAssociationRequest Body { get; init; }
}
