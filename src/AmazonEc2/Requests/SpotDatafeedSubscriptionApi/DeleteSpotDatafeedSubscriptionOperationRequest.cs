using AmazonEc2.Models;

namespace AmazonEc2.Requests.SpotDatafeedSubscriptionApi;

/// <summary>
/// The inputs of the DeleteSpotDatafeedSubscription operation.
/// </summary>
public sealed record DeleteSpotDatafeedSubscriptionOperationRequest
{
    public required ActionDeleteSpotDatafeedSubscriptionRequest Body { get; init; }
}
