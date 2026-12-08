using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamPrefixListResolverTargetApi;

/// <summary>
/// The inputs of the ModifyIpamPrefixListResolverTarget operation.
/// </summary>
public sealed record ModifyIpamPrefixListResolverTargetOperationRequest
{
    public required ActionModifyIpamPrefixListResolverTargetRequest Body { get; init; }
}
