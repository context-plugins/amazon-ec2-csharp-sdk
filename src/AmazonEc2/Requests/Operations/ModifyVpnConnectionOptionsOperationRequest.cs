using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyVpnConnectionOptions operation.
/// </summary>
public sealed record ModifyVpnConnectionOptionsOperationRequest
{
    public required ActionModifyVpnConnectionOptionsRequest Body { get; init; }
}
