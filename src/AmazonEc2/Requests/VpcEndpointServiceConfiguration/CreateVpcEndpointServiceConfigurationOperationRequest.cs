using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcEndpointServiceConfiguration;

/// <summary>
/// The inputs of the CreateVpcEndpointServiceConfiguration operation.
/// </summary>
public sealed record CreateVpcEndpointServiceConfigurationOperationRequest
{
    public required ActionCreateVpcEndpointServiceConfigurationRequest Body { get; init; }
}
