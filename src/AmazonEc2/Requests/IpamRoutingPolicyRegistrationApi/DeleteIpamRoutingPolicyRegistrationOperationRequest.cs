using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamRoutingPolicyRegistrationApi;

/// <summary>
/// The inputs of the DeleteIpamRoutingPolicyRegistration operation.
/// </summary>
public sealed record DeleteIpamRoutingPolicyRegistrationOperationRequest
{
    public required ActionDeleteIpamRoutingPolicyRegistrationRequest Body { get; init; }
}
