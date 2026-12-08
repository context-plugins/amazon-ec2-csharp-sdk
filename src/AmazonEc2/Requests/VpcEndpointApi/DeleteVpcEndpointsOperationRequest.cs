using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcEndpointApi;

/// <summary>
/// The inputs of the DeleteVpcEndpoints operation.
/// </summary>
public sealed record DeleteVpcEndpointsOperationRequest
{
    public required ActionDeleteVpcEndpointsRequest Body { get; init; }
}
