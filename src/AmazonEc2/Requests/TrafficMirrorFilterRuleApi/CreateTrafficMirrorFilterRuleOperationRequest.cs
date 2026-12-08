using AmazonEc2.Models;

namespace AmazonEc2.Requests.TrafficMirrorFilterRuleApi;

/// <summary>
/// The inputs of the CreateTrafficMirrorFilterRule operation.
/// </summary>
public sealed record CreateTrafficMirrorFilterRuleOperationRequest
{
    public required ActionCreateTrafficMirrorFilterRuleRequest Body { get; init; }
}
