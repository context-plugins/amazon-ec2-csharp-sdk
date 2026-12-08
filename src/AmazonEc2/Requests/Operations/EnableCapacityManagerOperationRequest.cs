using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the EnableCapacityManager operation.
/// </summary>
public sealed record EnableCapacityManagerOperationRequest
{
    public required ActionEnableCapacityManagerRequest Body { get; init; }
}
