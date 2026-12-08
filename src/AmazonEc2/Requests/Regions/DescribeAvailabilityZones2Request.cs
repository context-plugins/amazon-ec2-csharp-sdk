using AmazonEc2.Models;

namespace AmazonEc2.Requests.Regions;

/// <summary>
/// The inputs of the DescribeAvailabilityZones2 operation.
/// </summary>
public sealed record DescribeAvailabilityZones2Request
{
    public required ActionDescribeAvailabilityZonesRequest Body { get; init; }
}
