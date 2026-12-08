using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamRoutingPolicyRegistrationApi;

/// <summary>
/// The inputs of the ModifyIpamRoutingPolicyRegistration operation.
/// </summary>
public sealed record ModifyIpamRoutingPolicyRegistrationOperationRequest
{
    public required ActionModifyIpamRoutingPolicyRegistrationRequest Body { get; init; }
}
