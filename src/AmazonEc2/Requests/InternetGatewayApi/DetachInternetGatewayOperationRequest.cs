using AmazonEc2.Models;

namespace AmazonEc2.Requests.InternetGatewayApi;

/// <summary>
/// The inputs of the DetachInternetGateway operation.
/// </summary>
public sealed record DetachInternetGatewayOperationRequest
{
    public required ActionDetachInternetGatewayRequest Body { get; init; }
}
