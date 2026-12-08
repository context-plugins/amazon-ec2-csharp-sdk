using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcEncryptionControlApi;

/// <summary>
/// The inputs of the ModifyVpcEncryptionControl operation.
/// </summary>
public sealed record ModifyVpcEncryptionControlOperationRequest
{
    public required ActionModifyVpcEncryptionControlRequest Body { get; init; }
}
