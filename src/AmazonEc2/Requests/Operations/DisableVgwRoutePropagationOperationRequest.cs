using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DisableVgwRoutePropagation operation.
/// </summary>
public sealed record DisableVgwRoutePropagationOperationRequest
{
    public required ActionDisableVgwRoutePropagationRequest Body { get; init; }
}
