using AmazonEc2.Models;

namespace AmazonEc2.Requests.FlowLogApi;

/// <summary>
/// The inputs of the CreateFlowLogs operation.
/// </summary>
public sealed record CreateFlowLogsOperationRequest
{
    public required ActionCreateFlowLogsRequest Body { get; init; }
}
