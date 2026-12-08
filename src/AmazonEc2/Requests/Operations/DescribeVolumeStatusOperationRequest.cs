using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeVolumeStatus operation.
/// </summary>
public sealed record DescribeVolumeStatusOperationRequest
{
    public required ActionDescribeVolumeStatusRequest Body { get; init; }
}
