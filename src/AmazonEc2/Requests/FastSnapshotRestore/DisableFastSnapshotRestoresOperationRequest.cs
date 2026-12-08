using AmazonEc2.Models;

namespace AmazonEc2.Requests.FastSnapshotRestore;

/// <summary>
/// The inputs of the DisableFastSnapshotRestores operation.
/// </summary>
public sealed record DisableFastSnapshotRestoresOperationRequest
{
    public required ActionDisableFastSnapshotRestoresRequest Body { get; init; }
}
