using AmazonEc2.Models;

namespace AmazonEc2.Requests.ClientVpnEndpointAuthorizationPolicy;

/// <summary>
/// The inputs of the DeleteClientVpnEndpointAuthorizationPolicy operation.
/// </summary>
public sealed record DeleteClientVpnEndpointAuthorizationPolicyOperationRequest
{
    public required ActionDeleteClientVpnEndpointAuthorizationPolicyRequest Body { get; init; }
}
