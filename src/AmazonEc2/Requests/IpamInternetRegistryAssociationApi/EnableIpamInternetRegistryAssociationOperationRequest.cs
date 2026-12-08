using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamInternetRegistryAssociationApi;

/// <summary>
/// The inputs of the EnableIpamInternetRegistryAssociation operation.
/// </summary>
public sealed record EnableIpamInternetRegistryAssociationOperationRequest
{
    public required ActionEnableIpamInternetRegistryAssociationRequest Body { get; init; }
}
