using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeNetworkInsightsAnalyses operation.
/// </summary>
public sealed record DescribeNetworkInsightsAnalysesOperationRequest
{
    public required ActionDescribeNetworkInsightsAnalysesRequest Body { get; init; }
}
