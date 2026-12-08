using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamPoolAllocationApi;

/// <summary>
/// The inputs of the ModifyIpamPoolAllocation operation.
/// </summary>
public sealed record ModifyIpamPoolAllocationOperationRequest
{
    public required ActionModifyIpamPoolAllocationRequest Body { get; init; }
}
