using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the CancelImageLaunchPermission operation.
/// </summary>
public sealed record CancelImageLaunchPermissionOperationRequest
{
    public required ActionCancelImageLaunchPermissionRequest Body { get; init; }
}
