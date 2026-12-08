using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the AssociateTrunkInterface operation.
/// </summary>
public sealed record AssociateTrunkInterfaceOperationRequest
{
    public required ActionAssociateTrunkInterfaceRequest Body { get; init; }
}
