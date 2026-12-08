using AmazonEc2.Models;

namespace AmazonEc2.Requests.VolumeApi;

/// <summary>
/// The inputs of the DeleteVolume operation.
/// </summary>
public sealed record DeleteVolumeOperationRequest
{
    public required ActionDeleteVolumeRequest Body { get; init; }
}
