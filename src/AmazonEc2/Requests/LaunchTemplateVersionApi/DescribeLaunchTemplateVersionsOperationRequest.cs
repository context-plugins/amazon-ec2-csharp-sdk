using AmazonEc2.Models;

namespace AmazonEc2.Requests.LaunchTemplateVersionApi;

/// <summary>
/// The inputs of the DescribeLaunchTemplateVersions operation.
/// </summary>
public sealed record DescribeLaunchTemplateVersionsOperationRequest
{
    public required ActionDescribeLaunchTemplateVersionsRequest Body { get; init; }
}
