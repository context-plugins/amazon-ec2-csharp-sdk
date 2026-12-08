using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetCapacityManagerMonitoredTagKeys operation.
/// </summary>
public sealed record GetCapacityManagerMonitoredTagKeysOperationRequest
{
    public required ActionGetCapacityManagerMonitoredTagKeysRequest Body { get; init; }
}
