using AmazonEc2.Models;

namespace AmazonEc2.Requests.LocalGatewayRouteTableVpcAssociationApi;

/// <summary>
/// The inputs of the DeleteLocalGatewayRouteTableVpcAssociation operation.
/// </summary>
public sealed record DeleteLocalGatewayRouteTableVpcAssociationOperationRequest
{
    public required ActionDeleteLocalGatewayRouteTableVpcAssociationRequest Body { get; init; }
}
