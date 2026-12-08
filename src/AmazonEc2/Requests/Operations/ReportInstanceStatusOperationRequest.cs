using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ReportInstanceStatus operation.
/// </summary>
public sealed record ReportInstanceStatusOperationRequest
{
    public required ActionReportInstanceStatusRequest Body { get; init; }
}
