using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcBlockPublicAccessExclusionApi;

/// <summary>
/// The inputs of the DescribeVpcBlockPublicAccessExclusions operation.
/// </summary>
public sealed record DescribeVpcBlockPublicAccessExclusionsOperationRequest
{
    public required ActionDescribeVpcBlockPublicAccessExclusionsRequest Body { get; init; }
}
