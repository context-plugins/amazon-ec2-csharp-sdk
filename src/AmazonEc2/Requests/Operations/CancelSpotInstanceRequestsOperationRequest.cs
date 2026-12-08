using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the CancelSpotInstanceRequests operation.
/// </summary>
public sealed record CancelSpotInstanceRequestsOperationRequest
{
    public required ActionCancelSpotInstanceRequestsRequest Body { get; init; }
}
