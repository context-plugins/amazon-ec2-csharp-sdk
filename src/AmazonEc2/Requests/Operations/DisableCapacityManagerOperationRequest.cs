using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DisableCapacityManager operation.
/// </summary>
public sealed record DisableCapacityManagerOperationRequest
{
    public required ActionDisableCapacityManagerRequest Body { get; init; }
}
