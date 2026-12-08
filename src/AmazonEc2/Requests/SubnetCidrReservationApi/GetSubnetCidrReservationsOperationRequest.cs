using AmazonEc2.Models;

namespace AmazonEc2.Requests.SubnetCidrReservationApi;

/// <summary>
/// The inputs of the GetSubnetCidrReservations operation.
/// </summary>
public sealed record GetSubnetCidrReservationsOperationRequest
{
    public required ActionGetSubnetCidrReservationsRequest Body { get; init; }
}
