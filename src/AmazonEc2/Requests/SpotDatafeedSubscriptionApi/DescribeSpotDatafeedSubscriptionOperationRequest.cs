using AmazonEc2.Models;

namespace AmazonEc2.Requests.SpotDatafeedSubscriptionApi;

/// <summary>
/// The inputs of the DescribeSpotDatafeedSubscription operation.
/// </summary>
public sealed record DescribeSpotDatafeedSubscriptionOperationRequest
{
    public required ActionDescribeSpotDatafeedSubscriptionRequest Body { get; init; }
}
