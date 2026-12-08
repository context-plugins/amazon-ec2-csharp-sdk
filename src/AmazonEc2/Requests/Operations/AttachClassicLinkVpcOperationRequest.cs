using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the AttachClassicLinkVpc operation.
/// </summary>
public sealed record AttachClassicLinkVpcOperationRequest
{
    public required ActionAttachClassicLinkVpcRequest Body { get; init; }
}
