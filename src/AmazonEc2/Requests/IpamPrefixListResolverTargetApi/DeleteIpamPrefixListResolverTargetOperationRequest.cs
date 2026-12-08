using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamPrefixListResolverTargetApi;

/// <summary>
/// The inputs of the DeleteIpamPrefixListResolverTarget operation.
/// </summary>
public sealed record DeleteIpamPrefixListResolverTargetOperationRequest
{
    public required ActionDeleteIpamPrefixListResolverTargetRequest Body { get; init; }
}
