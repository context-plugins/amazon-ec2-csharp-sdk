using AmazonEc2.Models;

namespace AmazonEc2.Requests.TrafficMirrorFilterApi;

/// <summary>
/// The inputs of the CreateTrafficMirrorFilter operation.
/// </summary>
public sealed record CreateTrafficMirrorFilterOperationRequest
{
    public required ActionCreateTrafficMirrorFilterRequest Body { get; init; }
}
