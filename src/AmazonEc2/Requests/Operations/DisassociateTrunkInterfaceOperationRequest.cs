using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DisassociateTrunkInterface operation.
/// </summary>
public sealed record DisassociateTrunkInterfaceOperationRequest
{
    public required ActionDisassociateTrunkInterfaceRequest Body { get; init; }
}
