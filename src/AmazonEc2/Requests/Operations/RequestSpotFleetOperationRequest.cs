using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the RequestSpotFleet operation.
/// </summary>
public sealed record RequestSpotFleetOperationRequest
{
    public required ActionRequestSpotFleetRequest Body { get; init; }
}
