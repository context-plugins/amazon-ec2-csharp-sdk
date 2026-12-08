using AmazonEc2.Models;

namespace AmazonEc2.Requests.NetworkInsightsAccessScopeApi;

/// <summary>
/// The inputs of the DescribeNetworkInsightsAccessScopes operation.
/// </summary>
public sealed record DescribeNetworkInsightsAccessScopesOperationRequest
{
    public required ActionDescribeNetworkInsightsAccessScopesRequest Body { get; init; }
}
