using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeExportTasks operation.
/// </summary>
public sealed record DescribeExportTasksOperationRequest
{
    public required ActionDescribeExportTasksRequest Body { get; init; }
}
