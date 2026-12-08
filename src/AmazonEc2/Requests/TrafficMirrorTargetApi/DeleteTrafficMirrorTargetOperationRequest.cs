using AmazonEc2.Models;

namespace AmazonEc2.Requests.TrafficMirrorTargetApi;

/// <summary>
/// The inputs of the DeleteTrafficMirrorTarget operation.
/// </summary>
public sealed record DeleteTrafficMirrorTargetOperationRequest
{
    public required ActionDeleteTrafficMirrorTargetRequest Body { get; init; }
}
