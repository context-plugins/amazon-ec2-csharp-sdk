using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the CreateCapacityReservationDateChangeQuote operation.
/// </summary>
public sealed record CreateCapacityReservationDateChangeQuoteOperationRequest
{
    public required ActionCreateCapacityReservationDateChangeQuoteRequest Body { get; init; }
}
