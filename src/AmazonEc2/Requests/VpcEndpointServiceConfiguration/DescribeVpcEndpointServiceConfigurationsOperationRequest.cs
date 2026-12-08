using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcEndpointServiceConfiguration;

/// <summary>
/// The inputs of the DescribeVpcEndpointServiceConfigurations operation.
/// </summary>
public sealed record DescribeVpcEndpointServiceConfigurationsOperationRequest
{
    public required ActionDescribeVpcEndpointServiceConfigurationsRequest Body { get; init; }
}
