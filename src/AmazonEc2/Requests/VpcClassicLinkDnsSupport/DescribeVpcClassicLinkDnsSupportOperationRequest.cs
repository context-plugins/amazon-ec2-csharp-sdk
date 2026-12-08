using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcClassicLinkDnsSupport;

/// <summary>
/// The inputs of the DescribeVpcClassicLinkDnsSupport operation.
/// </summary>
public sealed record DescribeVpcClassicLinkDnsSupportOperationRequest
{
    public required ActionDescribeVpcClassicLinkDnsSupportRequest Body { get; init; }
}
