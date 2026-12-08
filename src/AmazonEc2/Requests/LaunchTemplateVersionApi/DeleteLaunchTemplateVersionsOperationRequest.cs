using AmazonEc2.Models;

namespace AmazonEc2.Requests.LaunchTemplateVersionApi;

/// <summary>
/// The inputs of the DeleteLaunchTemplateVersions operation.
/// </summary>
public sealed record DeleteLaunchTemplateVersionsOperationRequest
{
    public required ActionDeleteLaunchTemplateVersionsRequest Body { get; init; }
}
