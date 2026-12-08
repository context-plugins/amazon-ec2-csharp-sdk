using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyVpcPeeringConnectionOptions operation.
/// </summary>
public sealed record ModifyVpcPeeringConnectionOptionsOperationRequest
{
    public required ActionModifyVpcPeeringConnectionOptionsRequest Body { get; init; }
}
