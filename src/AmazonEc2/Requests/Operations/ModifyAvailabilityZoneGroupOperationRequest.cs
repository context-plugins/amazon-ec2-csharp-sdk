using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyAvailabilityZoneGroup operation.
/// </summary>
public sealed record ModifyAvailabilityZoneGroupOperationRequest
{
    public required ActionModifyAvailabilityZoneGroupRequest Body { get; init; }
}
