using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ReplaceNetworkAclAssociation operation.
/// </summary>
public sealed record ReplaceNetworkAclAssociationOperationRequest
{
    public required ActionReplaceNetworkAclAssociationRequest Body { get; init; }
}
