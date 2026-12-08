using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayPeeringAttachmentApi;

/// <summary>
/// The inputs of the CreateTransitGatewayPeeringAttachment operation.
/// </summary>
public sealed record CreateTransitGatewayPeeringAttachmentOperationRequest
{
    public required ActionCreateTransitGatewayPeeringAttachmentRequest Body { get; init; }
}
