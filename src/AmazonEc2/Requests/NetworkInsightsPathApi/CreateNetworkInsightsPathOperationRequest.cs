using AmazonEc2.Models;

namespace AmazonEc2.Requests.NetworkInsightsPathApi;

/// <summary>
/// The inputs of the CreateNetworkInsightsPath operation.
/// </summary>
public sealed record CreateNetworkInsightsPathOperationRequest
{
    public required ActionCreateNetworkInsightsPathRequest Body { get; init; }
}
