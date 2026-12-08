using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the SearchTransitGatewayMulticastGroups operation.
/// </summary>
public sealed record SearchTransitGatewayMulticastGroupsOperationRequest
{
    public required ActionSearchTransitGatewayMulticastGroupsRequest Body { get; init; }
}
