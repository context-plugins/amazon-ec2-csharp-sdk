using AmazonEc2.Models;

namespace AmazonEc2.Requests.EgressOnlyInternetGatewayApi;

/// <summary>
/// The inputs of the DeleteEgressOnlyInternetGateway operation.
/// </summary>
public sealed record DeleteEgressOnlyInternetGatewayOperationRequest
{
    public required ActionDeleteEgressOnlyInternetGatewayRequest Body { get; init; }
}
