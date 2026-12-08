using AmazonEc2.Models;

namespace AmazonEc2.Requests.SnapshotApi;

/// <summary>
/// The inputs of the RestoreSnapshotFromRecycleBin operation.
/// </summary>
public sealed record RestoreSnapshotFromRecycleBinOperationRequest
{
    public required ActionRestoreSnapshotFromRecycleBinRequest Body { get; init; }
}
