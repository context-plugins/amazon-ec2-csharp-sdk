using AmazonEc2.Models;

namespace AmazonEc2.Requests.LocalGatewayVirtualInterfaceGroupApi;

/// <summary>
/// The inputs of the DescribeLocalGatewayVirtualInterfaceGroups operation.
/// </summary>
public sealed record DescribeLocalGatewayVirtualInterfaceGroupsOperationRequest
{
    public required ActionDescribeLocalGatewayVirtualInterfaceGroupsRequest Body { get; init; }
}
