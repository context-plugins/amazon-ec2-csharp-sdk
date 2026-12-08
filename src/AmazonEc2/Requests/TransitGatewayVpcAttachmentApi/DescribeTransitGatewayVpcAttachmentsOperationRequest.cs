using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayVpcAttachmentApi;

/// <summary>
/// The inputs of the DescribeTransitGatewayVpcAttachments operation.
/// </summary>
public sealed record DescribeTransitGatewayVpcAttachmentsOperationRequest
{
    public required ActionDescribeTransitGatewayVpcAttachmentsRequest Body { get; init; }
}
