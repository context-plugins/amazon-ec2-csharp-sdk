using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the AcceptReservedInstancesExchangeQuote operation.
/// </summary>
public sealed record AcceptReservedInstancesExchangeQuoteOperationRequest
{
    public required ActionAcceptReservedInstancesExchangeQuoteRequest Body { get; init; }
}
