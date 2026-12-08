using AmazonEc2.Models;

namespace AmazonEc2.Requests.EbsDefaultKmsKeyId;

/// <summary>
/// The inputs of the ResetEbsDefaultKmsKeyId operation.
/// </summary>
public sealed record ResetEbsDefaultKmsKeyIdOperationRequest
{
    public required ActionResetEbsDefaultKmsKeyIdRequest Body { get; init; }
}
