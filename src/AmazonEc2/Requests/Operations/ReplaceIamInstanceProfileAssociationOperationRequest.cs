using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ReplaceIamInstanceProfileAssociation operation.
/// </summary>
public sealed record ReplaceIamInstanceProfileAssociationOperationRequest
{
    public required ActionReplaceIamInstanceProfileAssociationRequest Body { get; init; }
}
