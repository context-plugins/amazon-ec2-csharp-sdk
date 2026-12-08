using AmazonEc2.Models;

namespace AmazonEc2.Requests.VolumeApi;

/// <summary>
/// The inputs of the ImportVolume operation.
/// </summary>
public sealed record ImportVolumeOperationRequest
{
    public required ActionImportVolumeRequest Body { get; init; }
}
