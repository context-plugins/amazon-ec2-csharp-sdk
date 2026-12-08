using AmazonEc2.Models;

namespace AmazonEc2.Requests.RouteTableApi;

/// <summary>
/// The inputs of the DisassociateRouteTable operation.
/// </summary>
public sealed record DisassociateRouteTableOperationRequest
{
    public required ActionDisassociateRouteTableRequest Body { get; init; }
}
