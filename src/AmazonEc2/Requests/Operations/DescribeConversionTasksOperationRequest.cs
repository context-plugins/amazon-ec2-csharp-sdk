using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeConversionTasks operation.
/// </summary>
public sealed record DescribeConversionTasksOperationRequest
{
    public required ActionDescribeConversionTasksRequest Body { get; init; }
}
