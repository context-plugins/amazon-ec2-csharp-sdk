using AmazonEc2.Models;

namespace AmazonEc2.Requests.InternetGatewayApi;

/// <summary>
/// The inputs of the AttachInternetGateway operation.
/// </summary>
public sealed record AttachInternetGatewayOperationRequest
{
    public required ActionAttachInternetGatewayRequest Body { get; init; }
}
