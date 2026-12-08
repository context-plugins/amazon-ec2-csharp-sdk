using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ReplaceRouteTableAssociation operation.
/// </summary>
public sealed record ReplaceRouteTableAssociationOperationRequest
{
    public required ActionReplaceRouteTableAssociationRequest Body { get; init; }
}
