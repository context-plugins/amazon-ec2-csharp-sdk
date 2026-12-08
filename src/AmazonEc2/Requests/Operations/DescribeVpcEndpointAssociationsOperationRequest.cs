using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeVpcEndpointAssociations operation.
/// </summary>
public sealed record DescribeVpcEndpointAssociationsOperationRequest
{
    public required ActionDescribeVpcEndpointAssociationsRequest Body { get; init; }
}
