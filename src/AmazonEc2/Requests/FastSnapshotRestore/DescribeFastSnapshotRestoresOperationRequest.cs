using AmazonEc2.Models;

namespace AmazonEc2.Requests.FastSnapshotRestore;

/// <summary>
/// The inputs of the DescribeFastSnapshotRestores operation.
/// </summary>
public sealed record DescribeFastSnapshotRestoresOperationRequest
{
    public required ActionDescribeFastSnapshotRestoresRequest Body { get; init; }
}
