using AmazonEc2.Models;

namespace AmazonEc2.Requests.RouteTableApi;

/// <summary>
/// The inputs of the AssociateRouteTable operation.
/// </summary>
public sealed record AssociateRouteTableOperationRequest
{
    public required ActionAssociateRouteTableRequest Body { get; init; }
}
