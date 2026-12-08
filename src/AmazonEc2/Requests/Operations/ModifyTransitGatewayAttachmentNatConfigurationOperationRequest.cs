using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyTransitGatewayAttachmentNatConfiguration operation.
/// </summary>
public sealed record ModifyTransitGatewayAttachmentNatConfigurationOperationRequest
{
    public required ActionModifyTransitGatewayAttachmentNatConfigurationRequest Body { get; init; }
}
