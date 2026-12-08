using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the CreateRestoreImageTask operation.
/// </summary>
public sealed record CreateRestoreImageTaskOperationRequest
{
    public required ActionCreateRestoreImageTaskRequest Body { get; init; }
}
