using AmazonEc2.Models;

namespace AmazonEc2.Requests.PlacementGroupApi;

/// <summary>
/// The inputs of the DescribePlacementGroups operation.
/// </summary>
public sealed record DescribePlacementGroupsOperationRequest
{
    public required ActionDescribePlacementGroupsRequest Body { get; init; }
}
