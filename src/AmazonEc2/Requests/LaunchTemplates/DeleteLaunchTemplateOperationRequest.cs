using AmazonEc2.Models;

namespace AmazonEc2.Requests.LaunchTemplates;

/// <summary>
/// The inputs of the DeleteLaunchTemplate operation.
/// </summary>
public sealed record DeleteLaunchTemplateOperationRequest
{
    public required ActionDeleteLaunchTemplateRequest Body { get; init; }
}
