using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the CreateDelegateMacVolumeOwnershipTask operation.
/// </summary>
public sealed record CreateDelegateMacVolumeOwnershipTaskOperationRequest
{
    public required ActionCreateDelegateMacVolumeOwnershipTaskRequest Body { get; init; }
}
