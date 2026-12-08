using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the MonitorInstances operation.
/// </summary>
public sealed record MonitorInstancesOperationRequest
{
    public required ActionMonitorInstancesRequest Body { get; init; }
}
