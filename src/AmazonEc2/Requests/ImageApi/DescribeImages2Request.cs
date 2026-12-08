using AmazonEc2.Models;

namespace AmazonEc2.Requests.ImageApi;

/// <summary>
/// The inputs of the DescribeImages2 operation.
/// </summary>
public sealed record DescribeImages2Request
{
    public required ActionDescribeImagesRequest Body { get; init; }
}
