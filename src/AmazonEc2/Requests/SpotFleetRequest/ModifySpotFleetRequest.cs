using AmazonEc2.Models;

namespace AmazonEc2.Requests.SpotFleetRequest;

/// <summary>
/// The inputs of the ModifySpotFleetRequest operation.
/// </summary>
public sealed record ModifySpotFleetRequest
{
    public required ActionModifySpotFleetRequestRequest Body { get; init; }
}
