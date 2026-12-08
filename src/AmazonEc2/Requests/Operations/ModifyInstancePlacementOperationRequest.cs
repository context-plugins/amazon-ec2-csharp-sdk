using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyInstancePlacement operation.
/// </summary>
public sealed record ModifyInstancePlacementOperationRequest
{
    public required ActionModifyInstancePlacementRequest Body { get; init; }
}
