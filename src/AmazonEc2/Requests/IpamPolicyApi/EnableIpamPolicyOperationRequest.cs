using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamPolicyApi;

/// <summary>
/// The inputs of the EnableIpamPolicy operation.
/// </summary>
public sealed record EnableIpamPolicyOperationRequest
{
    public required ActionEnableIpamPolicyRequest Body { get; init; }
}
