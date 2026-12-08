using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcEndpointConnectionApi;

/// <summary>
/// The inputs of the DescribeVpcEndpointConnections operation.
/// </summary>
public sealed record DescribeVpcEndpointConnectionsOperationRequest
{
    public required ActionDescribeVpcEndpointConnectionsRequest Body { get; init; }
}
