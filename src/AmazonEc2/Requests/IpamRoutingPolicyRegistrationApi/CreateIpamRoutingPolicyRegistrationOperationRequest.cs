using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamRoutingPolicyRegistrationApi;

/// <summary>
/// The inputs of the CreateIpamRoutingPolicyRegistration operation.
/// </summary>
public sealed record CreateIpamRoutingPolicyRegistrationOperationRequest
{
    public required ActionCreateIpamRoutingPolicyRegistrationRequest Body { get; init; }
}
