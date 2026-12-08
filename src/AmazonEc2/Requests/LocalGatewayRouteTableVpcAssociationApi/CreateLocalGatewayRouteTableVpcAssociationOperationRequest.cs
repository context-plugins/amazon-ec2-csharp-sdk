using AmazonEc2.Models;

namespace AmazonEc2.Requests.LocalGatewayRouteTableVpcAssociationApi;

/// <summary>
/// The inputs of the CreateLocalGatewayRouteTableVpcAssociation operation.
/// </summary>
public sealed record CreateLocalGatewayRouteTableVpcAssociationOperationRequest
{
    public required ActionCreateLocalGatewayRouteTableVpcAssociationRequest Body { get; init; }
}
