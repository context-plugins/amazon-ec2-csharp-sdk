using AmazonEc2.Models;

namespace AmazonEc2.Requests.ClientVpnTargetNetwork;

/// <summary>
/// The inputs of the AssociateClientVpnTargetNetwork operation.
/// </summary>
public sealed record AssociateClientVpnTargetNetworkOperationRequest
{
    public required ActionAssociateClientVpnTargetNetworkRequest Body { get; init; }
}
