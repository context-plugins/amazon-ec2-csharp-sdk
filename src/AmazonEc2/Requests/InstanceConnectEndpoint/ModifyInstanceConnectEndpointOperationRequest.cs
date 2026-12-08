using AmazonEc2.Models;

namespace AmazonEc2.Requests.InstanceConnectEndpoint;

/// <summary>
/// The inputs of the ModifyInstanceConnectEndpoint operation.
/// </summary>
public sealed record ModifyInstanceConnectEndpointOperationRequest
{
    public required ActionModifyInstanceConnectEndpointRequest Body { get; init; }
}
