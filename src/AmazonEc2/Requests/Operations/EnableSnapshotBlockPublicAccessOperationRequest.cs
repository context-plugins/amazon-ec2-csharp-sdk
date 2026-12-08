using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the EnableSnapshotBlockPublicAccess operation.
/// </summary>
public sealed record EnableSnapshotBlockPublicAccessOperationRequest
{
    public required ActionEnableSnapshotBlockPublicAccessRequest Body { get; init; }
}
