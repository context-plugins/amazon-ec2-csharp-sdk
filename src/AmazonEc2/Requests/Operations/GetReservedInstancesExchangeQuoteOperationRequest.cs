using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetReservedInstancesExchangeQuote operation.
/// </summary>
public sealed record GetReservedInstancesExchangeQuoteOperationRequest
{
    public required ActionGetReservedInstancesExchangeQuoteRequest Body { get; init; }
}
