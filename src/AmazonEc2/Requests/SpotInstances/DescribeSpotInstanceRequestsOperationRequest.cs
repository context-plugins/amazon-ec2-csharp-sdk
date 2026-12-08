using AmazonEc2.Models;

namespace AmazonEc2.Requests.SpotInstances;

/// <summary>
/// The inputs of the DescribeSpotInstanceRequests operation.
/// </summary>
public sealed record DescribeSpotInstanceRequestsOperationRequest
{
    public required ActionDescribeSpotInstanceRequestsRequest Body { get; init; }
}
