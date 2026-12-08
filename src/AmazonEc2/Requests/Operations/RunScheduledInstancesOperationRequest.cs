using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the RunScheduledInstances operation.
/// </summary>
public sealed record RunScheduledInstancesOperationRequest
{
    public required ActionRunScheduledInstancesRequest Body { get; init; }
}
