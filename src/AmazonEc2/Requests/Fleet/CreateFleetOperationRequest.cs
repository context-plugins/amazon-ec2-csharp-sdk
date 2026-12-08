using AmazonEc2.Models;

namespace AmazonEc2.Requests.Fleet;

/// <summary>
/// The inputs of the CreateFleet operation.
/// </summary>
public sealed record CreateFleetOperationRequest
{
    public required ActionCreateFleetRequest Body { get; init; }
}
