using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeClientVpnConnections operation.
/// </summary>
public sealed record DescribeClientVpnConnectionsOperationRequest
{
    public required ActionDescribeClientVpnConnectionsRequest Body { get; init; }
}
