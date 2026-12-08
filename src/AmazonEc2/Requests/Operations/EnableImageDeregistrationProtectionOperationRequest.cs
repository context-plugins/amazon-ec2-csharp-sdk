using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the EnableImageDeregistrationProtection operation.
/// </summary>
public sealed record EnableImageDeregistrationProtectionOperationRequest
{
    public required ActionEnableImageDeregistrationProtectionRequest Body { get; init; }
}
