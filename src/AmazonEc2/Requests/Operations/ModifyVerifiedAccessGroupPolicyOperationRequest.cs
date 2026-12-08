using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyVerifiedAccessGroupPolicy operation.
/// </summary>
public sealed record ModifyVerifiedAccessGroupPolicyOperationRequest
{
    public required ActionModifyVerifiedAccessGroupPolicyRequest Body { get; init; }
}
