using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcEncryptionControlApi;

/// <summary>
/// The inputs of the DeleteVpcEncryptionControl operation.
/// </summary>
public sealed record DeleteVpcEncryptionControlOperationRequest
{
    public required ActionDeleteVpcEncryptionControlRequest Body { get; init; }
}
