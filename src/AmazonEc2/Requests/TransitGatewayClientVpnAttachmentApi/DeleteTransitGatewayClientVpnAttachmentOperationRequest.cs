using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayClientVpnAttachmentApi;

/// <summary>
/// The inputs of the DeleteTransitGatewayClientVpnAttachment operation.
/// </summary>
public sealed record DeleteTransitGatewayClientVpnAttachmentOperationRequest
{
    public required ActionDeleteTransitGatewayClientVpnAttachmentRequest Body { get; init; }
}
