using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcEndpointConnectionApi;

/// <summary>
/// The inputs of the AcceptVpcEndpointConnections operation.
/// </summary>
public sealed record AcceptVpcEndpointConnectionsOperationRequest
{
    public required ActionAcceptVpcEndpointConnectionsRequest Body { get; init; }
}
