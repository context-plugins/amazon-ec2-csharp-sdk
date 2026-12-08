using AmazonEc2.Models;

namespace AmazonEc2.Requests.SnapshotAttribute;

/// <summary>
/// The inputs of the DescribeSnapshotAttribute operation.
/// </summary>
public sealed record DescribeSnapshotAttributeOperationRequest
{
    public required ActionDescribeSnapshotAttributeRequest Body { get; init; }
}
