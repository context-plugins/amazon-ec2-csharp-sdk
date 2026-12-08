using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the AssociateVpcCidrBlock operation.
/// </summary>
public sealed record AssociateVpcCidrBlockOperationRequest
{
    public required ActionAssociateVpcCidrBlockRequest Body { get; init; }
}
