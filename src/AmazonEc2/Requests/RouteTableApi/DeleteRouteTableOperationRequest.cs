using AmazonEc2.Models;

namespace AmazonEc2.Requests.RouteTableApi;

/// <summary>
/// The inputs of the DeleteRouteTable operation.
/// </summary>
public sealed record DeleteRouteTableOperationRequest
{
    public required ActionDeleteRouteTableRequest Body { get; init; }
}
