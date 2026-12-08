using AmazonEc2.Models.Enums;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the SendSerialConsoleSshPublicKey operation.
/// </summary>
public sealed record SendSerialConsoleSshPublicKeyOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
