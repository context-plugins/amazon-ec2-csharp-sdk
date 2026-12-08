using AmazonEc2.Models;

namespace AmazonEc2.Requests.ImageUsageReportApi;

/// <summary>
/// The inputs of the DeleteImageUsageReport operation.
/// </summary>
public sealed record DeleteImageUsageReportOperationRequest
{
    public required ActionDeleteImageUsageReportRequest Body { get; init; }
}
