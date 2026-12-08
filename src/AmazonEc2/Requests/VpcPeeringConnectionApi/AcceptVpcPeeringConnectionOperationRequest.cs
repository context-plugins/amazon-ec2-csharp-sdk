using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcPeeringConnectionApi;

/// <summary>
/// The inputs of the AcceptVpcPeeringConnection operation.
/// </summary>
public sealed record AcceptVpcPeeringConnectionOperationRequest
{
    public required ActionAcceptVpcPeeringConnectionRequest Body { get; init; }
}
