using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ResetAddressAttribute operation.
/// </summary>
public sealed record ResetAddressAttributeOperationRequest
{
    public required ActionResetAddressAttributeRequest Body { get; init; }
}
