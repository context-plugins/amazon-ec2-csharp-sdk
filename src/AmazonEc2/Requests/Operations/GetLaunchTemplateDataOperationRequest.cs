using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetLaunchTemplateData operation.
/// </summary>
public sealed record GetLaunchTemplateDataOperationRequest
{
    public required ActionGetLaunchTemplateDataRequest Body { get; init; }
}
