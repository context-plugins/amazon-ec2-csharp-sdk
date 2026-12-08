using AmazonEc2.Models;

namespace AmazonEc2.Requests.SnapshotApi;

/// <summary>
/// The inputs of the CreateSnapshots operation.
/// </summary>
public sealed record CreateSnapshotsOperationRequest
{
    public required ActionCreateSnapshotsRequest Body { get; init; }
}
