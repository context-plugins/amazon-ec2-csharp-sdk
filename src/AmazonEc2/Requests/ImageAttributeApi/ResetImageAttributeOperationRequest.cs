using AmazonEc2.Models;

namespace AmazonEc2.Requests.ImageAttributeApi;

/// <summary>
/// The inputs of the ResetImageAttribute operation.
/// </summary>
public sealed record ResetImageAttributeOperationRequest
{
    public required ActionResetImageAttributeRequest Body { get; init; }
}
