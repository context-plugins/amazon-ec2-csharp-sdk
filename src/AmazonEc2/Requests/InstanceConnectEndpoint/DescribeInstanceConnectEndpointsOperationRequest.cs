using AmazonEc2.Models;

namespace AmazonEc2.Requests.InstanceConnectEndpoint;

/// <summary>
/// The inputs of the DescribeInstanceConnectEndpoints operation.
/// </summary>
public sealed record DescribeInstanceConnectEndpointsOperationRequest
{
    public required ActionDescribeInstanceConnectEndpointsRequest Body { get; init; }
}
