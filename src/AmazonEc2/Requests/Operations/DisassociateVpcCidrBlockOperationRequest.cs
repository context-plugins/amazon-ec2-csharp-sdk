using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DisassociateVpcCidrBlock operation.
/// </summary>
public sealed record DisassociateVpcCidrBlockOperationRequest
{
    public required ActionDisassociateVpcCidrBlockRequest Body { get; init; }
}
