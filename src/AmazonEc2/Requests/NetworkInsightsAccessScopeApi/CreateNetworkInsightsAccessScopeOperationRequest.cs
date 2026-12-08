using AmazonEc2.Models;

namespace AmazonEc2.Requests.NetworkInsightsAccessScopeApi;

/// <summary>
/// The inputs of the CreateNetworkInsightsAccessScope operation.
/// </summary>
public sealed record CreateNetworkInsightsAccessScopeOperationRequest
{
    public required ActionCreateNetworkInsightsAccessScopeRequest Body { get; init; }
}
