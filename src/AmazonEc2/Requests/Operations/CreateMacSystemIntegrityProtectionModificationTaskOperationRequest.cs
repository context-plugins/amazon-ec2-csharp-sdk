using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the CreateMacSystemIntegrityProtectionModificationTask operation.
/// </summary>
public sealed record CreateMacSystemIntegrityProtectionModificationTaskOperationRequest
{
    public required ActionCreateMacSystemIntegrityProtectionModificationTaskRequest Body { get; init; }
}
