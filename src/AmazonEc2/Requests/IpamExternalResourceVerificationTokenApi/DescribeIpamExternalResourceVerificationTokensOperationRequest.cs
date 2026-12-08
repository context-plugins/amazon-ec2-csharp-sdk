using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamExternalResourceVerificationTokenApi;

/// <summary>
/// The inputs of the DescribeIpamExternalResourceVerificationTokens operation.
/// </summary>
public sealed record DescribeIpamExternalResourceVerificationTokensOperationRequest
{
    public required ActionDescribeIpamExternalResourceVerificationTokensRequest Body { get; init; }
}
