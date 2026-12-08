using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyVerifiedAccessEndpointPolicy operation.
/// </summary>
public sealed record ModifyVerifiedAccessEndpointPolicyOperationRequest
{
    public required ActionModifyVerifiedAccessEndpointPolicyRequest Body { get; init; }
}
