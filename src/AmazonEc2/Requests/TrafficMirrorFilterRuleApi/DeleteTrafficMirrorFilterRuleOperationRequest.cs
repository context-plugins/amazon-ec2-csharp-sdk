using AmazonEc2.Models;

namespace AmazonEc2.Requests.TrafficMirrorFilterRuleApi;

/// <summary>
/// The inputs of the DeleteTrafficMirrorFilterRule operation.
/// </summary>
public sealed record DeleteTrafficMirrorFilterRuleOperationRequest
{
    public required ActionDeleteTrafficMirrorFilterRuleRequest Body { get; init; }
}
