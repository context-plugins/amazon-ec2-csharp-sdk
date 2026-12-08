using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetEnabledIpamPolicy operation.
/// </summary>
public sealed record GetEnabledIpamPolicyOperationRequest
{
    public required ActionGetEnabledIpamPolicyRequest Body { get; init; }
}
