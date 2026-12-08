using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DetachClassicLinkVpc operation.
/// </summary>
public sealed record DetachClassicLinkVpcOperationRequest
{
    public required ActionDetachClassicLinkVpcRequest Body { get; init; }
}
