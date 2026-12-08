using AmazonEc2.Models;

namespace AmazonEc2.Requests.VerifiedAccessGroupApi;

/// <summary>
/// The inputs of the DescribeVerifiedAccessGroups operation.
/// </summary>
public sealed record DescribeVerifiedAccessGroupsOperationRequest
{
    public required ActionDescribeVerifiedAccessGroupsRequest Body { get; init; }
}
