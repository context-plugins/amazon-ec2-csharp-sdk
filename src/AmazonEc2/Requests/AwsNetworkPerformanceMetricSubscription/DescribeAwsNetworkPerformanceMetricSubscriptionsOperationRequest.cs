using AmazonEc2.Models;

namespace AmazonEc2.Requests.AwsNetworkPerformanceMetricSubscription;

/// <summary>
/// The inputs of the DescribeAwsNetworkPerformanceMetricSubscriptions operation.
/// </summary>
public sealed record DescribeAwsNetworkPerformanceMetricSubscriptionsOperationRequest
{
    public required ActionDescribeAwsNetworkPerformanceMetricSubscriptionsRequest Body { get; init; }
}
