using AmazonEc2.Models;

namespace AmazonEc2.Requests.InternetGatewayApi;

/// <summary>
/// The inputs of the DeleteInternetGateway operation.
/// </summary>
public sealed record DeleteInternetGatewayOperationRequest
{
    public required ActionDeleteInternetGatewayRequest Body { get; init; }
}
