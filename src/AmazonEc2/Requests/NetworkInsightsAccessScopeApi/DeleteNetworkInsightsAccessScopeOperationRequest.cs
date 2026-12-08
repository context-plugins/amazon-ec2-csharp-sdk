using AmazonEc2.Models;

namespace AmazonEc2.Requests.NetworkInsightsAccessScopeApi;

/// <summary>
/// The inputs of the DeleteNetworkInsightsAccessScope operation.
/// </summary>
public sealed record DeleteNetworkInsightsAccessScopeOperationRequest
{
    public required ActionDeleteNetworkInsightsAccessScopeRequest Body { get; init; }
}
