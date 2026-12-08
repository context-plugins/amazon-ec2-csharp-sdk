using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcEndpointApi;

/// <summary>
/// The inputs of the DescribeVpcEndpoints operation.
/// </summary>
public sealed record DescribeVpcEndpointsOperationRequest
{
    public required ActionDescribeVpcEndpointsRequest Body { get; init; }
}
