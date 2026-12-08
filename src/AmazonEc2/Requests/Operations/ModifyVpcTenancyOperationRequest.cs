using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyVpcTenancy operation.
/// </summary>
public sealed record ModifyVpcTenancyOperationRequest
{
    public required ActionModifyVpcTenancyRequest Body { get; init; }
}
