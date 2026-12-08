using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcEndpointApi;

/// <summary>
/// The inputs of the ModifyVpcEndpoint operation.
/// </summary>
public sealed record ModifyVpcEndpointOperationRequest
{
    public required ActionModifyVpcEndpointRequest Body { get; init; }
}
