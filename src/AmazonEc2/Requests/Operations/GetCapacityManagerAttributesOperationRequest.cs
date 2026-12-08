using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetCapacityManagerAttributes operation.
/// </summary>
public sealed record GetCapacityManagerAttributesOperationRequest
{
    public required ActionGetCapacityManagerAttributesRequest Body { get; init; }
}
