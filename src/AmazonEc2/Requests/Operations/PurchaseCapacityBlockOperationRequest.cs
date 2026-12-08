using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the PurchaseCapacityBlock operation.
/// </summary>
public sealed record PurchaseCapacityBlockOperationRequest
{
    public required ActionPurchaseCapacityBlockRequest Body { get; init; }
}
