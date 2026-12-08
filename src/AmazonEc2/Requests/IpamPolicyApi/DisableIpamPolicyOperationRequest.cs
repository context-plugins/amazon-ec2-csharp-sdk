using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamPolicyApi;

/// <summary>
/// The inputs of the DisableIpamPolicy operation.
/// </summary>
public sealed record DisableIpamPolicyOperationRequest
{
    public required ActionDisableIpamPolicyRequest Body { get; init; }
}
