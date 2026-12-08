using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DisassociateIamInstanceProfile operation.
/// </summary>
public sealed record DisassociateIamInstanceProfileOperationRequest
{
    public required ActionDisassociateIamInstanceProfileRequest Body { get; init; }
}
