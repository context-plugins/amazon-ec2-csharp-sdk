using AmazonEc2.Models;

namespace AmazonEc2.Requests.SecurityGroups;

/// <summary>
/// The inputs of the DescribeSecurityGroups operation.
/// </summary>
public sealed record DescribeSecurityGroupsOperationRequest
{
    public required ActionDescribeSecurityGroupsRequest Body { get; init; }
}
