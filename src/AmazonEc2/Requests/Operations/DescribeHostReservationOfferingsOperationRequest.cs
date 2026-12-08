using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeHostReservationOfferings operation.
/// </summary>
public sealed record DescribeHostReservationOfferingsOperationRequest
{
    public required ActionDescribeHostReservationOfferingsRequest Body { get; init; }
}
