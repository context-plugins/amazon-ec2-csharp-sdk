using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetIpamPolicyOrganizationTargets operation.
/// </summary>
public sealed record GetIpamPolicyOrganizationTargetsOperationRequest
{
    public required ActionGetIpamPolicyOrganizationTargetsRequest Body { get; init; }
}
