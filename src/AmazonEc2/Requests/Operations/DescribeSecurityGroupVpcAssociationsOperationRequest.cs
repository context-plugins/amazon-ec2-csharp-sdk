using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeSecurityGroupVpcAssociations operation.
/// </summary>
public sealed record DescribeSecurityGroupVpcAssociationsOperationRequest
{
    public required ActionDescribeSecurityGroupVpcAssociationsRequest Body { get; init; }
}
