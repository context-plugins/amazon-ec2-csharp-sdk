using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the CancelImportTask operation.
/// </summary>
public sealed record CancelImportTaskOperationRequest
{
    public required ActionCancelImportTaskRequest Body { get; init; }
}
