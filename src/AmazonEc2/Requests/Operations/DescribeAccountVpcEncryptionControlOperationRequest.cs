using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeAccountVpcEncryptionControl operation.
/// </summary>
public sealed record DescribeAccountVpcEncryptionControlOperationRequest
{
    public required ActionDescribeAccountVpcEncryptionControlRequest Body { get; init; }
}
