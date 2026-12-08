using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the EnableInstanceSqlHaStandbyDetections operation.
/// </summary>
public sealed record EnableInstanceSqlHaStandbyDetectionsOperationRequest
{
    public required ActionEnableInstanceSqlHaStandbyDetectionsRequest Body { get; init; }
}
