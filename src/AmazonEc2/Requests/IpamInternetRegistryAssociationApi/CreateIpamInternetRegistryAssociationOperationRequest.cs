using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamInternetRegistryAssociationApi;

/// <summary>
/// The inputs of the CreateIpamInternetRegistryAssociation operation.
/// </summary>
public sealed record CreateIpamInternetRegistryAssociationOperationRequest
{
    public required ActionCreateIpamInternetRegistryAssociationRequest Body { get; init; }
}
