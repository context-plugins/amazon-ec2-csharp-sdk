using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamScopeApi;

/// <summary>
/// The inputs of the DescribeIpamScopes operation.
/// </summary>
public sealed record DescribeIpamScopesOperationRequest
{
    public required ActionDescribeIpamScopesRequest Body { get; init; }
}
