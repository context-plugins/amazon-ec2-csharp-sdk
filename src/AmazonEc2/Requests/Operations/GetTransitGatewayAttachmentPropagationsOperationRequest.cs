using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetTransitGatewayAttachmentPropagations operation.
/// </summary>
public sealed record GetTransitGatewayAttachmentPropagationsOperationRequest
{
    public required ActionGetTransitGatewayAttachmentPropagationsRequest Body { get; init; }
}
