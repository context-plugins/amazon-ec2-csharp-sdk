using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcEndpointServiceConfiguration;

/// <summary>
/// The inputs of the DeleteVpcEndpointServiceConfigurations operation.
/// </summary>
public sealed record DeleteVpcEndpointServiceConfigurationsOperationRequest
{
    public required ActionDeleteVpcEndpointServiceConfigurationsRequest Body { get; init; }
}
