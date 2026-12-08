using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ReplaceImageInstanceTypeSpecification operation.
/// </summary>
public sealed record ReplaceImageInstanceTypeSpecificationOperationRequest
{
    public required ActionReplaceImageInstanceTypeSpecificationRequest Body { get; init; }
}
