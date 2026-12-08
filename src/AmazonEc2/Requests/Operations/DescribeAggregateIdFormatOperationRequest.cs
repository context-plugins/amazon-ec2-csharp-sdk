using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeAggregateIdFormat operation.
/// </summary>
public sealed record DescribeAggregateIdFormatOperationRequest
{
    public required ActionDescribeAggregateIdFormatRequest Body { get; init; }
}
