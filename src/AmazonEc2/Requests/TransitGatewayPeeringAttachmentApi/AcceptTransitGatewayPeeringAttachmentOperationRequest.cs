using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayPeeringAttachmentApi;

/// <summary>
/// The inputs of the AcceptTransitGatewayPeeringAttachment operation.
/// </summary>
public sealed record AcceptTransitGatewayPeeringAttachmentOperationRequest
{
    public required ActionAcceptTransitGatewayPeeringAttachmentRequest Body { get; init; }
}
