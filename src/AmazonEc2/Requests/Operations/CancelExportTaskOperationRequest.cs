using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the CancelExportTask operation.
/// </summary>
public sealed record CancelExportTaskOperationRequest
{
    public required ActionCancelExportTaskRequest Body { get; init; }
}
