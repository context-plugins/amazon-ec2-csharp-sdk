using AmazonEc2.Models;

namespace AmazonEc2.Requests.Fleet;

/// <summary>
/// The inputs of the DescribeFleets operation.
/// </summary>
public sealed record DescribeFleetsOperationRequest
{
    public required ActionDescribeFleetsRequest Body { get; init; }
}
