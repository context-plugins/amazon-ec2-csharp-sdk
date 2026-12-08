using AmazonEc2.Models;

namespace AmazonEc2.Requests.ClientVpnEndpointApi;

/// <summary>
/// The inputs of the DescribeClientVpnEndpoints operation.
/// </summary>
public sealed record DescribeClientVpnEndpointsOperationRequest
{
    public required ActionDescribeClientVpnEndpointsRequest Body { get; init; }
}
