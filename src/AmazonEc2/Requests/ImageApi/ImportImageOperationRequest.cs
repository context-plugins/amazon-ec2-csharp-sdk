using AmazonEc2.Models;

namespace AmazonEc2.Requests.ImageApi;

/// <summary>
/// The inputs of the ImportImage operation.
/// </summary>
public sealed record ImportImageOperationRequest
{
    public required ActionImportImageRequest Body { get; init; }
}
