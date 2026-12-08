using AmazonEc2.Models;

namespace AmazonEc2.Requests.TrafficMirrorSessionApi;

/// <summary>
/// The inputs of the CreateTrafficMirrorSession operation.
/// </summary>
public sealed record CreateTrafficMirrorSessionOperationRequest
{
    public required ActionCreateTrafficMirrorSessionRequest Body { get; init; }
}
