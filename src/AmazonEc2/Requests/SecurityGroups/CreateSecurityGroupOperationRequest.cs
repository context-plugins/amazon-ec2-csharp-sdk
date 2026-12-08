using AmazonEc2.Models;

namespace AmazonEc2.Requests.SecurityGroups;

/// <summary>
/// The inputs of the CreateSecurityGroup operation.
/// </summary>
public sealed record CreateSecurityGroupOperationRequest
{
    public required ActionCreateSecurityGroupRequest Body { get; init; }
}
