using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the CopySnapshot operation.
/// </summary>
public sealed record CopySnapshotOperationRequest
{
    public required ActionCopySnapshotRequest Body { get; init; }
}
