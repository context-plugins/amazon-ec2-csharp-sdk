using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeBundleTasks operation.
/// </summary>
public sealed record DescribeBundleTasksOperationRequest
{
    public required ActionDescribeBundleTasksRequest Body { get; init; }
}
