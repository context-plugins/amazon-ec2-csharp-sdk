using AmazonEc2.Models;

namespace AmazonEc2.Requests.Fleet;

/// <summary>
/// The inputs of the ModifyFleet operation.
/// </summary>
public sealed record ModifyFleetOperationRequest
{
    public required ActionModifyFleetRequest Body { get; init; }
}
