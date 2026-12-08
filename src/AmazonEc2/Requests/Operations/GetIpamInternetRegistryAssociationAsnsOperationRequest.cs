using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetIpamInternetRegistryAssociationAsns operation.
/// </summary>
public sealed record GetIpamInternetRegistryAssociationAsnsOperationRequest
{
    public required ActionGetIpamInternetRegistryAssociationAsnsRequest Body { get; init; }
}
