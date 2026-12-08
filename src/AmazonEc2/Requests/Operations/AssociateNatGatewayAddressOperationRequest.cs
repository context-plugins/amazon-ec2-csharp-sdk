using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the AssociateNatGatewayAddress operation.
/// </summary>
public sealed record AssociateNatGatewayAddressOperationRequest
{
    public required ActionAssociateNatGatewayAddressRequest Body { get; init; }
}
