using AmazonEc2.Models;

namespace AmazonEc2.Requests.LocalGatewayVirtualInterfaceApi;

/// <summary>
/// The inputs of the DeleteLocalGatewayVirtualInterface operation.
/// </summary>
public sealed record DeleteLocalGatewayVirtualInterfaceOperationRequest
{
    public required ActionDeleteLocalGatewayVirtualInterfaceRequest Body { get; init; }
}
