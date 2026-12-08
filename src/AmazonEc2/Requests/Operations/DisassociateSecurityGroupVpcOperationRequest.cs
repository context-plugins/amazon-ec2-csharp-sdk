using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DisassociateSecurityGroupVpc operation.
/// </summary>
public sealed record DisassociateSecurityGroupVpcOperationRequest
{
    public required ActionDisassociateSecurityGroupVpcRequest Body { get; init; }
}
