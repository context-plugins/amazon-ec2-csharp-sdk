using AmazonEc2.Models;

namespace AmazonEc2.Requests.VolumeApi;

/// <summary>
/// The inputs of the ListVolumesInRecycleBin operation.
/// </summary>
public sealed record ListVolumesInRecycleBinOperationRequest
{
    public required ActionListVolumesInRecycleBinRequest Body { get; init; }
}
