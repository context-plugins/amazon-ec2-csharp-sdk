using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the RestoreSnapshotTier operation.
/// </summary>
public sealed record RestoreSnapshotTierOperationRequest
{
    public required ActionRestoreSnapshotTierRequest Body { get; init; }
}
