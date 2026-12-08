using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ImportClientVpnClientCertificateRevocationList operation.
/// </summary>
public sealed record ImportClientVpnClientCertificateRevocationListOperationRequest
{
    public required ActionImportClientVpnClientCertificateRevocationListRequest Body { get; init; }
}
