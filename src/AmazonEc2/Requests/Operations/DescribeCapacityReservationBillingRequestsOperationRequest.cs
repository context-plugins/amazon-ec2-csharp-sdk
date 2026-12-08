using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeCapacityReservationBillingRequests operation.
/// </summary>
public sealed record DescribeCapacityReservationBillingRequestsOperationRequest
{
    public required ActionDescribeCapacityReservationBillingRequestsRequest Body { get; init; }
}
