using AmazonEc2.Models;

namespace AmazonEc2.Requests.Instances;

/// <summary>
/// The inputs of the StopInstances operation.
/// </summary>
public sealed record StopInstancesOperationRequest
{
    public required ActionStopInstancesRequest Body { get; init; }
}
