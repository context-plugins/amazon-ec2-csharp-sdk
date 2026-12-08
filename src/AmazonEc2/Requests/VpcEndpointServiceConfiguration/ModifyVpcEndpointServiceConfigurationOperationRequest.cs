using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcEndpointServiceConfiguration;

/// <summary>
/// The inputs of the ModifyVpcEndpointServiceConfiguration operation.
/// </summary>
public sealed record ModifyVpcEndpointServiceConfigurationOperationRequest
{
    public required ActionModifyVpcEndpointServiceConfigurationRequest Body { get; init; }
}
