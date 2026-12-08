using AmazonEc2.Models;

namespace AmazonEc2.Requests.CustomerGatewayApi;

/// <summary>
/// The inputs of the DeleteCustomerGateway operation.
/// </summary>
public sealed record DeleteCustomerGatewayOperationRequest
{
    public required ActionDeleteCustomerGatewayRequest Body { get; init; }
}
