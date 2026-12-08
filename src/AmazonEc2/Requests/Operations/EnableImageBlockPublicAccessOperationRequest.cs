using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the EnableImageBlockPublicAccess operation.
/// </summary>
public sealed record EnableImageBlockPublicAccessOperationRequest
{
    public required ActionEnableImageBlockPublicAccessRequest Body { get; init; }
}
