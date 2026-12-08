using AmazonEc2.Models;

namespace AmazonEc2.Requests.TrafficMirrorFilterApi;

/// <summary>
/// The inputs of the DescribeTrafficMirrorFilters operation.
/// </summary>
public sealed record DescribeTrafficMirrorFiltersOperationRequest
{
    public required ActionDescribeTrafficMirrorFiltersRequest Body { get; init; }
}
