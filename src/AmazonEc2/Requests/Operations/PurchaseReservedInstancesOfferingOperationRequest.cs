using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the PurchaseReservedInstancesOffering operation.
/// </summary>
public sealed record PurchaseReservedInstancesOfferingOperationRequest
{
    public required ActionPurchaseReservedInstancesOfferingRequest Body { get; init; }
}
