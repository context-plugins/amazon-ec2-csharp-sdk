using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the WithdrawByoipCidr operation.
/// </summary>
public sealed record WithdrawByoipCidrOperationRequest
{
    public required ActionWithdrawByoipCidrRequest Body { get; init; }
}
