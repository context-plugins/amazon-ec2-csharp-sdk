using AmazonEc2.Models;

namespace AmazonEc2.Requests.SnapshotApi;

/// <summary>
/// The inputs of the DescribeSnapshots operation.
/// </summary>
public sealed record DescribeSnapshotsOperationRequest
{
    public required ActionDescribeSnapshotsRequest Body { get; init; }
}
