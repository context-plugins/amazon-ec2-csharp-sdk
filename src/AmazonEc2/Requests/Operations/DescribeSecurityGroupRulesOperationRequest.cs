using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeSecurityGroupRules operation.
/// </summary>
public sealed record DescribeSecurityGroupRulesOperationRequest
{
    public required ActionDescribeSecurityGroupRulesRequest Body { get; init; }
}
