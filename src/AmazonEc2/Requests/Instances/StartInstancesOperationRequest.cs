using AmazonEc2.Models;

namespace AmazonEc2.Requests.Instances;

/// <summary>
/// The inputs of the StartInstances operation.
/// </summary>
public sealed record StartInstancesOperationRequest
{
    public required ActionStartInstancesRequest Body { get; init; }
}
