using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetVpnConnectionDeviceSampleConfiguration operation.
/// </summary>
public sealed record GetVpnConnectionDeviceSampleConfigurationOperationRequest
{
    public required ActionGetVpnConnectionDeviceSampleConfigurationRequest Body { get; init; }
}
