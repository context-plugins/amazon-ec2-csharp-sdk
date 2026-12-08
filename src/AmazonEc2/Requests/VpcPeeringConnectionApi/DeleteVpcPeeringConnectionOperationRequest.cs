using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcPeeringConnectionApi;

/// <summary>
/// The inputs of the DeleteVpcPeeringConnection operation.
/// </summary>
public sealed record DeleteVpcPeeringConnectionOperationRequest
{
    public required ActionDeleteVpcPeeringConnectionRequest Body { get; init; }
}
