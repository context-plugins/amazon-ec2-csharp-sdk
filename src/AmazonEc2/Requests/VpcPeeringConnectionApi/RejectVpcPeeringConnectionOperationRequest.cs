using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcPeeringConnectionApi;

/// <summary>
/// The inputs of the RejectVpcPeeringConnection operation.
/// </summary>
public sealed record RejectVpcPeeringConnectionOperationRequest
{
    public required ActionRejectVpcPeeringConnectionRequest Body { get; init; }
}
