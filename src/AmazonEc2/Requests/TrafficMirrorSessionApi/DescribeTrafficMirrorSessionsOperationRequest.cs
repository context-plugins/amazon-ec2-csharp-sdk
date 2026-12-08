using AmazonEc2.Models;

namespace AmazonEc2.Requests.TrafficMirrorSessionApi;

/// <summary>
/// The inputs of the DescribeTrafficMirrorSessions operation.
/// </summary>
public sealed record DescribeTrafficMirrorSessionsOperationRequest
{
    public required ActionDescribeTrafficMirrorSessionsRequest Body { get; init; }
}
