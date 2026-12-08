using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the UpdateSecurityGroupRuleDescriptionsEgress operation.
/// </summary>
public sealed record UpdateSecurityGroupRuleDescriptionsEgressOperationRequest
{
    public required ActionUpdateSecurityGroupRuleDescriptionsEgressRequest Body { get; init; }
}
