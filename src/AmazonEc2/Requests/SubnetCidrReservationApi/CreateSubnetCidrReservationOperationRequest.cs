using AmazonEc2.Models;

namespace AmazonEc2.Requests.SubnetCidrReservationApi;

/// <summary>
/// The inputs of the CreateSubnetCidrReservation operation.
/// </summary>
public sealed record CreateSubnetCidrReservationOperationRequest
{
    public required ActionCreateSubnetCidrReservationRequest Body { get; init; }
}
