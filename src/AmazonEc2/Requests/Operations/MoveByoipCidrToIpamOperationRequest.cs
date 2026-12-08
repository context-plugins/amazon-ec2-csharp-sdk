using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the MoveByoipCidrToIpam operation.
/// </summary>
public sealed record MoveByoipCidrToIpamOperationRequest
{
    public required ActionMoveByoipCidrToIpamRequest Body { get; init; }
}
