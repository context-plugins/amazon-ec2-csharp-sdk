using AmazonEc2.Models;

namespace AmazonEc2.Requests.TrafficMirrorTargetApi;

/// <summary>
/// The inputs of the DescribeTrafficMirrorTargets operation.
/// </summary>
public sealed record DescribeTrafficMirrorTargetsOperationRequest
{
    public required ActionDescribeTrafficMirrorTargetsRequest Body { get; init; }
}
