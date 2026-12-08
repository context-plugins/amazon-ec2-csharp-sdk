using AmazonEc2.Models;

namespace AmazonEc2.Requests.LocalGatewayVirtualInterfaceApi;

/// <summary>
/// The inputs of the CreateLocalGatewayVirtualInterface operation.
/// </summary>
public sealed record CreateLocalGatewayVirtualInterfaceOperationRequest
{
    public required ActionCreateLocalGatewayVirtualInterfaceRequest Body { get; init; }
}
