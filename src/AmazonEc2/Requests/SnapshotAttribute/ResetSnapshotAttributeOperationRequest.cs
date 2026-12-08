using AmazonEc2.Models;

namespace AmazonEc2.Requests.SnapshotAttribute;

/// <summary>
/// The inputs of the ResetSnapshotAttribute operation.
/// </summary>
public sealed record ResetSnapshotAttributeOperationRequest
{
    public required ActionResetSnapshotAttributeRequest Body { get; init; }
}
