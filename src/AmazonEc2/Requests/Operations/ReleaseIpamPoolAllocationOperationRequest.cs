using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ReleaseIpamPoolAllocation operation.
/// </summary>
public sealed record ReleaseIpamPoolAllocationOperationRequest
{
    public required ActionReleaseIpamPoolAllocationRequest Body { get; init; }
}
