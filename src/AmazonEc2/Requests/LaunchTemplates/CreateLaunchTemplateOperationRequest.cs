using AmazonEc2.Models;

namespace AmazonEc2.Requests.LaunchTemplates;

/// <summary>
/// The inputs of the CreateLaunchTemplate operation.
/// </summary>
public sealed record CreateLaunchTemplateOperationRequest
{
    public required ActionCreateLaunchTemplateRequest Body { get; init; }
}
