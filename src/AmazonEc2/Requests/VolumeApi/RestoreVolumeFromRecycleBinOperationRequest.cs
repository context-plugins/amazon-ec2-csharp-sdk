using AmazonEc2.Models;

namespace AmazonEc2.Requests.VolumeApi;

/// <summary>
/// The inputs of the RestoreVolumeFromRecycleBin operation.
/// </summary>
public sealed record RestoreVolumeFromRecycleBinOperationRequest
{
    public required ActionRestoreVolumeFromRecycleBinRequest Body { get; init; }
}
