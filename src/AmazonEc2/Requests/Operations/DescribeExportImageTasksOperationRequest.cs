using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeExportImageTasks operation.
/// </summary>
public sealed record DescribeExportImageTasksOperationRequest
{
    public required ActionDescribeExportImageTasksRequest Body { get; init; }
}
