using AmazonEc2.Models;

namespace AmazonEc2.Requests.InstanceConnectEndpoint;

/// <summary>
/// The inputs of the DeleteInstanceConnectEndpoint operation.
/// </summary>
public sealed record DeleteInstanceConnectEndpointOperationRequest
{
    public required ActionDeleteInstanceConnectEndpointRequest Body { get; init; }
}
