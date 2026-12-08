using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeTransitGatewayAttachments operation.
/// </summary>
public sealed record DescribeTransitGatewayAttachmentsOperationRequest
{
    public required ActionDescribeTransitGatewayAttachmentsRequest Body { get; init; }
}
