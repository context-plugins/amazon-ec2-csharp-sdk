using AmazonEc2.Models;

namespace AmazonEc2.Requests.TrafficMirrorFilterApi;

/// <summary>
/// The inputs of the DeleteTrafficMirrorFilter operation.
/// </summary>
public sealed record DeleteTrafficMirrorFilterOperationRequest
{
    public required ActionDeleteTrafficMirrorFilterRequest Body { get; init; }
}
