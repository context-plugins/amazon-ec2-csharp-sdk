using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the CreateReplaceRootVolumeTask operation.
/// </summary>
public sealed record CreateReplaceRootVolumeTaskOperationRequest
{
    public required ActionCreateReplaceRootVolumeTaskRequest Body { get; init; }
}
