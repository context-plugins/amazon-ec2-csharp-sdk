using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcClassicLinkDnsSupport;

/// <summary>
/// The inputs of the EnableVpcClassicLinkDnsSupport operation.
/// </summary>
public sealed record EnableVpcClassicLinkDnsSupportOperationRequest
{
    public required ActionEnableVpcClassicLinkDnsSupportRequest Body { get; init; }
}
