using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeSpotPriceHistory operation.
/// </summary>
public sealed record DescribeSpotPriceHistoryOperationRequest
{
    public required ActionDescribeSpotPriceHistoryRequest Body { get; init; }
}
