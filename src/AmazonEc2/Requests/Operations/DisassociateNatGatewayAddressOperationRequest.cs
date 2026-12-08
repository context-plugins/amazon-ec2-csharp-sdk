using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DisassociateNatGatewayAddress operation.
/// </summary>
public sealed record DisassociateNatGatewayAddressOperationRequest
{
    public required ActionDisassociateNatGatewayAddressRequest Body { get; init; }
}
