using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamPrefixListResolverApi;

/// <summary>
/// The inputs of the DeleteIpamPrefixListResolver operation.
/// </summary>
public sealed record DeleteIpamPrefixListResolverOperationRequest
{
    public required ActionDeleteIpamPrefixListResolverRequest Body { get; init; }
}
