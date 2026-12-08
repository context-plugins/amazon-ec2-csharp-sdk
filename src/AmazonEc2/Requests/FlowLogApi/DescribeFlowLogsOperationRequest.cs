using AmazonEc2.Models;

namespace AmazonEc2.Requests.FlowLogApi;

/// <summary>
/// The inputs of the DescribeFlowLogs operation.
/// </summary>
public sealed record DescribeFlowLogsOperationRequest
{
    public required ActionDescribeFlowLogsRequest Body { get; init; }
}
