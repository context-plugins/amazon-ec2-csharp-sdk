using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the EnableReachabilityAnalyzerOrganizationSharing operation.
/// </summary>
public sealed record EnableReachabilityAnalyzerOrganizationSharingOperationRequest
{
    public required ActionEnableReachabilityAnalyzerOrganizationSharingRequest Body { get; init; }
}
