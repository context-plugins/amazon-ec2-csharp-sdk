using AmazonEc2.Models;

namespace AmazonEc2.Requests.ImageApi;

/// <summary>
/// The inputs of the ListImagesInRecycleBin operation.
/// </summary>
public sealed record ListImagesInRecycleBinOperationRequest
{
    public required ActionListImagesInRecycleBinRequest Body { get; init; }
}
