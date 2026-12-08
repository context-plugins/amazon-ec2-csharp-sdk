using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayPrefixListReferenceApi;

/// <summary>
/// The inputs of the GetTransitGatewayPrefixListReferences operation.
/// </summary>
public sealed record GetTransitGatewayPrefixListReferencesOperationRequest
{
    public required ActionGetTransitGatewayPrefixListReferencesRequest Body { get; init; }
}
