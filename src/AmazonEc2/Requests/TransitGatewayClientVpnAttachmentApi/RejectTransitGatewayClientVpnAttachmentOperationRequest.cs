using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayClientVpnAttachmentApi;

/// <summary>
/// The inputs of the RejectTransitGatewayClientVpnAttachment operation.
/// </summary>
public sealed record RejectTransitGatewayClientVpnAttachmentOperationRequest
{
    public required ActionRejectTransitGatewayClientVpnAttachmentRequest Body { get; init; }
}
