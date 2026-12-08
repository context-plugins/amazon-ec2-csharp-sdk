using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DeprovisionIpamByoasn operation.
/// </summary>
public sealed record DeprovisionIpamByoasnOperationRequest
{
    public required ActionDeprovisionIpamByoasnRequest Body { get; init; }
}
