using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetIpamRoutingPolicyRegistrationDeltas operation.
/// </summary>
public sealed record GetIpamRoutingPolicyRegistrationDeltasOperationRequest
{
    public required ActionGetIpamRoutingPolicyRegistrationDeltasRequest Body { get; init; }
}
