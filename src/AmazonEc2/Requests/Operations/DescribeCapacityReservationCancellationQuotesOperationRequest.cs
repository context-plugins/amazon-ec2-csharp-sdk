using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeCapacityReservationCancellationQuotes operation.
/// </summary>
public sealed record DescribeCapacityReservationCancellationQuotesOperationRequest
{
    public required ActionDescribeCapacityReservationCancellationQuotesRequest Body { get; init; }
}
