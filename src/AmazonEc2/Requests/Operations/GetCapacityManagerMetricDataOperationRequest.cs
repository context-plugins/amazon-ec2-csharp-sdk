using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetCapacityManagerMetricData operation.
/// </summary>
public sealed record GetCapacityManagerMetricDataOperationRequest
{
    public required ActionGetCapacityManagerMetricDataRequest Body { get; init; }
}
