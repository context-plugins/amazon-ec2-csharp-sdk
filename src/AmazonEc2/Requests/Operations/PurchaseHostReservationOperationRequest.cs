using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the PurchaseHostReservation operation.
/// </summary>
public sealed record PurchaseHostReservationOperationRequest
{
    public required ActionPurchaseHostReservationRequest Body { get; init; }
}
