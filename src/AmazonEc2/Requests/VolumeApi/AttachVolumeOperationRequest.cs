using AmazonEc2.Models;

namespace AmazonEc2.Requests.VolumeApi;

/// <summary>
/// The inputs of the AttachVolume operation.
/// </summary>
public sealed record AttachVolumeOperationRequest
{
    public required ActionAttachVolumeRequest Body { get; init; }
}
