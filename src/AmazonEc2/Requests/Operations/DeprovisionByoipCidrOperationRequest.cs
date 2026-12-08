using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DeprovisionByoipCidr operation.
/// </summary>
public sealed record DeprovisionByoipCidrOperationRequest
{
    public required ActionDeprovisionByoipCidrRequest Body { get; init; }
}
