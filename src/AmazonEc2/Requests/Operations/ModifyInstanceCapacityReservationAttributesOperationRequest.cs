using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyInstanceCapacityReservationAttributes operation.
/// </summary>
public sealed record ModifyInstanceCapacityReservationAttributesOperationRequest
{
    public required ActionModifyInstanceCapacityReservationAttributesRequest Body { get; init; }
}
