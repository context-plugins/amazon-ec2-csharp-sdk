using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the AuthorizeSecurityGroupIngress operation.
/// </summary>
public sealed record AuthorizeSecurityGroupIngressOperationRequest
{
    public required ActionAuthorizeSecurityGroupIngressRequest Body { get; init; }
}
