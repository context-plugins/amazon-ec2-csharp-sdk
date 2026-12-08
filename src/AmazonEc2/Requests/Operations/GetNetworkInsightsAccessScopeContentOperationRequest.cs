using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetNetworkInsightsAccessScopeContent operation.
/// </summary>
public sealed record GetNetworkInsightsAccessScopeContentOperationRequest
{
    public required ActionGetNetworkInsightsAccessScopeContentRequest Body { get; init; }
}
