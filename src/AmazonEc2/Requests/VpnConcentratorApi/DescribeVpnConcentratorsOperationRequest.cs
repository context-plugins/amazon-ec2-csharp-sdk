using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpnConcentratorApi;

/// <summary>
/// The inputs of the DescribeVpnConcentrators operation.
/// </summary>
public sealed record DescribeVpnConcentratorsOperationRequest
{
    public required ActionDescribeVpnConcentratorsRequest Body { get; init; }
}
