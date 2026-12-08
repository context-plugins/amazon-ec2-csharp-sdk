using AmazonEc2.Models;

namespace AmazonEc2.Requests.CapacityReservationApi;

/// <summary>
/// The inputs of the CreateCapacityReservationBySplitting operation.
/// </summary>
public sealed record CreateCapacityReservationBySplittingOperationRequest
{
    public required ActionCreateCapacityReservationBySplittingRequest Body { get; init; }
}
