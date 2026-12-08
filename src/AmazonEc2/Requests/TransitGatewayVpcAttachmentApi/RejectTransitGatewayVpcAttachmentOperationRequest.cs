using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayVpcAttachmentApi;

/// <summary>
/// The inputs of the RejectTransitGatewayVpcAttachment operation.
/// </summary>
public sealed record RejectTransitGatewayVpcAttachmentOperationRequest
{
    public required ActionRejectTransitGatewayVpcAttachmentRequest Body { get; init; }
}
