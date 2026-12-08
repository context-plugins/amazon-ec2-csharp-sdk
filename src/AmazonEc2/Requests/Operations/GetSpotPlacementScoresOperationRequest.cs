using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetSpotPlacementScores operation.
/// </summary>
public sealed record GetSpotPlacementScoresOperationRequest
{
    public required ActionGetSpotPlacementScoresRequest Body { get; init; }
}
