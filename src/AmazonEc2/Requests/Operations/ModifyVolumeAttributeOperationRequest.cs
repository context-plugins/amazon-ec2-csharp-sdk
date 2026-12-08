using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyVolumeAttribute operation.
/// </summary>
public sealed record ModifyVolumeAttributeOperationRequest
{
    public required ActionModifyVolumeAttributeRequest Body { get; init; }
}
