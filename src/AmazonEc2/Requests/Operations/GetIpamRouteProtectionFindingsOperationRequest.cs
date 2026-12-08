using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetIpamRouteProtectionFindings operation.
/// </summary>
public sealed record GetIpamRouteProtectionFindingsOperationRequest
{
    public required ActionGetIpamRouteProtectionFindingsRequest Body { get; init; }
}
