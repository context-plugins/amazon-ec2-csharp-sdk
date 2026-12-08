using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayVpcAttachmentApi;

/// <summary>
/// The inputs of the CreateTransitGatewayVpcAttachment operation.
/// </summary>
public sealed record CreateTransitGatewayVpcAttachmentOperationRequest
{
    public required ActionCreateTransitGatewayVpcAttachmentRequest Body { get; init; }
}
