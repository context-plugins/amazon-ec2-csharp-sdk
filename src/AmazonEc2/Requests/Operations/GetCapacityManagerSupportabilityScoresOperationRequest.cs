using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetCapacityManagerSupportabilityScores operation.
/// </summary>
public sealed record GetCapacityManagerSupportabilityScoresOperationRequest
{
    public required ActionGetCapacityManagerSupportabilityScoresRequest Body { get; init; }
}
