using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the EnableVgwRoutePropagation operation.
/// </summary>
public sealed record EnableVgwRoutePropagationOperationRequest
{
    public required ActionEnableVgwRoutePropagationRequest Body { get; init; }
}
