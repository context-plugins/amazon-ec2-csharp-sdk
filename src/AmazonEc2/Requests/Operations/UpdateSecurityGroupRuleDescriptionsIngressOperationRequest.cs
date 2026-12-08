using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the UpdateSecurityGroupRuleDescriptionsIngress operation.
/// </summary>
public sealed record UpdateSecurityGroupRuleDescriptionsIngressOperationRequest
{
    public required ActionUpdateSecurityGroupRuleDescriptionsIngressRequest Body { get; init; }
}
