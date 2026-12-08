using AmazonEc2.Models;

namespace AmazonEc2.Requests.CarrierGatewayApi;

/// <summary>
/// The inputs of the DescribeCarrierGateways operation.
/// </summary>
public sealed record DescribeCarrierGatewaysOperationRequest
{
    public required ActionDescribeCarrierGatewaysRequest Body { get; init; }
}
