using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetVerifiedAccessGroupPolicy operation.
/// </summary>
public sealed record GetVerifiedAccessGroupPolicyOperationRequest
{
    public required ActionGetVerifiedAccessGroupPolicyRequest Body { get; init; }
}
