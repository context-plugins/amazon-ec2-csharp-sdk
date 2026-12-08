using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeImportImageTasks operation.
/// </summary>
public sealed record DescribeImportImageTasksOperationRequest
{
    public required ActionDescribeImportImageTasksRequest Body { get; init; }
}
