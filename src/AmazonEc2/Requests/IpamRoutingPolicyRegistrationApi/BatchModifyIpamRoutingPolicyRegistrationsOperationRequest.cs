using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamRoutingPolicyRegistrationApi;

/// <summary>
/// The inputs of the BatchModifyIpamRoutingPolicyRegistrations operation.
/// </summary>
public sealed record BatchModifyIpamRoutingPolicyRegistrationsOperationRequest
{
    public required ActionBatchModifyIpamRoutingPolicyRegistrationsRequest Body { get; init; }
}
