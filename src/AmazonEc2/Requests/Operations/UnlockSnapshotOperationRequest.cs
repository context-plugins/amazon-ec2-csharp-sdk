using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the UnlockSnapshot operation.
/// </summary>
public sealed record UnlockSnapshotOperationRequest
{
    public required ActionUnlockSnapshotRequest Body { get; init; }
}
