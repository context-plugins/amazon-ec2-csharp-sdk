using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayPrefixListReferenceApi;

/// <summary>
/// The inputs of the DeleteTransitGatewayPrefixListReference operation.
/// </summary>
public sealed record DeleteTransitGatewayPrefixListReferenceOperationRequest
{
    public required ActionDeleteTransitGatewayPrefixListReferenceRequest Body { get; init; }
}
