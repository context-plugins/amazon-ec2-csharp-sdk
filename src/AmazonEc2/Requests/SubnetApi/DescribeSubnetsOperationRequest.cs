using AmazonEc2.Models;

namespace AmazonEc2.Requests.SubnetApi;

/// <summary>
/// The inputs of the DescribeSubnets operation.
/// </summary>
public sealed record DescribeSubnetsOperationRequest
{
    public required ActionDescribeSubnetsRequest Body { get; init; }
}
