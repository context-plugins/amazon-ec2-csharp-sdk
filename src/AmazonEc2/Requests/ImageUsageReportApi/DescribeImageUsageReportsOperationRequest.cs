using AmazonEc2.Models;

namespace AmazonEc2.Requests.ImageUsageReportApi;

/// <summary>
/// The inputs of the DescribeImageUsageReports operation.
/// </summary>
public sealed record DescribeImageUsageReportsOperationRequest
{
    public required ActionDescribeImageUsageReportsRequest Body { get; init; }
}
