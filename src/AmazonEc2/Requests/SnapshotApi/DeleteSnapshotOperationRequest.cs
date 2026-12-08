using AmazonEc2.Models;

namespace AmazonEc2.Requests.SnapshotApi;

/// <summary>
/// The inputs of the DeleteSnapshot operation.
/// </summary>
public sealed record DeleteSnapshotOperationRequest
{
    public required ActionDeleteSnapshotRequest Body { get; init; }
}
