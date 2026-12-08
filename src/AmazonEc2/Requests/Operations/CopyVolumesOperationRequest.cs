using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the CopyVolumes operation.
/// </summary>
public sealed record CopyVolumesOperationRequest
{
    public required ActionCopyVolumesRequest Body { get; init; }
}
