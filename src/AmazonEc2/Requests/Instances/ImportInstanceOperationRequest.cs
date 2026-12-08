using AmazonEc2.Models;

namespace AmazonEc2.Requests.Instances;

/// <summary>
/// The inputs of the ImportInstance operation.
/// </summary>
public sealed record ImportInstanceOperationRequest
{
    public required ActionImportInstanceRequest Body { get; init; }
}
