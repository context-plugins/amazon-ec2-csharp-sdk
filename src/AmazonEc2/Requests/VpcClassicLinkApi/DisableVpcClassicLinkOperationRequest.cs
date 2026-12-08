using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcClassicLinkApi;

/// <summary>
/// The inputs of the DisableVpcClassicLink operation.
/// </summary>
public sealed record DisableVpcClassicLinkOperationRequest
{
    public required ActionDisableVpcClassicLinkRequest Body { get; init; }
}
