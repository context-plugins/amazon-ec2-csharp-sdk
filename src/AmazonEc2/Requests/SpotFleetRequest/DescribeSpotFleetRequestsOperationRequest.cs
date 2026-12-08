using AmazonEc2.Models;

namespace AmazonEc2.Requests.SpotFleetRequest;

/// <summary>
/// The inputs of the DescribeSpotFleetRequests operation.
/// </summary>
public sealed record DescribeSpotFleetRequestsOperationRequest
{
    public required ActionDescribeSpotFleetRequestsRequest Body { get; init; }
}
