using AmazonEc2.Models;

namespace AmazonEc2.Requests.ImageUsageReportApi;

/// <summary>
/// The inputs of the CreateImageUsageReport operation.
/// </summary>
public sealed record CreateImageUsageReportOperationRequest
{
    public required ActionCreateImageUsageReportRequest Body { get; init; }
}
