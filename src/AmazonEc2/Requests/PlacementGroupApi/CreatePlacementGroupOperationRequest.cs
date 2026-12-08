using AmazonEc2.Models;

namespace AmazonEc2.Requests.PlacementGroupApi;

/// <summary>
/// The inputs of the CreatePlacementGroup operation.
/// </summary>
public sealed record CreatePlacementGroupOperationRequest
{
    public required ActionCreatePlacementGroupRequest Body { get; init; }
}
