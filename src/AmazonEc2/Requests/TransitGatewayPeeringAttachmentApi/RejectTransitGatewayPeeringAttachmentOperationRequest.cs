using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayPeeringAttachmentApi;

/// <summary>
/// The inputs of the RejectTransitGatewayPeeringAttachment operation.
/// </summary>
public sealed record RejectTransitGatewayPeeringAttachmentOperationRequest
{
    public required ActionRejectTransitGatewayPeeringAttachmentRequest Body { get; init; }
}
