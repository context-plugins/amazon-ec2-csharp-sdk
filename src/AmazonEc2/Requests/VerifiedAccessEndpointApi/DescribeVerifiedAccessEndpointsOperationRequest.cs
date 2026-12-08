using AmazonEc2.Models;

namespace AmazonEc2.Requests.VerifiedAccessEndpointApi;

/// <summary>
/// The inputs of the DescribeVerifiedAccessEndpoints operation.
/// </summary>
public sealed record DescribeVerifiedAccessEndpointsOperationRequest
{
    public required ActionDescribeVerifiedAccessEndpointsRequest Body { get; init; }
}
