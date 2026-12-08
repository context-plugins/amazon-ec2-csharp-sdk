using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the CancelBundleTask operation.
/// </summary>
public sealed record CancelBundleTaskOperationRequest
{
    public required ActionCancelBundleTaskRequest Body { get; init; }
}
