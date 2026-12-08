using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeVolumeAttribute operation.
/// </summary>
public sealed record DescribeVolumeAttributeOperationRequest
{
    public required ActionDescribeVolumeAttributeRequest Body { get; init; }
}
