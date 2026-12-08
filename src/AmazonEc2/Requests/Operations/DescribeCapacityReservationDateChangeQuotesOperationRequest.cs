using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeCapacityReservationDateChangeQuotes operation.
/// </summary>
public sealed record DescribeCapacityReservationDateChangeQuotesOperationRequest
{
    public required ActionDescribeCapacityReservationDateChangeQuotesRequest Body { get; init; }
}
