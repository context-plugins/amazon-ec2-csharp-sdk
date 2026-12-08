using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamPrefixListResolverApi;

/// <summary>
/// The inputs of the ModifyIpamPrefixListResolver operation.
/// </summary>
public sealed record ModifyIpamPrefixListResolverOperationRequest
{
    public required ActionModifyIpamPrefixListResolverRequest Body { get; init; }
}
