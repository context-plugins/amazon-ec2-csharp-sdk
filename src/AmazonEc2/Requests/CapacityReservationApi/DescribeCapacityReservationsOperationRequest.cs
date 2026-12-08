using AmazonEc2.Models;

namespace AmazonEc2.Requests.CapacityReservationApi;

/// <summary>
/// The inputs of the DescribeCapacityReservations operation.
/// </summary>
public sealed record DescribeCapacityReservationsOperationRequest
{
    public required ActionDescribeCapacityReservationsRequest Body { get; init; }
}
