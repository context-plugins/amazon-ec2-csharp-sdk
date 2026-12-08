using AmazonEc2.Models;

namespace AmazonEc2.Requests.TrafficMirrorSessionApi;

/// <summary>
/// The inputs of the ModifyTrafficMirrorSession operation.
/// </summary>
public sealed record ModifyTrafficMirrorSessionOperationRequest
{
    public required ActionModifyTrafficMirrorSessionRequest Body { get; init; }
}
