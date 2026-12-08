using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ProvisionByoipCidr operation.
/// </summary>
public sealed record ProvisionByoipCidrOperationRequest
{
    public required ActionProvisionByoipCidrRequest Body { get; init; }
}
