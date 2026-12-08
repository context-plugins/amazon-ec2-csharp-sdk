using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeScheduledInstanceAvailability operation.
/// </summary>
public sealed record DescribeScheduledInstanceAvailabilityOperationRequest
{
    public required ActionDescribeScheduledInstanceAvailabilityRequest Body { get; init; }
}
