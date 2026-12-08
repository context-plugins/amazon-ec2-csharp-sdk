using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeVolumesModifications operation.
/// </summary>
public sealed record DescribeVolumesModificationsOperationRequest
{
    public required ActionDescribeVolumesModificationsRequest Body { get; init; }
}
