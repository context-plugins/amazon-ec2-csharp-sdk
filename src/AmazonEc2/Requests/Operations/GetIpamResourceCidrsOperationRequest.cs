using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetIpamResourceCidrs operation.
/// </summary>
public sealed record GetIpamResourceCidrsOperationRequest
{
    public required ActionGetIpamResourceCidrsRequest Body { get; init; }
}
