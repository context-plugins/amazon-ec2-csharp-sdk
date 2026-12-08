using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetIpamPrefixListResolverVersions operation.
/// </summary>
public sealed record GetIpamPrefixListResolverVersionsOperationRequest
{
    public required ActionGetIpamPrefixListResolverVersionsRequest Body { get; init; }
}
