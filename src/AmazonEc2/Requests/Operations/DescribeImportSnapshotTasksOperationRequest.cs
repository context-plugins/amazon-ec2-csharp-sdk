using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeImportSnapshotTasks operation.
/// </summary>
public sealed record DescribeImportSnapshotTasksOperationRequest
{
    public required ActionDescribeImportSnapshotTasksRequest Body { get; init; }
}
