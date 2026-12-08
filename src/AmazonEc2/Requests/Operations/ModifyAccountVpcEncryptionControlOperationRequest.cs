using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyAccountVpcEncryptionControl operation.
/// </summary>
public sealed record ModifyAccountVpcEncryptionControlOperationRequest
{
    public required ActionModifyAccountVpcEncryptionControlRequest Body { get; init; }
}
