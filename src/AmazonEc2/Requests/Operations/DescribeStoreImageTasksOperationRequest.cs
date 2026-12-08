using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeStoreImageTasks operation.
/// </summary>
public sealed record DescribeStoreImageTasksOperationRequest
{
    public required ActionDescribeStoreImageTasksRequest Body { get; init; }
}
