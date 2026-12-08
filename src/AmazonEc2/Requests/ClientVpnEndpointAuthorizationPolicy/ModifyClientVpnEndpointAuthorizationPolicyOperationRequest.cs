using AmazonEc2.Models;

namespace AmazonEc2.Requests.ClientVpnEndpointAuthorizationPolicy;

/// <summary>
/// The inputs of the ModifyClientVpnEndpointAuthorizationPolicy operation.
/// </summary>
public sealed record ModifyClientVpnEndpointAuthorizationPolicyOperationRequest
{
    public required ActionModifyClientVpnEndpointAuthorizationPolicyRequest Body { get; init; }
}
