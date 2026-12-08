using AmazonEc2.Models;

namespace AmazonEc2.Requests.AwsNetworkPerformanceMetricSubscription;

/// <summary>
/// The inputs of the DisableAwsNetworkPerformanceMetricSubscription operation.
/// </summary>
public sealed record DisableAwsNetworkPerformanceMetricSubscriptionOperationRequest
{
    public required ActionDisableAwsNetworkPerformanceMetricSubscriptionRequest Body { get; init; }
}
