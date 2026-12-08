using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeScheduledInstances operation.
/// </summary>
public sealed record DescribeScheduledInstancesOperationRequest
{
    public required ActionDescribeScheduledInstancesRequest Body { get; init; }
}
