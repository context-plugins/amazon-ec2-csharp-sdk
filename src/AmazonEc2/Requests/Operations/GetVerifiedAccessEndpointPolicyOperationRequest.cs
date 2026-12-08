using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetVerifiedAccessEndpointPolicy operation.
/// </summary>
public sealed record GetVerifiedAccessEndpointPolicyOperationRequest
{
    public required ActionGetVerifiedAccessEndpointPolicyRequest Body { get; init; }
}
