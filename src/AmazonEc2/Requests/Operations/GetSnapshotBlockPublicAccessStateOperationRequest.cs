using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetSnapshotBlockPublicAccessState operation.
/// </summary>
public sealed record GetSnapshotBlockPublicAccessStateOperationRequest
{
    public required ActionGetSnapshotBlockPublicAccessStateRequest Body { get; init; }
}
