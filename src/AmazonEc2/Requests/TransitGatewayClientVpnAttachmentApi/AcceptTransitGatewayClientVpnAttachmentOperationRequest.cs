using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayClientVpnAttachmentApi;

/// <summary>
/// The inputs of the AcceptTransitGatewayClientVpnAttachment operation.
/// </summary>
public sealed record AcceptTransitGatewayClientVpnAttachmentOperationRequest
{
    public required ActionAcceptTransitGatewayClientVpnAttachmentRequest Body { get; init; }
}
