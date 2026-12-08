using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayPrefixListReferenceApi;

/// <summary>
/// The inputs of the CreateTransitGatewayPrefixListReference operation.
/// </summary>
public sealed record CreateTransitGatewayPrefixListReferenceOperationRequest
{
    public required ActionCreateTransitGatewayPrefixListReferenceRequest Body { get; init; }
}
