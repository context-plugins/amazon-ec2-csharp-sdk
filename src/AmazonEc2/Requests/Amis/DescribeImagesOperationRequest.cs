using AmazonEc2.Models;

namespace AmazonEc2.Requests.Amis;

/// <summary>
/// The inputs of the DescribeImages operation.
/// </summary>
public sealed record DescribeImagesOperationRequest
{
    public required ActionDescribeImagesRequest Body { get; init; }
}
