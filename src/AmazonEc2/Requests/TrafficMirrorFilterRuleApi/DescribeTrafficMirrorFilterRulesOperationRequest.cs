using AmazonEc2.Models;

namespace AmazonEc2.Requests.TrafficMirrorFilterRuleApi;

/// <summary>
/// The inputs of the DescribeTrafficMirrorFilterRules operation.
/// </summary>
public sealed record DescribeTrafficMirrorFilterRulesOperationRequest
{
    public required ActionDescribeTrafficMirrorFilterRulesRequest Body { get; init; }
}
