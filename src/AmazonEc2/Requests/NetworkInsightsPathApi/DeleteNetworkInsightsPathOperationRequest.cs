using AmazonEc2.Models;

namespace AmazonEc2.Requests.NetworkInsightsPathApi;

/// <summary>
/// The inputs of the DeleteNetworkInsightsPath operation.
/// </summary>
public sealed record DeleteNetworkInsightsPathOperationRequest
{
    public required ActionDeleteNetworkInsightsPathRequest Body { get; init; }
}
