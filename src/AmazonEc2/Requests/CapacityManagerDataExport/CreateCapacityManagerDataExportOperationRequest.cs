using AmazonEc2.Models;

namespace AmazonEc2.Requests.CapacityManagerDataExport;

/// <summary>
/// The inputs of the CreateCapacityManagerDataExport operation.
/// </summary>
public sealed record CreateCapacityManagerDataExportOperationRequest
{
    public required ActionCreateCapacityManagerDataExportRequest Body { get; init; }
}
