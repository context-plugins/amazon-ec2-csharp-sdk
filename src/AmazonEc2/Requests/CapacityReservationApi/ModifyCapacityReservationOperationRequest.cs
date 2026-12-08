using AmazonEc2.Models;

namespace AmazonEc2.Requests.CapacityReservationApi;

/// <summary>
/// The inputs of the ModifyCapacityReservation operation.
/// </summary>
public sealed record ModifyCapacityReservationOperationRequest
{
    public required ActionModifyCapacityReservationRequest Body { get; init; }
}
