using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetIpamPolicyAllocationRules operation.
/// </summary>
public sealed record GetIpamPolicyAllocationRulesOperationRequest
{
    public required ActionGetIpamPolicyAllocationRulesRequest Body { get; init; }
}
