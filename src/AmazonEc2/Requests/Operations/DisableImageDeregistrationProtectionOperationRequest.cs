using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DisableImageDeregistrationProtection operation.
/// </summary>
public sealed record DisableImageDeregistrationProtectionOperationRequest
{
    public required ActionDisableImageDeregistrationProtectionRequest Body { get; init; }
}
