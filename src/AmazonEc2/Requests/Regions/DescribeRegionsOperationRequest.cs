using AmazonEc2.Models;

namespace AmazonEc2.Requests.Regions;

/// <summary>
/// The inputs of the DescribeRegions operation.
/// </summary>
public sealed record DescribeRegionsOperationRequest
{
    public required ActionDescribeRegionsRequest Body { get; init; }
}
