using AmazonEc2.Models;

namespace AmazonEc2.Requests.CustomerGatewayApi;

/// <summary>
/// The inputs of the DescribeCustomerGateways operation.
/// </summary>
public sealed record DescribeCustomerGatewaysOperationRequest
{
    public required ActionDescribeCustomerGatewaysRequest Body { get; init; }
}
