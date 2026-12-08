using AmazonEc2.Models;

namespace AmazonEc2.Requests.InstanceAttributeApi;

/// <summary>
/// The inputs of the ResetInstanceAttribute operation.
/// </summary>
public sealed record ResetInstanceAttributeOperationRequest
{
    public required ActionResetInstanceAttributeRequest Body { get; init; }
}
