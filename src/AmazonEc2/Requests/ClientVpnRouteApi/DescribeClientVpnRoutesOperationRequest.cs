using AmazonEc2.Models;

namespace AmazonEc2.Requests.ClientVpnRouteApi;

/// <summary>
/// The inputs of the DescribeClientVpnRoutes operation.
/// </summary>
public sealed record DescribeClientVpnRoutesOperationRequest
{
    public required ActionDescribeClientVpnRoutesRequest Body { get; init; }
}
