using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamPolicyApi;

/// <summary>
/// The inputs of the DeleteIpamPolicy operation.
/// </summary>
public sealed record DeleteIpamPolicyOperationRequest
{
    public required ActionDeleteIpamPolicyRequest Body { get; init; }
}
