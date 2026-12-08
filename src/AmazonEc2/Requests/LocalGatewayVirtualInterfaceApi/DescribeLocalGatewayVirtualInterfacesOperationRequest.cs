using AmazonEc2.Models;

namespace AmazonEc2.Requests.LocalGatewayVirtualInterfaceApi;

/// <summary>
/// The inputs of the DescribeLocalGatewayVirtualInterfaces operation.
/// </summary>
public sealed record DescribeLocalGatewayVirtualInterfacesOperationRequest
{
    public required ActionDescribeLocalGatewayVirtualInterfacesRequest Body { get; init; }
}
