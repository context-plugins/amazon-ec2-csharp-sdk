using AmazonEc2.Models;

namespace AmazonEc2.Requests.FlowLogApi;

/// <summary>
/// The inputs of the DeleteFlowLogs operation.
/// </summary>
public sealed record DeleteFlowLogsOperationRequest
{
    public required ActionDeleteFlowLogsRequest Body { get; init; }
}
