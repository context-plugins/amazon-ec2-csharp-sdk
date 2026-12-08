using AmazonEc2.Models;

namespace AmazonEc2.Requests.CoipPoolApi;

/// <summary>
/// The inputs of the DescribeCoipPools operation.
/// </summary>
public sealed record DescribeCoipPoolsOperationRequest
{
    public required ActionDescribeCoipPoolsRequest Body { get; init; }
}
