using AmazonEc2.Models;

namespace AmazonEc2.Requests.InternetGatewayApi;

/// <summary>
/// The inputs of the DescribeInternetGateways operation.
/// </summary>
public sealed record DescribeInternetGatewaysOperationRequest
{
    public required ActionDescribeInternetGatewaysRequest Body { get; init; }
}
