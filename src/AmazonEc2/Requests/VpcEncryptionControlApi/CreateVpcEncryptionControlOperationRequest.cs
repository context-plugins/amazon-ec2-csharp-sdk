using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcEncryptionControlApi;

/// <summary>
/// The inputs of the CreateVpcEncryptionControl operation.
/// </summary>
public sealed record CreateVpcEncryptionControlOperationRequest
{
    public required ActionCreateVpcEncryptionControlRequest Body { get; init; }
}
