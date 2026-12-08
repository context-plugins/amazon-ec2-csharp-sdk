using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DeregisterTransitGatewayMulticastGroupMembers operation.
/// </summary>
public sealed record DeregisterTransitGatewayMulticastGroupMembersOperationRequest
{
    public required ActionDeregisterTransitGatewayMulticastGroupMembersRequest Body { get; init; }
}
