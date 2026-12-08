using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DisassociateAddress operation.
/// </summary>
public sealed record DisassociateAddressOperationRequest
{
    public required ActionDisassociateAddressRequest Body { get; init; }
}
