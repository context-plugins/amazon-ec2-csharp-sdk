using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayPeeringAttachmentApi;

/// <summary>
/// The inputs of the DeleteTransitGatewayPeeringAttachment operation.
/// </summary>
public sealed record DeleteTransitGatewayPeeringAttachmentOperationRequest
{
    public required ActionDeleteTransitGatewayPeeringAttachmentRequest Body { get; init; }
}
