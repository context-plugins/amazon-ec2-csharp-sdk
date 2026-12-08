using AmazonEc2.Models;

namespace AmazonEc2.Requests.ClientVpnEndpointAuthorizationPolicy;

/// <summary>
/// The inputs of the GetClientVpnEndpointAuthorizationPolicy operation.
/// </summary>
public sealed record GetClientVpnEndpointAuthorizationPolicyOperationRequest
{
    public required ActionGetClientVpnEndpointAuthorizationPolicyRequest Body { get; init; }
}
