using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamPrefixListResolverApi;

/// <summary>
/// The inputs of the CreateIpamPrefixListResolver operation.
/// </summary>
public sealed record CreateIpamPrefixListResolverOperationRequest
{
    public required ActionCreateIpamPrefixListResolverRequest Body { get; init; }
}
