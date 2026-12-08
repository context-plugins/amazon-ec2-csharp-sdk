using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamPrefixListResolverTargetApi;

/// <summary>
/// The inputs of the CreateIpamPrefixListResolverTarget operation.
/// </summary>
public sealed record CreateIpamPrefixListResolverTargetOperationRequest
{
    public required ActionCreateIpamPrefixListResolverTargetRequest Body { get; init; }
}
