using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeImageReferences operation.
/// </summary>
public sealed record DescribeImageReferencesOperationRequest
{
    public required ActionDescribeImageReferencesRequest Body { get; init; }
}
