using AmazonEc2.Models;

namespace AmazonEc2.Requests.CapacityManagerDataExport;

/// <summary>
/// The inputs of the DeleteCapacityManagerDataExport operation.
/// </summary>
public sealed record DeleteCapacityManagerDataExportOperationRequest
{
    public required ActionDeleteCapacityManagerDataExportRequest Body { get; init; }
}
