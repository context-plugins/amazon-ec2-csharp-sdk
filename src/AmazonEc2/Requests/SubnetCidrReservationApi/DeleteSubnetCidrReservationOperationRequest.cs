using AmazonEc2.Models;

namespace AmazonEc2.Requests.SubnetCidrReservationApi;

/// <summary>
/// The inputs of the DeleteSubnetCidrReservation operation.
/// </summary>
public sealed record DeleteSubnetCidrReservationOperationRequest
{
    public required ActionDeleteSubnetCidrReservationRequest Body { get; init; }
}
