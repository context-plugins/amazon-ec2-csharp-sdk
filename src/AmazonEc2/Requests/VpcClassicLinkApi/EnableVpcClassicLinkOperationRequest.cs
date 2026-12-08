using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcClassicLinkApi;

/// <summary>
/// The inputs of the EnableVpcClassicLink operation.
/// </summary>
public sealed record EnableVpcClassicLinkOperationRequest
{
    public required ActionEnableVpcClassicLinkRequest Body { get; init; }
}
