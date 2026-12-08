using AmazonEc2.Models;

namespace AmazonEc2.Requests.Instances;

/// <summary>
/// The inputs of the TerminateInstances operation.
/// </summary>
public sealed record TerminateInstancesOperationRequest
{
    public required ActionTerminateInstancesRequest Body { get; init; }
}
