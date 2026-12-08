using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the CreateInstanceExportTask operation.
/// </summary>
public sealed record CreateInstanceExportTaskOperationRequest
{
    public required ActionCreateInstanceExportTaskRequest Body { get; init; }
}
