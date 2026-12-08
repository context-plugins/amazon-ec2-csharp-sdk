using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeReplaceRootVolumeTasks operation.
/// </summary>
public sealed record DescribeReplaceRootVolumeTasksOperationRequest
{
    public required ActionDescribeReplaceRootVolumeTasksRequest Body { get; init; }
}
