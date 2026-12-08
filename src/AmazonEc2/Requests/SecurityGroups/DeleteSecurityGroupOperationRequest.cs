using AmazonEc2.Models;

namespace AmazonEc2.Requests.SecurityGroups;

/// <summary>
/// The inputs of the DeleteSecurityGroup operation.
/// </summary>
public sealed record DeleteSecurityGroupOperationRequest
{
    public required ActionDeleteSecurityGroupRequest Body { get; init; }
}
