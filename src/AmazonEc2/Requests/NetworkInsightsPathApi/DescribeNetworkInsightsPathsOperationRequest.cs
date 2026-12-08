using AmazonEc2.Models;

namespace AmazonEc2.Requests.NetworkInsightsPathApi;

/// <summary>
/// The inputs of the DescribeNetworkInsightsPaths operation.
/// </summary>
public sealed record DescribeNetworkInsightsPathsOperationRequest
{
    public required ActionDescribeNetworkInsightsPathsRequest Body { get; init; }
}
