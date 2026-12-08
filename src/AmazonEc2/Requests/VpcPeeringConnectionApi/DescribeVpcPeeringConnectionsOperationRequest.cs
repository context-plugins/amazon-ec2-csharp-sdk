using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcPeeringConnectionApi;

/// <summary>
/// The inputs of the DescribeVpcPeeringConnections operation.
/// </summary>
public sealed record DescribeVpcPeeringConnectionsOperationRequest
{
    public required ActionDescribeVpcPeeringConnectionsRequest Body { get; init; }
}
