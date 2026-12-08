using AmazonEc2.Models;

namespace AmazonEc2.Requests.Instances;

/// <summary>
/// The inputs of the RunInstances operation.
/// </summary>
public sealed record RunInstancesOperationRequest
{
    public required ActionRunInstancesRequest Body { get; init; }
}
