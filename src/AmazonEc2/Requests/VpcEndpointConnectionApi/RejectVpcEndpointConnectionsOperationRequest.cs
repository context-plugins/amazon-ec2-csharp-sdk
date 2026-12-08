using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcEndpointConnectionApi;

/// <summary>
/// The inputs of the RejectVpcEndpointConnections operation.
/// </summary>
public sealed record RejectVpcEndpointConnectionsOperationRequest
{
    public required ActionRejectVpcEndpointConnectionsRequest Body { get; init; }
}
