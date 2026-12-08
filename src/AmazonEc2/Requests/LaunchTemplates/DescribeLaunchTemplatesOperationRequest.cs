using AmazonEc2.Models;

namespace AmazonEc2.Requests.LaunchTemplates;

/// <summary>
/// The inputs of the DescribeLaunchTemplates operation.
/// </summary>
public sealed record DescribeLaunchTemplatesOperationRequest
{
    public required ActionDescribeLaunchTemplatesRequest Body { get; init; }
}
