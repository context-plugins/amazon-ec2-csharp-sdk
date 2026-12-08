using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the EnableVolumeIo operation.
/// </summary>
public sealed record EnableVolumeIoOperationRequest
{
    public required ActionEnableVolumeIoRequest Body { get; init; }
}
