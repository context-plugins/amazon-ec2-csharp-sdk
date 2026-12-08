using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyVpcEndpointServicePermissions operation.
/// </summary>
public sealed record ModifyVpcEndpointServicePermissionsOperationRequest
{
    public required ActionModifyVpcEndpointServicePermissionsRequest Body { get; init; }
}
