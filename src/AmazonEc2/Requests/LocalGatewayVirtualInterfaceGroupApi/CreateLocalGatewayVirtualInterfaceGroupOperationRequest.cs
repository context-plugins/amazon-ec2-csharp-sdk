using AmazonEc2.Models;

namespace AmazonEc2.Requests.LocalGatewayVirtualInterfaceGroupApi;

/// <summary>
/// The inputs of the CreateLocalGatewayVirtualInterfaceGroup operation.
/// </summary>
public sealed record CreateLocalGatewayVirtualInterfaceGroupOperationRequest
{
    public required ActionCreateLocalGatewayVirtualInterfaceGroupRequest Body { get; init; }
}
