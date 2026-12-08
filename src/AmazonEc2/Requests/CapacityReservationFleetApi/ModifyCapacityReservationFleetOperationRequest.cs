using AmazonEc2.Models;

namespace AmazonEc2.Requests.CapacityReservationFleetApi;

/// <summary>
/// The inputs of the ModifyCapacityReservationFleet operation.
/// </summary>
public sealed record ModifyCapacityReservationFleetOperationRequest
{
    public required ActionModifyCapacityReservationFleetRequest Body { get; init; }
}
