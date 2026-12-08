using AmazonEc2.Models;

namespace AmazonEc2.Requests.SnapshotApi;

/// <summary>
/// The inputs of the ImportSnapshot operation.
/// </summary>
public sealed record ImportSnapshotOperationRequest
{
    public required ActionImportSnapshotRequest Body { get; init; }
}
