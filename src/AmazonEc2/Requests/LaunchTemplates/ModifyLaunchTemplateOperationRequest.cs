using AmazonEc2.Models;

namespace AmazonEc2.Requests.LaunchTemplates;

/// <summary>
/// The inputs of the ModifyLaunchTemplate operation.
/// </summary>
public sealed record ModifyLaunchTemplateOperationRequest
{
    public required ActionModifyLaunchTemplateRequest Body { get; init; }
}
