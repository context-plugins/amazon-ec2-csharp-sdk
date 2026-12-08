using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DisableImageDeprecation operation.
/// </summary>
public sealed record DisableImageDeprecationOperationRequest
{
    public required ActionDisableImageDeprecationRequest Body { get; init; }
}
