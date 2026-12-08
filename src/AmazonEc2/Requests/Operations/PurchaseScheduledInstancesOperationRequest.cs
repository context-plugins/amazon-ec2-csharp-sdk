using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the PurchaseScheduledInstances operation.
/// </summary>
public sealed record PurchaseScheduledInstancesOperationRequest
{
    public required ActionPurchaseScheduledInstancesRequest Body { get; init; }
}
