using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyVerifiedAccessInstanceLoggingConfiguration operation.
/// </summary>
public sealed record ModifyVerifiedAccessInstanceLoggingConfigurationOperationRequest
{
    public required ActionModifyVerifiedAccessInstanceLoggingConfigurationRequest Body { get; init; }
}
