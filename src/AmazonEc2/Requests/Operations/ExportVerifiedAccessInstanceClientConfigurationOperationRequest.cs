using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ExportVerifiedAccessInstanceClientConfiguration operation.
/// </summary>
public sealed record ExportVerifiedAccessInstanceClientConfigurationOperationRequest
{
    public required ActionExportVerifiedAccessInstanceClientConfigurationRequest Body { get; init; }
}
