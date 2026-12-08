using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the AssociateSecurityGroupVpc operation.
/// </summary>
public sealed record AssociateSecurityGroupVpcOperationRequest
{
    public required ActionAssociateSecurityGroupVpcRequest Body { get; init; }
}
