using AmazonEc2.Models;

namespace AmazonEc2.Requests.ImageApi;

/// <summary>
/// The inputs of the ExportImage operation.
/// </summary>
public sealed record ExportImageOperationRequest
{
    public required ActionExportImageRequest Body { get; init; }
}
