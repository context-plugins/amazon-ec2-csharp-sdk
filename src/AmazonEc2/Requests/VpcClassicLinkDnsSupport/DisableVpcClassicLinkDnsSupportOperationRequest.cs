using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcClassicLinkDnsSupport;

/// <summary>
/// The inputs of the DisableVpcClassicLinkDnsSupport operation.
/// </summary>
public sealed record DisableVpcClassicLinkDnsSupportOperationRequest
{
    public required ActionDisableVpcClassicLinkDnsSupportRequest Body { get; init; }
}
