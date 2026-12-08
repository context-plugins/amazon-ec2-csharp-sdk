using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamByoasn;

/// <summary>
/// The inputs of the DisassociateIpamByoasn operation.
/// </summary>
public sealed record DisassociateIpamByoasnOperationRequest
{
    public required ActionDisassociateIpamByoasnRequest Body { get; init; }
}
