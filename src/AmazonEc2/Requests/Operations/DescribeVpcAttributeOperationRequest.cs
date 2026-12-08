using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeVpcAttribute operation.
/// </summary>
public sealed record DescribeVpcAttributeOperationRequest
{
    public required ActionDescribeVpcAttributeRequest Body { get; init; }
}
