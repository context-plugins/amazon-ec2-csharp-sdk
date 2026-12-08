using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetTransitGatewayAttachmentNatConfiguration operation.
/// </summary>
public sealed record GetTransitGatewayAttachmentNatConfigurationOperationRequest
{
    public required ActionGetTransitGatewayAttachmentNatConfigurationRequest Body { get; init; }
}
