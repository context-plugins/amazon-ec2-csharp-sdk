using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeLockedSnapshots operation.
/// </summary>
public sealed record DescribeLockedSnapshotsOperationRequest
{
    public required ActionDescribeLockedSnapshotsRequest Body { get; init; }
}
