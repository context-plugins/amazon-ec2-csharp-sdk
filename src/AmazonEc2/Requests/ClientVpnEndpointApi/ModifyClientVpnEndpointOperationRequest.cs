using AmazonEc2.Models;

namespace AmazonEc2.Requests.ClientVpnEndpointApi;

/// <summary>
/// The inputs of the ModifyClientVpnEndpoint operation.
/// </summary>
public sealed record ModifyClientVpnEndpointOperationRequest
{
    public required ActionModifyClientVpnEndpointRequest Body { get; init; }
}
