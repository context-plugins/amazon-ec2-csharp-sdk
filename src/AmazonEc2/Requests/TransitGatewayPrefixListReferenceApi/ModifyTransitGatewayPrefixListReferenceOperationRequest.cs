using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayPrefixListReferenceApi;

/// <summary>
/// The inputs of the ModifyTransitGatewayPrefixListReference operation.
/// </summary>
public sealed record ModifyTransitGatewayPrefixListReferenceOperationRequest
{
    public required ActionModifyTransitGatewayPrefixListReferenceRequest Body { get; init; }
}
