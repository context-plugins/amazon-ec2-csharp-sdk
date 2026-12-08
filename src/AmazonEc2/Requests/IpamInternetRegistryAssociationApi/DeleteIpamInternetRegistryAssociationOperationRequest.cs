using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamInternetRegistryAssociationApi;

/// <summary>
/// The inputs of the DeleteIpamInternetRegistryAssociation operation.
/// </summary>
public sealed record DeleteIpamInternetRegistryAssociationOperationRequest
{
    public required ActionDeleteIpamInternetRegistryAssociationRequest Body { get; init; }
}
