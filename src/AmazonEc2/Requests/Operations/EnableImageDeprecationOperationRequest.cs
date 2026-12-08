using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the EnableImageDeprecation operation.
/// </summary>
public sealed record EnableImageDeprecationOperationRequest
{
    public required ActionEnableImageDeprecationRequest Body { get; init; }
}
