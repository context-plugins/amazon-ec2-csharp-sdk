using AmazonEc2.Models;

namespace AmazonEc2.Requests.VolumeApi;

/// <summary>
/// The inputs of the DescribeVolumes operation.
/// </summary>
public sealed record DescribeVolumesOperationRequest
{
    public required ActionDescribeVolumesRequest Body { get; init; }
}
