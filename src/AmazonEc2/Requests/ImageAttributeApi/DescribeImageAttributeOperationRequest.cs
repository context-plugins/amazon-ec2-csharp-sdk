using AmazonEc2.Models;

namespace AmazonEc2.Requests.ImageAttributeApi;

/// <summary>
/// The inputs of the DescribeImageAttribute operation.
/// </summary>
public sealed record DescribeImageAttributeOperationRequest
{
    public required ActionDescribeImageAttributeRequest Body { get; init; }
}
