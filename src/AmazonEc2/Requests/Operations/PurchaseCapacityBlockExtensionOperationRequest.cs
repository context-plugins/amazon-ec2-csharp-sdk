using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the PurchaseCapacityBlockExtension operation.
/// </summary>
public sealed record PurchaseCapacityBlockExtensionOperationRequest
{
    public required ActionPurchaseCapacityBlockExtensionRequest Body { get; init; }
}
