using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the AssociateSubnetCidrBlock operation.
/// </summary>
public sealed record AssociateSubnetCidrBlockOperationRequest
{
    public required ActionAssociateSubnetCidrBlockRequest Body { get; init; }
}
