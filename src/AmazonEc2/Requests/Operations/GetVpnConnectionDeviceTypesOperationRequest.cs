using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetVpnConnectionDeviceTypes operation.
/// </summary>
public sealed record GetVpnConnectionDeviceTypesOperationRequest
{
    public required ActionGetVpnConnectionDeviceTypesRequest Body { get; init; }
}
