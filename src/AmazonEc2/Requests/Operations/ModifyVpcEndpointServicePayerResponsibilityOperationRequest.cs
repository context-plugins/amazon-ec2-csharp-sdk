using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyVpcEndpointServicePayerResponsibility operation.
/// </summary>
public sealed record ModifyVpcEndpointServicePayerResponsibilityOperationRequest
{
    public required ActionModifyVpcEndpointServicePayerResponsibilityRequest Body { get; init; }
}
