using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the RestoreAddressToClassic operation.
/// </summary>
public sealed record RestoreAddressToClassicOperationRequest
{
    public required ActionRestoreAddressToClassicRequest Body { get; init; }
}
