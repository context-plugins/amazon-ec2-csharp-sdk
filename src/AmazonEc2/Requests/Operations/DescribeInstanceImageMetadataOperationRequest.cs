using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeInstanceImageMetadata operation.
/// </summary>
public sealed record DescribeInstanceImageMetadataOperationRequest
{
    public required ActionDescribeInstanceImageMetadataRequest Body { get; init; }
}
