using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the AssignPrivateNatGatewayAddress operation.
/// </summary>
public sealed record AssignPrivateNatGatewayAddressOperationRequest
{
    public required ActionAssignPrivateNatGatewayAddressRequest Body { get; init; }
}
