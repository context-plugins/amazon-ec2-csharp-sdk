using AmazonEc2.Models;

namespace AmazonEc2.Requests.EbsDefaultKmsKeyId;

/// <summary>
/// The inputs of the ModifyEbsDefaultKmsKeyId operation.
/// </summary>
public sealed record ModifyEbsDefaultKmsKeyIdOperationRequest
{
    public required ActionModifyEbsDefaultKmsKeyIdRequest Body { get; init; }
}
