using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ReplaceRoute operation.
/// </summary>
public sealed record ReplaceRouteOperationRequest
{
    public required ActionReplaceRouteRequest Body { get; init; }
}
