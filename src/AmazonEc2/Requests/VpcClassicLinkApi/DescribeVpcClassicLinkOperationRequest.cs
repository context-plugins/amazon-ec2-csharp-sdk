using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcClassicLinkApi;

/// <summary>
/// The inputs of the DescribeVpcClassicLink operation.
/// </summary>
public sealed record DescribeVpcClassicLinkOperationRequest
{
    public required ActionDescribeVpcClassicLinkRequest Body { get; init; }
}
