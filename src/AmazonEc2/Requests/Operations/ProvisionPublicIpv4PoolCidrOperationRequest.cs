using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ProvisionPublicIpv4PoolCidr operation.
/// </summary>
public sealed record ProvisionPublicIpv4PoolCidrOperationRequest
{
    public required ActionProvisionPublicIpv4PoolCidrRequest Body { get; init; }
}
