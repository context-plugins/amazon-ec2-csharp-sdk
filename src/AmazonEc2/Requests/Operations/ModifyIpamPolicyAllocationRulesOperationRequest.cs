using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyIpamPolicyAllocationRules operation.
/// </summary>
public sealed record ModifyIpamPolicyAllocationRulesOperationRequest
{
    public required ActionModifyIpamPolicyAllocationRulesRequest Body { get; init; }
}
