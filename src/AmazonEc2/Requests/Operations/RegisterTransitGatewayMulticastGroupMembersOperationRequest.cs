using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the RegisterTransitGatewayMulticastGroupMembers operation.
/// </summary>
public sealed record RegisterTransitGatewayMulticastGroupMembersOperationRequest
{
    public required ActionRegisterTransitGatewayMulticastGroupMembersRequest Body { get; init; }
}
