using AmazonEc2.Models;

namespace AmazonEc2.Requests.InstanceConnectEndpoint;

/// <summary>
/// The inputs of the CreateInstanceConnectEndpoint operation.
/// </summary>
public sealed record CreateInstanceConnectEndpointOperationRequest
{
    public required ActionCreateInstanceConnectEndpointRequest Body { get; init; }
}
