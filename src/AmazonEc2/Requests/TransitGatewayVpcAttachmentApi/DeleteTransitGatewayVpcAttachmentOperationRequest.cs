using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayVpcAttachmentApi;

/// <summary>
/// The inputs of the DeleteTransitGatewayVpcAttachment operation.
/// </summary>
public sealed record DeleteTransitGatewayVpcAttachmentOperationRequest
{
    public required ActionDeleteTransitGatewayVpcAttachmentRequest Body { get; init; }
}
