using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the CreateStoreImageTask operation.
/// </summary>
public sealed record CreateStoreImageTaskOperationRequest
{
    public required ActionCreateStoreImageTaskRequest Body { get; init; }
}
