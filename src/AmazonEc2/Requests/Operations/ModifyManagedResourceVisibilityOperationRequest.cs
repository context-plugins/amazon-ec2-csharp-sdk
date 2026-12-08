using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyManagedResourceVisibility operation.
/// </summary>
public sealed record ModifyManagedResourceVisibilityOperationRequest
{
    public required ActionModifyManagedResourceVisibilityRequest Body { get; init; }
}
