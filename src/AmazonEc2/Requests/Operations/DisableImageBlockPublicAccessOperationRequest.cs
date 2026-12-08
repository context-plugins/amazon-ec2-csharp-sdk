using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DisableImageBlockPublicAccess operation.
/// </summary>
public sealed record DisableImageBlockPublicAccessOperationRequest
{
    public required ActionDisableImageBlockPublicAccessRequest Body { get; init; }
}
