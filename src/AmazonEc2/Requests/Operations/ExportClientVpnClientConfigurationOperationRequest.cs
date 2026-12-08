using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ExportClientVpnClientConfiguration operation.
/// </summary>
public sealed record ExportClientVpnClientConfigurationOperationRequest
{
    public required ActionExportClientVpnClientConfigurationRequest Body { get; init; }
}
