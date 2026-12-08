using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the RevokeSecurityGroupIngress operation.
/// </summary>
public sealed record RevokeSecurityGroupIngressOperationRequest
{
    public required ActionRevokeSecurityGroupIngressRequest Body { get; init; }
}
