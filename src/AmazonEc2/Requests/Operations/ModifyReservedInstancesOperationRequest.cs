using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyReservedInstances operation.
/// </summary>
public sealed record ModifyReservedInstancesOperationRequest
{
    public required ActionModifyReservedInstancesRequest Body { get; init; }
}
