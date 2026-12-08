using AmazonEc2.Models;

namespace AmazonEc2.Requests.SecurityGroups;

/// <summary>
/// The inputs of the AuthorizeSecurityGroupIngress2 operation.
/// </summary>
public sealed record AuthorizeSecurityGroupIngress2Request
{
    public required ActionAuthorizeSecurityGroupIngressRequest Body { get; init; }
}
