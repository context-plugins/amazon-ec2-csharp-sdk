using AmazonEc2.Models;

namespace AmazonEc2.Requests.ClientVpnTargetNetwork;

/// <summary>
/// The inputs of the DescribeClientVpnTargetNetworks operation.
/// </summary>
public sealed record DescribeClientVpnTargetNetworksOperationRequest
{
    public required ActionDescribeClientVpnTargetNetworksRequest Body { get; init; }
}
