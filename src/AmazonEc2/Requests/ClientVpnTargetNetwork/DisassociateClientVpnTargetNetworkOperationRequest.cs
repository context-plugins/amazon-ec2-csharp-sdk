using AmazonEc2.Models;

namespace AmazonEc2.Requests.ClientVpnTargetNetwork;

/// <summary>
/// The inputs of the DisassociateClientVpnTargetNetwork operation.
/// </summary>
public sealed record DisassociateClientVpnTargetNetworkOperationRequest
{
    public required ActionDisassociateClientVpnTargetNetworkRequest Body { get; init; }
}
