using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeVpcBlockPublicAccessOptions operation.
/// </summary>
public sealed record DescribeVpcBlockPublicAccessOptionsOperationRequest
{
    public required ActionDescribeVpcBlockPublicAccessOptionsRequest Body { get; init; }
}
