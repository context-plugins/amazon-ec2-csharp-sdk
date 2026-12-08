using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the AuthorizeClientVpnIngress operation.
/// </summary>
public sealed record AuthorizeClientVpnIngressOperationRequest
{
    public required ActionAuthorizeClientVpnIngressRequest Body { get; init; }
}
