using AmazonEc2.Models;

namespace AmazonEc2.Requests.TrafficMirrorTargetApi;

/// <summary>
/// The inputs of the CreateTrafficMirrorTarget operation.
/// </summary>
public sealed record CreateTrafficMirrorTargetOperationRequest
{
    public required ActionCreateTrafficMirrorTargetRequest Body { get; init; }
}
