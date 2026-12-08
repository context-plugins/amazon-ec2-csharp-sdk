using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamPolicyApi;

/// <summary>
/// The inputs of the DescribeIpamPolicies operation.
/// </summary>
public sealed record DescribeIpamPoliciesOperationRequest
{
    public required ActionDescribeIpamPoliciesRequest Body { get; init; }
}
