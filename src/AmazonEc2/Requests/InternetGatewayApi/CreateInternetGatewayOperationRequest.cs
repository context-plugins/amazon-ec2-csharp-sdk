using AmazonEc2.Models;

namespace AmazonEc2.Requests.InternetGatewayApi;

/// <summary>
/// The inputs of the CreateInternetGateway operation.
/// </summary>
public sealed record CreateInternetGatewayOperationRequest
{
    public required ActionCreateInternetGatewayRequest Body { get; init; }
}
