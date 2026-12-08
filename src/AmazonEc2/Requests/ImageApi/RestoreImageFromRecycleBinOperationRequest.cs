using AmazonEc2.Models;

namespace AmazonEc2.Requests.ImageApi;

/// <summary>
/// The inputs of the RestoreImageFromRecycleBin operation.
/// </summary>
public sealed record RestoreImageFromRecycleBinOperationRequest
{
    public required ActionRestoreImageFromRecycleBinRequest Body { get; init; }
}
