using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ExportClientVpnClientCertificateRevocationList operation.
/// </summary>
public sealed record ExportClientVpnClientCertificateRevocationListOperationRequest
{
    public required ActionExportClientVpnClientCertificateRevocationListRequest Body { get; init; }
}
