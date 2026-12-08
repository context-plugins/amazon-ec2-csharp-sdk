using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ProvisionIpamPoolCidr operation.
/// </summary>
public sealed record ProvisionIpamPoolCidrOperationRequest
{
    public required ActionProvisionIpamPoolCidrRequest Body { get; init; }
}
