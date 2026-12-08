using AmazonEc2.Models;

namespace AmazonEc2.Requests.ClientVpnEndpointApi;

/// <summary>
/// The inputs of the CreateClientVpnEndpoint operation.
/// </summary>
public sealed record CreateClientVpnEndpointOperationRequest
{
    public required ActionCreateClientVpnEndpointRequest Body { get; init; }
}
