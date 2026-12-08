using AmazonEc2.Models;

namespace AmazonEc2.Requests.Instances;

/// <summary>
/// The inputs of the RebootInstances operation.
/// </summary>
public sealed record RebootInstancesOperationRequest
{
    public required ActionRebootInstancesRequest Body { get; init; }
}
