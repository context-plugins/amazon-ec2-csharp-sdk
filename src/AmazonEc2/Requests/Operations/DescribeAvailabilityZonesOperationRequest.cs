using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeAvailabilityZones operation.
/// </summary>
public sealed record DescribeAvailabilityZonesOperationRequest
{
    public required ActionDescribeAvailabilityZonesRequest Body { get; init; }
}
