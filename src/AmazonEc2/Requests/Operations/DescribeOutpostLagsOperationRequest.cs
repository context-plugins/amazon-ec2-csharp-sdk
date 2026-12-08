using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeOutpostLags operation.
/// </summary>
public sealed record DescribeOutpostLagsOperationRequest
{
    public required ActionDescribeOutpostLagsRequest Body { get; init; }
}
