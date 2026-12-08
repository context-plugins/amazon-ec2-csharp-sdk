using AmazonEc2.Models;

namespace AmazonEc2.Requests.Fleet;

/// <summary>
/// The inputs of the DeleteFleets operation.
/// </summary>
public sealed record DeleteFleetsOperationRequest
{
    public required ActionDeleteFleetsRequest Body { get; init; }
}
