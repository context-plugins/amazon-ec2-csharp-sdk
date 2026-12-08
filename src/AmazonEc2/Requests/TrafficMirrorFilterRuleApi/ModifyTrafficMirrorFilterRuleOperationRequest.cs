using AmazonEc2.Models;

namespace AmazonEc2.Requests.TrafficMirrorFilterRuleApi;

/// <summary>
/// The inputs of the ModifyTrafficMirrorFilterRule operation.
/// </summary>
public sealed record ModifyTrafficMirrorFilterRuleOperationRequest
{
    public required ActionModifyTrafficMirrorFilterRuleRequest Body { get; init; }
}
