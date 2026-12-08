using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DeprovisionIpamPoolCidr operation.
/// </summary>
public sealed record DeprovisionIpamPoolCidrOperationRequest
{
    public required ActionDeprovisionIpamPoolCidrRequest Body { get; init; }
}
