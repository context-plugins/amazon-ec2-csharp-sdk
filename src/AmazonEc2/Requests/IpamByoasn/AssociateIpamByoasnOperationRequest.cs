using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamByoasn;

/// <summary>
/// The inputs of the AssociateIpamByoasn operation.
/// </summary>
public sealed record AssociateIpamByoasnOperationRequest
{
    public required ActionAssociateIpamByoasnRequest Body { get; init; }
}
