using AmazonEc2.Models;

namespace AmazonEc2.Requests.SnapshotAttribute;

/// <summary>
/// The inputs of the ModifySnapshotAttribute operation.
/// </summary>
public sealed record ModifySnapshotAttributeOperationRequest
{
    public required ActionModifySnapshotAttributeRequest Body { get; init; }
}
