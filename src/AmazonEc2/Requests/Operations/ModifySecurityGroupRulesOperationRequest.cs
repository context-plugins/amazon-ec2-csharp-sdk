using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifySecurityGroupRules operation.
/// </summary>
public sealed record ModifySecurityGroupRulesOperationRequest
{
    public required ActionModifySecurityGroupRulesRequest Body { get; init; }
}
