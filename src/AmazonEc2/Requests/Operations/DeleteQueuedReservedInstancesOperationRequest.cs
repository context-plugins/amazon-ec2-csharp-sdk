using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DeleteQueuedReservedInstances operation.
/// </summary>
public sealed record DeleteQueuedReservedInstancesOperationRequest
{
    public required ActionDeleteQueuedReservedInstancesRequest Body { get; init; }
}
