using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the CreateCapacityReservationCancellationQuote operation.
/// </summary>
public sealed record CreateCapacityReservationCancellationQuoteOperationRequest
{
    public required ActionCreateCapacityReservationCancellationQuoteRequest Body { get; init; }
}
