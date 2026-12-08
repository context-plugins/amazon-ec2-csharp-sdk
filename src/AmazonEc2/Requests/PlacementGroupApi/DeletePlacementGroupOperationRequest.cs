using AmazonEc2.Models;

namespace AmazonEc2.Requests.PlacementGroupApi;

/// <summary>
/// The inputs of the DeletePlacementGroup operation.
/// </summary>
public sealed record DeletePlacementGroupOperationRequest
{
    public required ActionDeletePlacementGroupRequest Body { get; init; }
}
