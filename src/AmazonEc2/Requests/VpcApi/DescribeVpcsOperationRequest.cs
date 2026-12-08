using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcApi;

/// <summary>
/// The inputs of the DescribeVpcs operation.
/// </summary>
public sealed record DescribeVpcsOperationRequest
{
    public required ActionDescribeVpcsRequest Body { get; init; }
}
