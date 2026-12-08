using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the AssociateIamInstanceProfile operation.
/// </summary>
public sealed record AssociateIamInstanceProfileOperationRequest
{
    public required ActionAssociateIamInstanceProfileRequest Body { get; init; }
}
