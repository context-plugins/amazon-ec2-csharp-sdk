using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeVpcEndpointServicePermissions operation.
/// </summary>
public sealed record DescribeVpcEndpointServicePermissionsOperationRequest
{
    public required ActionDescribeVpcEndpointServicePermissionsRequest Body { get; init; }
}
