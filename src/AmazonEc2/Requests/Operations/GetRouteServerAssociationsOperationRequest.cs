using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetRouteServerAssociations operation.
/// </summary>
public sealed record GetRouteServerAssociationsOperationRequest
{
    public required ActionGetRouteServerAssociationsRequest Body { get; init; }
}
