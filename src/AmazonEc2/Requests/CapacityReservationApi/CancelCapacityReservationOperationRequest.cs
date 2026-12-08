using AmazonEc2.Models;

namespace AmazonEc2.Requests.CapacityReservationApi;

/// <summary>
/// The inputs of the CancelCapacityReservation operation.
/// </summary>
public sealed record CancelCapacityReservationOperationRequest
{
    public required ActionCancelCapacityReservationRequest Body { get; init; }
}
