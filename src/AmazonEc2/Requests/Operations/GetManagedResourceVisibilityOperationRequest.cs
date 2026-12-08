using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetManagedResourceVisibility operation.
/// </summary>
public sealed record GetManagedResourceVisibilityOperationRequest
{
    public required ActionGetManagedResourceVisibilityRequest Body { get; init; }
}
