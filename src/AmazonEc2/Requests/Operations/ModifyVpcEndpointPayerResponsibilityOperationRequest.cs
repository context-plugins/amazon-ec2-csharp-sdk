using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyVpcEndpointPayerResponsibility operation.
/// </summary>
public sealed record ModifyVpcEndpointPayerResponsibilityOperationRequest
{
    public required ActionModifyVpcEndpointPayerResponsibilityRequest Body { get; init; }
}
