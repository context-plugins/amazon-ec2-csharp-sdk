using AmazonEc2.Models;

namespace AmazonEc2.Requests.EgressOnlyInternetGatewayApi;

/// <summary>
/// The inputs of the CreateEgressOnlyInternetGateway operation.
/// </summary>
public sealed record CreateEgressOnlyInternetGatewayOperationRequest
{
    public required ActionCreateEgressOnlyInternetGatewayRequest Body { get; init; }
}
