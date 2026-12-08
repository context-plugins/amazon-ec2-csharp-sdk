using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetRouteServerRoutingDatabase operation.
/// </summary>
public sealed record GetRouteServerRoutingDatabaseOperationRequest
{
    public required ActionGetRouteServerRoutingDatabaseRequest Body { get; init; }
}
