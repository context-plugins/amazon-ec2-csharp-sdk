using AmazonEc2.Models;

namespace AmazonEc2.Requests.SecondarySubnetApi;

/// <summary>
/// The inputs of the DescribeSecondarySubnets operation.
/// </summary>
public sealed record DescribeSecondarySubnetsOperationRequest
{
    public required ActionDescribeSecondarySubnetsRequest Body { get; init; }
}
