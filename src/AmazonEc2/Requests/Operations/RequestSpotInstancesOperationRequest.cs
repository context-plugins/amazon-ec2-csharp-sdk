using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the RequestSpotInstances operation.
/// </summary>
public sealed record RequestSpotInstancesOperationRequest
{
    public required ActionRequestSpotInstancesRequest Body { get; init; }
}
