using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeSnapshotTierStatus operation.
/// </summary>
public sealed record DescribeSnapshotTierStatusOperationRequest
{
    public required ActionDescribeSnapshotTierStatusRequest Body { get; init; }
}
