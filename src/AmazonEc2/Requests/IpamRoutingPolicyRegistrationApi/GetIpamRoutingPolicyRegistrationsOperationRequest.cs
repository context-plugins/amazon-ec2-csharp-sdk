using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamRoutingPolicyRegistrationApi;

/// <summary>
/// The inputs of the GetIpamRoutingPolicyRegistrations operation.
/// </summary>
public sealed record GetIpamRoutingPolicyRegistrationsOperationRequest
{
    public required ActionGetIpamRoutingPolicyRegistrationsRequest Body { get; init; }
}
