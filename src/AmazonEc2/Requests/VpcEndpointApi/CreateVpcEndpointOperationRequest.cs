using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcEndpointApi;

/// <summary>
/// The inputs of the CreateVpcEndpoint operation.
/// </summary>
public sealed record CreateVpcEndpointOperationRequest
{
    public required ActionCreateVpcEndpointRequest Body { get; init; }
}
