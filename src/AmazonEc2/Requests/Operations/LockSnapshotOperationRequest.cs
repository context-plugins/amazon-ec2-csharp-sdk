using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the LockSnapshot operation.
/// </summary>
public sealed record LockSnapshotOperationRequest
{
    public required ActionLockSnapshotRequest Body { get; init; }
}
