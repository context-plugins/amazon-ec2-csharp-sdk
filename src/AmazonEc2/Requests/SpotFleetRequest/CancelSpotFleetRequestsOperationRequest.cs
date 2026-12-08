using AmazonEc2.Models;

namespace AmazonEc2.Requests.SpotFleetRequest;

/// <summary>
/// The inputs of the CancelSpotFleetRequests operation.
/// </summary>
public sealed record CancelSpotFleetRequestsOperationRequest
{
    public required ActionCancelSpotFleetRequestsRequest Body { get; init; }
}
