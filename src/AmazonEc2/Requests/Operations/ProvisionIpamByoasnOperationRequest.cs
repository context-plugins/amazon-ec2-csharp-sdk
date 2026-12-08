using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ProvisionIpamByoasn operation.
/// </summary>
public sealed record ProvisionIpamByoasnOperationRequest
{
    public required ActionProvisionIpamByoasnRequest Body { get; init; }
}
