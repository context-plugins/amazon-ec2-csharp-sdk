using AmazonEc2.Models;

namespace AmazonEc2.Requests.TrafficMirrorSessionApi;

/// <summary>
/// The inputs of the DeleteTrafficMirrorSession operation.
/// </summary>
public sealed record DeleteTrafficMirrorSessionOperationRequest
{
    public required ActionDeleteTrafficMirrorSessionRequest Body { get; init; }
}
