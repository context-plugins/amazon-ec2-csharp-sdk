using AmazonEc2.Models;

namespace AmazonEc2.Requests.CapacityReservationApi;

/// <summary>
/// The inputs of the CreateCapacityReservation operation.
/// </summary>
public sealed record CreateCapacityReservationOperationRequest
{
    public required ActionCreateCapacityReservationRequest Body { get; init; }
}
