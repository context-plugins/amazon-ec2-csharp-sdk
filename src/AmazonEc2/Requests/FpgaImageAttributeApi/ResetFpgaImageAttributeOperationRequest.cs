using AmazonEc2.Models;

namespace AmazonEc2.Requests.FpgaImageAttributeApi;

/// <summary>
/// The inputs of the ResetFpgaImageAttribute operation.
/// </summary>
public sealed record ResetFpgaImageAttributeOperationRequest
{
    public required ActionResetFpgaImageAttributeRequest Body { get; init; }
}
