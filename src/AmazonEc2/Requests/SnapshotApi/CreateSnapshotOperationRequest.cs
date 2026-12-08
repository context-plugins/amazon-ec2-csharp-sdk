using AmazonEc2.Models;

namespace AmazonEc2.Requests.SnapshotApi;

/// <summary>
/// The inputs of the CreateSnapshot operation.
/// </summary>
public sealed record CreateSnapshotOperationRequest
{
    public required ActionCreateSnapshotRequest Body { get; init; }
}
