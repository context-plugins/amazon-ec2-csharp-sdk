using AmazonEc2.Models;

namespace AmazonEc2.Requests.VolumeApi;

/// <summary>
/// The inputs of the CreateVolume operation.
/// </summary>
public sealed record CreateVolumeOperationRequest
{
    public required ActionCreateVolumeRequest Body { get; init; }
}
