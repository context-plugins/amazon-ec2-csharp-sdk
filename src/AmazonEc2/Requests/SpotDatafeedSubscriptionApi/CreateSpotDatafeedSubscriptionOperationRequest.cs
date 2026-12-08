using AmazonEc2.Models;

namespace AmazonEc2.Requests.SpotDatafeedSubscriptionApi;

/// <summary>
/// The inputs of the CreateSpotDatafeedSubscription operation.
/// </summary>
public sealed record CreateSpotDatafeedSubscriptionOperationRequest
{
    public required ActionCreateSpotDatafeedSubscriptionRequest Body { get; init; }
}
