using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DeprovisionPublicIpv4PoolCidr operation.
/// </summary>
public sealed record DeprovisionPublicIpv4PoolCidrOperationRequest
{
    public required ActionDeprovisionPublicIpv4PoolCidrRequest Body { get; init; }
}
