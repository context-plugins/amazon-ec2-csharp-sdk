using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the AuthorizeSecurityGroupEgress operation.
/// </summary>
public sealed record AuthorizeSecurityGroupEgressOperationRequest
{
    public required ActionAuthorizeSecurityGroupEgressRequest Body { get; init; }
}
