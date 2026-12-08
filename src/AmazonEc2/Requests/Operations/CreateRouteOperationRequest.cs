using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the CreateRoute operation.
/// </summary>
public sealed record CreateRouteOperationRequest
{
    public required ActionCreateRouteRequest Body { get; init; }
}
