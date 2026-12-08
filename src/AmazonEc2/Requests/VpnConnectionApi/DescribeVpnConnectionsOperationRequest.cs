using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpnConnectionApi;

/// <summary>
/// The inputs of the DescribeVpnConnections operation.
/// </summary>
public sealed record DescribeVpnConnectionsOperationRequest
{
    public required ActionDescribeVpnConnectionsRequest Body { get; init; }
}
