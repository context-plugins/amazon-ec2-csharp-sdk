using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeClientVpnAuthorizationRules operation.
/// </summary>
public sealed record DescribeClientVpnAuthorizationRulesOperationRequest
{
    public required ActionDescribeClientVpnAuthorizationRulesRequest Body { get; init; }
}
