using AmazonEc2.Models;

namespace AmazonEc2.Requests.AwsNetworkPerformanceMetricSubscription;

/// <summary>
/// The inputs of the EnableAwsNetworkPerformanceMetricSubscription operation.
/// </summary>
public sealed record EnableAwsNetworkPerformanceMetricSubscriptionOperationRequest
{
    public required ActionEnableAwsNetworkPerformanceMetricSubscriptionRequest Body { get; init; }
}
