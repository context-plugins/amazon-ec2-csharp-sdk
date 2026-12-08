using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayVpcAttachmentApi;

/// <summary>
/// The inputs of the AcceptTransitGatewayVpcAttachment operation.
/// </summary>
public sealed record AcceptTransitGatewayVpcAttachmentOperationRequest
{
    public required ActionAcceptTransitGatewayVpcAttachmentRequest Body { get; init; }
}
