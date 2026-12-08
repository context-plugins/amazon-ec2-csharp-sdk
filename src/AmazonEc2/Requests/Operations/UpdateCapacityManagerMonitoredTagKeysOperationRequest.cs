using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the UpdateCapacityManagerMonitoredTagKeys operation.
/// </summary>
public sealed record UpdateCapacityManagerMonitoredTagKeysOperationRequest
{
    public required ActionUpdateCapacityManagerMonitoredTagKeysRequest Body { get; init; }
}
