using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeVpcEndpointServices operation.
/// </summary>
public sealed record DescribeVpcEndpointServicesOperationRequest
{
    public required ActionDescribeVpcEndpointServicesRequest Body { get; init; }
}
