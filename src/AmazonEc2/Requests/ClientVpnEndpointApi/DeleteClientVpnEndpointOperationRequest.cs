using AmazonEc2.Models;

namespace AmazonEc2.Requests.ClientVpnEndpointApi;

/// <summary>
/// The inputs of the DeleteClientVpnEndpoint operation.
/// </summary>
public sealed record DeleteClientVpnEndpointOperationRequest
{
    public required ActionDeleteClientVpnEndpointRequest Body { get; init; }
}
