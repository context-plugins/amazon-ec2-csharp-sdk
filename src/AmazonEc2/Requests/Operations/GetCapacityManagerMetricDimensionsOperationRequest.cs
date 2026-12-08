using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetCapacityManagerMetricDimensions operation.
/// </summary>
public sealed record GetCapacityManagerMetricDimensionsOperationRequest
{
    public required ActionGetCapacityManagerMetricDimensionsRequest Body { get; init; }
}
