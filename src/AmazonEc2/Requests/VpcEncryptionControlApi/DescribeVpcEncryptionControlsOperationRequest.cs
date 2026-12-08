using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcEncryptionControlApi;

/// <summary>
/// The inputs of the DescribeVpcEncryptionControls operation.
/// </summary>
public sealed record DescribeVpcEncryptionControlsOperationRequest
{
    public required ActionDescribeVpcEncryptionControlsRequest Body { get; init; }
}
