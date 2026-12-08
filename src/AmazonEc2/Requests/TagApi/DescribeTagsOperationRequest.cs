using AmazonEc2.Models;

namespace AmazonEc2.Requests.TagApi;

/// <summary>
/// The inputs of the DescribeTags operation.
/// </summary>
public sealed record DescribeTagsOperationRequest
{
    public required ActionDescribeTagsRequest Body { get; init; }
}
