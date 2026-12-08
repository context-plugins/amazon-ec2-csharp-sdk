using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifySnapshotTier operation.
/// </summary>
public sealed record ModifySnapshotTierOperationRequest
{
    public required ActionModifySnapshotTierRequest Body { get; init; }
}
