using AmazonEc2.Models;

namespace AmazonEc2.Requests.SnapshotApi;

/// <summary>
/// The inputs of the ListSnapshotsInRecycleBin operation.
/// </summary>
public sealed record ListSnapshotsInRecycleBinOperationRequest
{
    public required ActionListSnapshotsInRecycleBinRequest Body { get; init; }
}
