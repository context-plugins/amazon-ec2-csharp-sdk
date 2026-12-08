using AmazonEc2.Models;

namespace AmazonEc2.Requests.CustomerGatewayApi;

/// <summary>
/// The inputs of the CreateCustomerGateway operation.
/// </summary>
public sealed record CreateCustomerGatewayOperationRequest
{
    public required ActionCreateCustomerGatewayRequest Body { get; init; }
}
