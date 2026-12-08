using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamPoolAllocationApi;

/// <summary>
/// The inputs of the DescribeIpamPoolAllocations operation.
/// </summary>
public sealed record DescribeIpamPoolAllocationsOperationRequest
{
    public required ActionDescribeIpamPoolAllocationsRequest Body { get; init; }
}
