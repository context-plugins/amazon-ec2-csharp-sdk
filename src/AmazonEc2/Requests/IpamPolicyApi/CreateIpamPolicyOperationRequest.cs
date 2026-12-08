using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamPolicyApi;

/// <summary>
/// The inputs of the CreateIpamPolicy operation.
/// </summary>
public sealed record CreateIpamPolicyOperationRequest
{
    public required ActionCreateIpamPolicyRequest Body { get; init; }
}
