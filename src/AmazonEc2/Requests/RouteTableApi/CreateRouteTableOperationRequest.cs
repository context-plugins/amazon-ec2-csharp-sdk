using AmazonEc2.Models;

namespace AmazonEc2.Requests.RouteTableApi;

/// <summary>
/// The inputs of the CreateRouteTable operation.
/// </summary>
public sealed record CreateRouteTableOperationRequest
{
    public required ActionCreateRouteTableRequest Body { get; init; }
}
