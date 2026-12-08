using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the UnassignPrivateNatGatewayAddress operation.
/// </summary>
public sealed record UnassignPrivateNatGatewayAddressOperationRequest
{
    public required ActionUnassignPrivateNatGatewayAddressRequest Body { get; init; }
}
