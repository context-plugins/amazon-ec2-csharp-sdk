using AmazonEc2.Models;

namespace AmazonEc2.Requests.VolumeApi;

/// <summary>
/// The inputs of the DetachVolume operation.
/// </summary>
public sealed record DetachVolumeOperationRequest
{
    public required ActionDetachVolumeRequest Body { get; init; }
}
