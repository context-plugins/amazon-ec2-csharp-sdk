using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeHostReservations operation.
/// </summary>
public sealed record DescribeHostReservationsOperationRequest
{
    public required ActionDescribeHostReservationsRequest Body { get; init; }
}
