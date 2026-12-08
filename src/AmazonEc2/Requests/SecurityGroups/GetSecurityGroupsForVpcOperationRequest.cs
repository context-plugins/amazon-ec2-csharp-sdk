using AmazonEc2.Models;

namespace AmazonEc2.Requests.SecurityGroups;

/// <summary>
/// The inputs of the GetSecurityGroupsForVpc operation.
/// </summary>
public sealed record GetSecurityGroupsForVpcOperationRequest
{
    public required ActionGetSecurityGroupsForVpcRequest Body { get; init; }
}
