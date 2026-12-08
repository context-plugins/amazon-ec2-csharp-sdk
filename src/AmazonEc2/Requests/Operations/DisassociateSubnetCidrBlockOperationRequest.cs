using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DisassociateSubnetCidrBlock operation.
/// </summary>
public sealed record DisassociateSubnetCidrBlockOperationRequest
{
    public required ActionDisassociateSubnetCidrBlockRequest Body { get; init; }
}
