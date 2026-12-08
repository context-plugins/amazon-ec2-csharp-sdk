using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeStaleSecurityGroups operation.
/// </summary>
public sealed record DescribeStaleSecurityGroupsOperationRequest
{
    public required ActionDescribeStaleSecurityGroupsRequest Body { get; init; }
}
