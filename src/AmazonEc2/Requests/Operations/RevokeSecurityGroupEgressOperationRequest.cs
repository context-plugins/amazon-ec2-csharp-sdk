using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the RevokeSecurityGroupEgress operation.
/// </summary>
public sealed record RevokeSecurityGroupEgressOperationRequest
{
    public required ActionRevokeSecurityGroupEgressRequest Body { get; init; }
}
