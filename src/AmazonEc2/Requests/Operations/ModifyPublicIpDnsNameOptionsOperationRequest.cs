using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyPublicIpDnsNameOptions operation.
/// </summary>
public sealed record ModifyPublicIpDnsNameOptionsOperationRequest
{
    public required ActionModifyPublicIpDnsNameOptionsRequest Body { get; init; }
}
