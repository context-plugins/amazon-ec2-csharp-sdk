using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the UnmonitorInstances operation.
/// </summary>
public sealed record UnmonitorInstancesOperationRequest
{
    public required ActionUnmonitorInstancesRequest Body { get; init; }
}
