using AmazonEc2.Models;

namespace AmazonEc2.Requests.NetworkAclApi;

/// <summary>
/// The inputs of the DescribeNetworkAcls operation.
/// </summary>
public sealed record DescribeNetworkAclsOperationRequest
{
    public required ActionDescribeNetworkAclsRequest Body { get; init; }
}
