using AmazonEc2.Models;

namespace AmazonEc2.Requests.LocalGatewayVirtualInterfaceGroupApi;

/// <summary>
/// The inputs of the DeleteLocalGatewayVirtualInterfaceGroup operation.
/// </summary>
public sealed record DeleteLocalGatewayVirtualInterfaceGroupOperationRequest
{
    public required ActionDeleteLocalGatewayVirtualInterfaceGroupRequest Body { get; init; }
}
