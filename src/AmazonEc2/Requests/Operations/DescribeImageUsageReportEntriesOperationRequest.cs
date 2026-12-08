using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeImageUsageReportEntries operation.
/// </summary>
public sealed record DescribeImageUsageReportEntriesOperationRequest
{
    public required ActionDescribeImageUsageReportEntriesRequest Body { get; init; }
}
