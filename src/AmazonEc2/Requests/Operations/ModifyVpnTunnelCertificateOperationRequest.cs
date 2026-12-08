using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyVpnTunnelCertificate operation.
/// </summary>
public sealed record ModifyVpnTunnelCertificateOperationRequest
{
    public required ActionModifyVpnTunnelCertificateRequest Body { get; init; }
}
