using AmazonEc2.Models;

namespace AmazonEc2.Requests.VolumeApi;

/// <summary>
/// The inputs of the ModifyVolume operation.
/// </summary>
public sealed record ModifyVolumeOperationRequest
{
    public required ActionModifyVolumeRequest Body { get; init; }
}
