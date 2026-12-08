using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the MoveAddressToVpc operation.
/// </summary>
public sealed record MoveAddressToVpcOperationRequest
{
    public required ActionMoveAddressToVpcRequest Body { get; init; }
}
