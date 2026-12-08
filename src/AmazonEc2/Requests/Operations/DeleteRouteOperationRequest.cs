using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DeleteRoute operation.
/// </summary>
public sealed record DeleteRouteOperationRequest
{
    public required ActionDeleteRouteRequest Body { get; init; }
}
