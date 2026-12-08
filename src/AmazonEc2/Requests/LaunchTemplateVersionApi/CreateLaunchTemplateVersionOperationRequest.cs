using AmazonEc2.Models;

namespace AmazonEc2.Requests.LaunchTemplateVersionApi;

/// <summary>
/// The inputs of the CreateLaunchTemplateVersion operation.
/// </summary>
public sealed record CreateLaunchTemplateVersionOperationRequest
{
    public required ActionCreateLaunchTemplateVersionRequest Body { get; init; }
}
