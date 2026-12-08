using AmazonEc2.Models;

namespace AmazonEc2.Requests.LocalGatewayRouteTableVirtualInterfaceGroupAssociationApi;

/// <summary>
/// The inputs of the CreateLocalGatewayRouteTableVirtualInterfaceGroupAssociation operation.
/// </summary>
public sealed record CreateLocalGatewayRouteTableVirtualInterfaceGroupAssociationOperationRequest
{
    public required ActionCreateLocalGatewayRouteTableVirtualInterfaceGroupAssociationRequest Body { get; init; }
}
