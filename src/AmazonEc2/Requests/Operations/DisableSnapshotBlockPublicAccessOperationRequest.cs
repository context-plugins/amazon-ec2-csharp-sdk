using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DisableSnapshotBlockPublicAccess operation.
/// </summary>
public sealed record DisableSnapshotBlockPublicAccessOperationRequest
{
    public required ActionDisableSnapshotBlockPublicAccessRequest Body { get; init; }
}
