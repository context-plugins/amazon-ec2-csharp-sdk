using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetIpamPrefixListResolverRules operation.
/// </summary>
public sealed record GetIpamPrefixListResolverRulesOperationRequest
{
    public required ActionGetIpamPrefixListResolverRulesRequest Body { get; init; }
}
