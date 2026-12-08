using AmazonEc2.Models;

namespace AmazonEc2.Requests.SecurityGroups;

/// <summary>
/// The inputs of the ApplySecurityGroupsToClientVpnTargetNetwork operation.
/// </summary>
public sealed record ApplySecurityGroupsToClientVpnTargetNetworkOperationRequest
{
    public required ActionApplySecurityGroupsToClientVpnTargetNetworkRequest Body { get; init; }
}
