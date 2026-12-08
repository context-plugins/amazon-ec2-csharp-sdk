using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcPeeringConnectionApi;

/// <summary>
/// The inputs of the CreateVpcPeeringConnection operation.
/// </summary>
public sealed record CreateVpcPeeringConnectionOperationRequest
{
    public required ActionCreateVpcPeeringConnectionRequest Body { get; init; }
}
