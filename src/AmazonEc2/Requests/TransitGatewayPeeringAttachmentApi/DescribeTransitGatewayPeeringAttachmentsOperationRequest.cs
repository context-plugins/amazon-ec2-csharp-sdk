using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayPeeringAttachmentApi;

/// <summary>
/// The inputs of the DescribeTransitGatewayPeeringAttachments operation.
/// </summary>
public sealed record DescribeTransitGatewayPeeringAttachmentsOperationRequest
{
    public required ActionDescribeTransitGatewayPeeringAttachmentsRequest Body { get; init; }
}
