using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetIpamInternetRegistryAssociationCidrs operation.
/// </summary>
public sealed record GetIpamInternetRegistryAssociationCidrsOperationRequest
{
    public required ActionGetIpamInternetRegistryAssociationCidrsRequest Body { get; init; }
}
