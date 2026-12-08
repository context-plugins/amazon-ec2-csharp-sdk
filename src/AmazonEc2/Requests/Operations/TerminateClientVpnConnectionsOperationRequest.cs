using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the TerminateClientVpnConnections operation.
/// </summary>
public sealed record TerminateClientVpnConnectionsOperationRequest
{
    public required ActionTerminateClientVpnConnectionsRequest Body { get; init; }
}
