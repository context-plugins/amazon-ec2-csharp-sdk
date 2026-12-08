using AmazonEc2.Models;

namespace AmazonEc2.Requests.FastSnapshotRestore;

/// <summary>
/// The inputs of the EnableFastSnapshotRestores operation.
/// </summary>
public sealed record EnableFastSnapshotRestoresOperationRequest
{
    public required ActionEnableFastSnapshotRestoresRequest Body { get; init; }
}
