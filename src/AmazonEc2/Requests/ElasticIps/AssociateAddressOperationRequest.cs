using AmazonEc2.Models;

namespace AmazonEc2.Requests.ElasticIps;

/// <summary>
/// The inputs of the AssociateAddress operation.
/// </summary>
public sealed record AssociateAddressOperationRequest
{
    public required ActionAssociateAddressRequest Body { get; init; }
}
