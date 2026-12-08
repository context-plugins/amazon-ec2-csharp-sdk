using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayVpcAttachmentApi;

/// <summary>
/// The inputs of the ModifyTransitGatewayVpcAttachment operation.
/// </summary>
public sealed record ModifyTransitGatewayVpcAttachmentOperationRequest
{
    public required ActionModifyTransitGatewayVpcAttachmentRequest Body { get; init; }
}
