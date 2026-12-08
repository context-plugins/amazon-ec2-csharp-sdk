using AmazonEc2.Models.Enums;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the SendSshPublicKey operation.
/// </summary>
public sealed record SendSshPublicKeyOperationRequest
{
    public required XAmzTargetSendSshPublicKey XAmzTarget { get; init; }
}
