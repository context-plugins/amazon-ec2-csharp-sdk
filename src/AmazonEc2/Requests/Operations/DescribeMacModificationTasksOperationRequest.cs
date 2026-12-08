using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeMacModificationTasks operation.
/// </summary>
public sealed record DescribeMacModificationTasksOperationRequest
{
    public required ActionDescribeMacModificationTasksRequest Body { get; init; }
}
