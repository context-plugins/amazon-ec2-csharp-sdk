using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the RevokeClientVpnIngress operation.
/// </summary>
public sealed record RevokeClientVpnIngressOperationRequest
{
    public required ActionRevokeClientVpnIngressRequest Body { get; init; }
}
