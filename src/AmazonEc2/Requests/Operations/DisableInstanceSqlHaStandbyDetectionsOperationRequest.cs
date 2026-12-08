using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DisableInstanceSqlHaStandbyDetections operation.
/// </summary>
public sealed record DisableInstanceSqlHaStandbyDetectionsOperationRequest
{
    public required ActionDisableInstanceSqlHaStandbyDetectionsRequest Body { get; init; }
}
